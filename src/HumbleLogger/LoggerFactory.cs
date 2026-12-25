using PluginApi.Logging;
using System;

namespace Service.Logger
{
    public class LoggerFactory
    {
        public event EventHandler<LogTrace> NewTrace;

        #region Singleton

        private static readonly Lazy<LoggerFactory> _instance = new Lazy<LoggerFactory>(() => new LoggerFactory());

        public static LoggerFactory Instance => _instance.Value;

        private LoggerFactory()
        {
        }

        #endregion

        /// <summary>
        /// Occurs when a new logger instance is created or registered.
        /// </summary>
        /// <remarks>Subscribers can use this event to perform additional configuration or tracking when a
        /// new logger becomes available. The event provides the newly created or registered logger instance as event
        /// data.</remarks>
        public event EventHandler<ILogger> NewLogger;

        /// <summary>
        /// Occurs when a new writer instance is created.
        /// </summary>
        /// <remarks>Subscribers can use this event to perform actions when a new writer becomes
        /// available. The event provides the newly created writer instance as event data.</remarks>
        public event EventHandler<IWriter> NewWriter;

        /// <summary>
        /// Notifies an error
        /// </summary>
        public event EventHandler<Exception> Error;

        /// <summary>
        /// Creates a new logger instance with the specified name.
        /// </summary>
        /// <param name="name">The name used to identify the logger. This value is typically used to categorize log messages and should be
        /// unique within the application context.</param>
        /// <returns>An <see cref="ILogger"/>Instance associated with the specified name.</returns>
        public ILogger CreateLogger(string name)
        {
            var logger = new LoggerImpl(name);
            try
            {
                NewLogger?.Invoke(this, logger);
            }
            catch (Exception e)
            {
                Error?.Invoke(this, e);
            }

            return logger;
        }

        /// <summary>
        /// Creates a new writer instance associated with the specified name.
        /// </summary>
        /// <param name="name">The name to associate with the writer. Cannot be null or empty.</param>
        /// <returns>An <see cref="IWriter"/> instance that writes log entries using the specified name.</returns>
        public IWriter CreateWriter(string name)
        {
            var writer = new LogWriter(name);
            try 
            {
                NewWriter?.Invoke(this, writer);
            }
            catch (Exception e)
            {
                Error?.Invoke(this, e);
            }
            return writer;
        }

        /// <summary>
        /// Notifies a new trace message to subscribers of the NewTrace event.
        /// </summary>
        /// <param name="writer">Writer</param>
        /// <param name="trace">Trace</param>
        internal void NotifyTrace(IWriter writer, string trace)
        {
            NewTrace?.Invoke(this, new LogTrace { Trace = trace, Writer = writer });
        }

        /// <summary>
        /// Notifies an error to subscribers of the Error event.
        /// </summary>
        /// <param name="e">Exception</param>
        /// <param name="message">Error message</param>
        internal void NotifyError(string message, Exception e)
        {
            Error?.Invoke(this, new Exception(message, e));
        }
    }
}
