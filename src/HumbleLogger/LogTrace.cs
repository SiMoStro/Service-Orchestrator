namespace Service.Logger
{
    /// <summary>
    /// Notifies of a log trace being written to the log. This class is used for logging purposes and does not contain any implementation details.
    /// </summary>
    public sealed class LogTrace
    {
        /// <summary>
        /// Trace being written to the log. This property contains the actual log message that is being recorded.
        /// </summary>
        public string? Trace { get; internal set; }

        /// <summary>
        /// The writer.
        /// </summary>
        public IWriter? Writer { get; internal set;  }
    }
}
