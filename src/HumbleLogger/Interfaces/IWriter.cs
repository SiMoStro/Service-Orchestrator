using PluginApi.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Logger
{
    /// <summary>
    /// Interface to a file writer instance
    /// </summary>
    public interface IWriter
    {
        /// <summary>
        /// Writer name.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// The log file base path
        /// </summary>
        string? Path { get; set; }

        /// <summary>
        /// Gets or sets the name of the file associated with this instance.
        /// </summary>
        string? Filename { get; set; }

        /// <summary>
        /// Gets or sets the maximum number of bytes to buffer before triggering a flush operation.
        /// </summary>
        /// <remarks>A flush operation occurs when the number of buffered bytes reaches this value.<br />
        /// Adjust this property to control batching behavior and memory usage.<br />
        /// Setting a Flushsize of 0 will flush the buffer immediately.</remarks>
        /// </remarks>
        int FlushSize { get; set; }

        /// <summary>
        /// Log level of the writer. The writer will only receive log messages with the same log level or lower.
        /// </summary>
        LogLevel LogLevel { get; set; }

        /// <summary>
        /// Associates a logger to this writer, so that the logger can call the writer's Flush() method when needed.
        /// </summary>
        /// <param name="logger">Logger</param>
        void AssignLogger(ILogger logger);

        /// <summary>
        /// Disconnects the specified logger from receiving log messages.
        /// </summary>
        /// <param name="logger">The logger instance to disconnect. Cannot be null.</param>
        void DisconnectLogger(ILogger logger);

        /// <summary>
        /// Starts the writer operations.
        /// </summary>
        void Start();

        /// <summary>
        /// Stops the current operation or process.
        /// </summary>
        /// <param name="synchronously">If true, the method will block until the stop operation is complete.
        /// If false, the method will initiate the stop process and return immediately, allowing it to complete asynchronously.</param>
        /// <remarks>Call this method to halt ongoing activity. The specific behavior depends on the
        /// implementation; some operations may be stopped immediately, while others may complete ongoing work before
        /// stopping. This method is typically used to gracefully terminate long-running or background tasks.</remarks>
        void Stop(bool synchronously);
    }
}
