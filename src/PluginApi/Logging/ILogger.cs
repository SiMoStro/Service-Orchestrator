namespace PluginApi.Logging
{
    /// <summary>
    /// Interface to a logger instance.
    /// </summary>
    public interface ILogger : IDisposable
    {
        /// <summary>
        /// Occurs when a new trace message is generated.
        /// </summary>
        /// <remarks>Subscribers receive the trace message as a string argument.</remarks>
        event EventHandler<string> NewTrace;

        /// <summary>
        /// Gets or sets the log level for this logger.<br />
        /// The log level determines the minimum severity of messages that will be processed and logged by this logger.<br />
        /// Messages with a severity level below the configured log level will be ignored and not logged.<br />
        /// Adjusting the log level allows you to control the verbosity of the logging output,<br />
        /// enabling you to focus on critical issues or include more detailed information as needed.<br />
        /// </summary>
        LogLevel LogLevel { get; set; }

        /// <summary>
        /// Gets the name of the logger.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets or sets the action to invoke before the main operation, using the provided string parameter as input.
        /// </summary>
        /// <remarks>Assign a delegate to perform any necessary pre-processing or setup. The string
        /// parameter typically represents context or data relevant to the pre-operation step. If not set, no
        /// pre-operation action is performed.</remarks>
        Action? Pre { get; set; }

        /// <summary>
        /// Gets or sets the action to invoke right before a trace is being flushed.
        /// </summary>
        /// <remarks>Assign a delegate to handle message posting logic. The action receives the message
        /// content as a string parameter.</remarks>
        Action? Post { get; set; }

        /// <summary>
        /// Low level log. This is the default log level.
        /// </summary>
        /// <returns>The ILogger</returns>
        ILogger Low();

        /// <summary>
        /// High level log.
        /// </summary>
        /// <returns>The ILogger</returns>
        ILogger High();

        /// <summary>
        /// Trace key
        /// </summary>
        /// <param name="key">The key</param>
        /// <returns>The ILogger</returns>
        ILogger Key(string key);

        /// <summary>
        /// Log token
        /// </summary>
        /// <param name="key">Key</param>
        /// <param name="value">Value</param>
        /// <returns>The ILogger</returns>
        ILogger T(string key, string value);

        /// <summary>
        /// Log token
        /// </summary>
        /// <param name="key">Key</param>
        /// <param name="value">Value</param>
        /// <returns>The ILogger</returns>
        ILogger T(string key, int value);

        /// <summary>
        /// Flushes the log.
        /// </summary>
        void Flush();

        /// <summary>
        /// Checks if a log level trace will be accepted by the logger.
        /// </summary>
        /// <param name="level">Log level</param>
        /// <returns>True if writer will accept this log level, false otherwise</returns>
        bool WillLog(LogLevel level);

        /// <summary>
        /// Logs an exception and related diagnostic information for troubleshooting.
        /// </summary>
        /// <remarks>Implementations should capture message, stack trace, and inner exceptions and persist
        /// them to a configured logging sink without throwing.</remarks>
        /// <param name="exc">The exception to log.</param>
        void LogException(Exception exc);

        /// <summary>
        /// Traces a message without any formatting or additional information.<br />
        /// This method is intended for simple, unstructured log entries where the message<br />
        /// is already fully composed and does not require key-value pairs or log levels.<br />
        /// The provided string will be logged as-is, without any modifications or additional context.<br />
        /// </summary>
        /// <param name="trace">Trace to log</param>
        void TraceFlat(string trace);
    }
}
