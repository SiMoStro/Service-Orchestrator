using PluginApi.Logging;
using Service;
using Service.Logger;
using System.Diagnostics;

namespace ServiceOrchestrator
{
    internal class Logger
    {
        private IWriter? _writer;
        private ILogger? _logger;

        internal string LogFilename => Path.Combine(_writer?.Path ?? "", _writer?.Filename ?? "");

        #region Singleton

        private static readonly Lazy<Logger> lazy = new Lazy<Logger>(() => new Logger());

        public static Logger Instance { get { return lazy.Value; } }

        private Logger()
        {
        }

        #endregion

        /// <summary>
        /// Initializes the logging writer and logger used by the application components.
        /// </summary>
        internal void Initialize()
        {
            LoggerFactory.Instance.NewLogger += (o, logger) =>
            {
                _writer?.AssignLogger(logger);
            };

            _writer = LoggerFactory.Instance.CreateWriter("SvcAggr");
            _writer.Path = Path.Combine(ServiceEnvironment.Instance.WorkingDirectory, "LOGS");
            _writer.Filename = $"ServiceAggregator_{DateTime.Now:dd_MM_yyyyy_HH_mm}.log";
            _writer.LogLevel = LogLevel.Low;
            _writer.FlushSize = 0;
            _writer.Start();

            _logger = LoggerFactory.Instance.CreateLogger("GL");
            PrintStartBanner();            
        }

        /// <summary>
        /// Stops the active log writer and prints the shutdown banner.
        /// </summary>
        internal void Shutdown()
        {
            if (_writer == null)
            {
                return;
            }

            PrintShutdownBanner();

            _writer.Stop(true);
            _writer = null;
        }

        private void PrintStartBanner()
        {
            _logger?.Key("ServiceAggregator logger started").T("Time", DateTime.Now.ToString("HH:mm:ss")).Flush();
            Process me = Process.GetCurrentProcess();
            _logger?.Key("Process").T("PID", me.Id + "").Flush();
            _logger?.Key("Process").T("Start time", me.StartTime.ToString("dd/MM/yyyy HH:mm:ss")).Flush();
            _logger?.Key("Environment").T("Machine", Environment.MachineName).Flush();
            _logger?.Key("Environment").T("Processor count", Environment.ProcessorCount + "").Flush();
            _logger?.Key("Environment").T("Is64Bit", Environment.Is64BitProcess + "").Flush();
            _logger?.Key("Environment").T("OS Version", Environment.OSVersion.VersionString).Flush();
        }

        private void PrintShutdownBanner()
        {
            _logger?.Key("ServiceAggregator logger stopped").T("Time", DateTime.Now.ToString("HH:mm:ss")).Flush();
        }
    }
}
