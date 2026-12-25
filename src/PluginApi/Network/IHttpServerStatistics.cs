using System;
using System.Collections.Generic;
using System.Text;

namespace PluginApi.Network
{
    /// <summary>
    /// Interface to the HTTP Server statistics.<br />
    /// Implementations should provide access to metrics such as the number of active connections, request counts, and other relevant performance indicators.
    /// </summary>
    public interface IHttpServerStatistics
    {
        uint ConnectionsCount { get; }

        ulong BytesReceived { get; }

        uint ZeroBytesReadCount { get; }

        uint TimeoutReadErrorCount { get; }

        uint ClientExceptionCount { get; }

        string SerializeToJson();
    }
}
