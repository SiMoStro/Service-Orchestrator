using Service.HttpServer;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Http
{
    internal class HttpServerStatistics : IHttpServerStatistics
    {
        /// <summary>
        /// Gets or sets the number of connections.
        /// </summary>
        public uint ConnectionsCount { get; internal set; }

        /// <summary>
        /// Gets the number of bytes received.
        /// </summary>
        public ulong BytesReceived { get; internal set; }

        /// <summary>
        /// Gets or sets the number of read operations that returned zero bytes.
        /// </summary>
        public uint ZeroBytesReadCount { get; internal set; }
        
        /// <summary>
        /// Gets the number of read operations that encountered a timeout.
        /// </summary>
        public uint TimeoutReadErrorCount { get; internal set; }

        /// <summary>
        /// Gets the number of read operations that encountered an exception.
        /// </summary>
        public uint ClientExceptionCount { get; internal set; }
    }
}
