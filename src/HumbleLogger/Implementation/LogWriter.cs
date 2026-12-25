using System;
using System.IO;
using System.Threading;
using System.Collections.Generic;
using PluginApi.Logging;

namespace Service.Logger
{
    internal class LogWriter : IWriter
    {
        #region private [objects]

        private FileStream? _fStream;
        private TextWriter? _txtWriter;
        private List<string> _traces = new List<string>();
        private List<string> _tracesToFlush = new List<string>();
        private static readonly List<ILogger> loggers = new List<ILogger>();
        private readonly List<ILogger> _loggers = loggers;
        private Thread? _workerThread;
        private readonly ManualResetEvent _writeController = new ManualResetEvent(false);
        private bool _acceptTraces = false;
        private int _sizeInChars = 0;

        #endregion

        public LogLevel LogLevel { get; set; }

        public string Name { get; internal set; }

        public string? Path { get; set; }

        public string? Filename { get; set; }

        public int FlushSize { get; set; }

        public LogWriter(string name)
        {
            LogLevel = LogLevel.Low;
            Name = name;
            FlushSize = 4096;
        }

        public void AssignLogger(ILogger logger)
        {
            if (logger is IInternalLogger iil)
            {
                iil.Writer = this;
            }
            logger.NewTrace += HandleNewTrace;
            _loggers.Add(logger);
        }

        public void DisconnectLogger(ILogger logger)
        {
            if (_loggers.Remove(logger))
            {
                logger.NewTrace -= HandleNewTrace;
            }
        }

        public void Start()
        {
            string? filename = Filename;

            if (string.IsNullOrWhiteSpace(Filename))
            {   // If no filename was given generate one based on the current date and time
                filename = $"humblelog_{DateTime.Now:dd_MM_yyyy_hh_mm_ss}.txt";
            }

            if (string.IsNullOrWhiteSpace(Path))
            {   // If no path was set, use the system temp directory
                Path = System.IO.Path.GetTempPath();
            }

            DirectoryInfo di = new DirectoryInfo(Path);
            if (!di.Exists)
            {
                di.Create();
            }

            try
            {
                FileInfo fi = new FileInfo(System.IO.Path.Combine(Path, filename ?? ""));
                _fStream = new FileStream(fi.FullName, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read);
                _txtWriter = new StreamWriter(_fStream);
                _acceptTraces = true;
                _workerThread = new Thread(new ParameterizedThreadStart(WriterThread))
                {
                    IsBackground = true
                };
                _workerThread.Start();
            }
            catch
            {
                Close();
                _acceptTraces = false;
            }
        }

        public void Stop(bool synchronously)
        {
            lock (_traces)
            {
                _acceptTraces = false;
            }

            _writeController.Set();
            if (synchronously)
            {
                _workerThread?.Join();
            }
        }

        private void WriterThread(object param)
        {
            while (_acceptTraces)
            {
                _writeController.WaitOne();
                lock (_traces)
                {
                    _tracesToFlush = _traces;
                    _traces = new List<string>();
                    _sizeInChars = 0;
                    _writeController.Reset();
                }

                foreach (string trace in _tracesToFlush)
                {
                    _txtWriter?.WriteLine(trace);
                    try
                    {
                        LoggerFactory.Instance.NotifyTrace(this, trace);
                    }
                    catch (Exception e)
                    {
                        LoggerFactory.Instance.NotifyError($"Writer [{Name}] encountered an error while processing trace: {trace}", e);
                    }
                }
                _txtWriter?.Flush();
                _tracesToFlush.Clear();
            }

            Close();
        }

        private void HandleNewTrace(object sender, string trace)
        {
            lock (_traces)
            {
                if (!_acceptTraces)
                {
                    return;
                }

                _traces.Add(trace);
                _sizeInChars += trace.Length;
                if (FlushSize == 0  || _sizeInChars >= FlushSize)
                {
                    _writeController.Set();
                }
            }
        }

        private void Close()
        {
            _txtWriter?.Close();
            _fStream?.Close();
            foreach(ILogger logger in _loggers)
            {
                logger.NewTrace -= HandleNewTrace;
            }
            _loggers.Clear();
            _fStream = null;
            _txtWriter = null;
        }
    }
}
