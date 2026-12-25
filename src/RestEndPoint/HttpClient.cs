using PluginApi.Descriptors;
using PluginApi.Logging;
using Service.Http;
using Service.Logger;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Service.RestEndPoint
{
    internal class HttpClient
    {
        #region [private]

        private TcpClient? _client;

        private RequestRouter? _router;

        private static int _id;

        private ILogger? _logger;

        private string? _endPoint;

        private Thread? _thread;

        #endregion

        public string ClientId { get; private set; }

        internal HttpServerStatistics? StatsCollector { get; set; }

        public HttpClient(TcpClient client, RequestRouter router)
        {
            _id++;
            ClientId = $"ID_{_id}";
            _client = client;
            _router = router;

            if (_client == null || _router == null)
            {
                Teardown();
                return;
            }

            ConfigureClientConnection();

            _logger = LoggerFactory.Instance.CreateLogger($"httpcli");
            _logger.Pre = () => { _logger.T("ID", ClientId); };

            if (client.Client.RemoteEndPoint is IPEndPoint remoteIpEndPoint)
            {
                _endPoint = $"{remoteIpEndPoint.Address}:{remoteIpEndPoint.Port}";
            }
            else
            {
                _endPoint = client.Client.RemoteEndPoint?.Serialize()?.ToString();
            }

            _logger.Key($"Client {ClientId}").T("EndPoint", _endPoint ?? "<unknown>").Flush();

            _thread = new Thread(MainLoop) { IsBackground = true };
        }

        private void ConfigureClientConnection()
        {
            _client?.ReceiveTimeout = 10000;
            _client?.SendTimeout = 10000;
        }

        public async void Start()
        {
            _thread?.Start();
        }

        private void MainLoop()
        {
            _logger?.T("Client start", _client?.Client.RemoteEndPoint?.ToString() ?? "<unknown>").Flush();

            NetworkStream? stream = _client?.GetStream();
            if (stream == null)
            {
                _logger?.Key("ERROR: Null stream").Flush();
                Teardown();
                return;
            }

            stream.ReadTimeout = 5000; // Set a read timeout of 5 seconds
            StreamReader reader = new StreamReader(stream, Encoding.ASCII);
            StreamWriter writer = new StreamWriter(stream, Encoding.ASCII) { AutoFlush = true };

            HttpRequest? request = null;

            request = ReadRequest(reader);

            if (request == null)
            {
                _logger?.Key("ERROR: Null request").Flush();
                Teardown();
                return;
            }

            if (request.Error)
            {
                _logger?.Key("ERROR: Request parsing error").Flush();
                Teardown();
                return;
            }

            request.EndPoint = _endPoint ?? string.Empty;
            request.ClientId = ClientId;
            _logger?.Key("Data received").T("Request", request.Stats()).Flush();
            _logger?.Key("Data received").T("Headers", request.PrintHeaders()).Flush();
            HttpResponse? response = _router?.Dispatch(request);

            try
            {
                writer.Write(response?.ToString() ?? string.Empty);
                writer.Flush();
            }
            catch (Exception e)
            {
                _logger?.LogException(e);
            }

            _logger?.T("Client disconnected", "~~~ bye ~~~").Flush();
            Timer t = new Timer((state) =>
            {
                Teardown();
            }, null, 1000, Timeout.Infinite);
        }

        private void Teardown()
        {
            _client?.Close();
            _client = null;
            _router = null;
            _logger?.Dispose();
            _logger = null;
            StatsCollector = null;
        }

        private HttpRequest? ReadRequest(StreamReader reader)
        {
            char[] readBuffer = new char[8192];
            HttpRequest request = new HttpRequest();

            string header;
            _logger?.Key("Start reading request").T("ID", ClientId).Flush();
            // (1) Read the Header
            while (true)
            {
                try
                {
                    _logger?.Key("Reading header data").T("ID", ClientId).Flush();
                    var readTask = reader.ReadAsync(readBuffer, 0, readBuffer.Length);
                    if (!readTask.Wait(TimeSpan.FromSeconds(30)))
                    {
                        StatsCollector?.TimeoutReadErrorCount += 1;
                        request.Error = true;
                        _logger?.T("Error", "Read timeout.").Flush();
                        return request;
                    }
                    int bytesRead = readTask.Result;
                    StatsCollector?.BytesReceived += (ulong)bytesRead;

                    if (bytesRead == 0)
                    {
                        StatsCollector?.ZeroBytesReadCount += 1;
                        request.Error = true;
                        _logger?.T("Error", "Zero bytes read.").Flush();
                        return request;
                    }

                    _logger?.Key("Parsing headers").T("ID", ClientId).Flush();
                    int separatorIndex = GetHeaderBodySeparator(readBuffer);
                    _logger?.Key("Body separator").T("Idx", separatorIndex).T("ID", ClientId).Flush();
                    if (separatorIndex > 0)
                    {   // got all the header
                        header = new string(readBuffer, 0, separatorIndex);
                        Parse(request, header);
                        request.ContainsEmptyLine = true;

                        int bodyReadCount = bytesRead - (separatorIndex + 4); // bytes of the body read from the stream
                        request.Body = new string(readBuffer, separatorIndex + 4, bodyReadCount);
                        break;
                    }
                    else
                    {   // still missing the end of the header, continue reading
                        _logger?.Key("Still need to pack for headers..").T("ID", ClientId).Flush();
                        header = new string(readBuffer, 0, bytesRead);
                        continue;
                    }
                }
                catch (Exception e)
                {
                    StatsCollector?.ClientExceptionCount += 1;
                    _logger?.LogException(e);
                    return request;
                }
            }

            // (2) Read the Body missing part, if needed
            _logger?.T("Content len", request.ContentLength).T("Body len", request.Body?.Length ?? 0).Flush();
            int cycle = 0;
            while (request.ContentLength > 0 && request != null && request.Body?.Length < request.ContentLength)
            {
                try
                {
                    _logger?.T("Completing Body - cycle", cycle++).Flush();
                    char[] buffer = new char[request.ContentLength];
                    int got = 0;
                    var readTask = reader.ReadAsync(buffer, 0, buffer.Length);
                    if (!readTask.Wait(TimeSpan.FromSeconds(30)))
                    {
                        request.Error = true;
                        _logger?.T("Error", "Body read timeout.").Flush();
                        return request;
                    }
                    got = readTask.Result;

                    if (got == 0)
                    {   // Client disconnected. Break loop and close resources.
                        request.Error = true;
                        request.Body = "";
                        _logger?.T("Error", "Zero bytes read by body.").Flush();
                        return request;
                    }
                    request.Body += new string(buffer, 0, got);
                    _logger?.T("Got", got).T("Body size", request.Body?.Length ?? 0).Flush();
                }
                catch (Exception e)
                {
                    _logger?.LogException(e);
                }
            }

            return request;
        }

        private void Parse(HttpRequest request, string buff)
        {
            if (request == null || buff == null)
            {
                return;
            }

            // Splits the request lines
            string[] lines = buff.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            int headerCounter = 0;

            foreach (string line in lines)
            {
                if (line.StartsWith("GET ") || line.StartsWith("POST ") || line.StartsWith("PUT ") || line.StartsWith("DELETE "))
                {
                    var parts = line.Split(' ');
                    if (parts.Length >= 2)
                    {
                        request.Method = parts[0];
                        request.Path = parts[1];
                    }
                }
                else if (line.StartsWith("Content-Length:"))
                {
                    request.ContentLength = int.Parse(line.Substring("Content-Length:".Length).Trim(), CultureInfo.InvariantCulture);
                }
                else
                {
                    string key = line.Split(':')[0].Trim();
                    string val = line.Substring(line.IndexOf(':') + 1).Trim();

                    while (request.Headers.ContainsKey(key))
                    {
                        key += $"_{++headerCounter}";
                    }

                    request.Headers.Add(key, val);
                }
            }
        }

        private int GetHeaderBodySeparator(char[] buffer)
        {
            // 13+10+13+10
            for (int i = 0; i < buffer.Length; i++)
            {
                if (buffer[i] != 13 && buffer[i] != 10)
                {
                    continue;
                }

                if (i + 3 < buffer.Length && buffer[i] == 13 && buffer[i + 1] == 10 && buffer[i + 2] == 13 && buffer[i + 3] == 10)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
