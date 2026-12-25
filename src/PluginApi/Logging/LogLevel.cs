namespace PluginApi.Logging
{
    /// <summary>
    /// Specifies the severity level of a log message.
    /// </summary>
    /// <remarks>Use this enumeration to indicate the importance or urgency of log entries. The values can be
    /// used to filter or categorize log output based on severity.</remarks>
    public enum LogLevel
    {
        /// <summary>
        /// Represents a low level or priority value.
        /// </summary>
        Low = 0,

        /// <summary>
        /// Indicates a high level or priority.
        /// </summary>
        High = 10
    }
}
