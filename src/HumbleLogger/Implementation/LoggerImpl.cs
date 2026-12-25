using System.Text;
using PluginApi.Logging;
using Service.Utils;

namespace Service.Logger
{
    internal class LoggerImpl : ILogger, IInternalLogger
    {
        #region [private]

        private string? _key;
        private List<Tuple<string, string>> _tokens;
        private LogLevel _traceLevel;
        private StringBuilder _builder;
        private StringBuilder _trace;

        #endregion

        public LoggerImpl(string name)
        {
            Name = name;
            LogLevel = LogLevel.Low;
            _tokens = new List<Tuple<string, string>>();
            _builder = new StringBuilder();
            _trace = new StringBuilder();
        }

        #region ILogger interface

        public event EventHandler<string>? NewTrace;

        public LogLevel LogLevel { get; set; }

        public IWriter? Writer { get; set; }

        public string Name { get; private set; }

        public Action? Pre { get; set; }

        public Action? Post { get; set; }

        public ILogger High()
        {
            _traceLevel = LogLevel.High;
            return this;
        }

        public ILogger Low()
        {
            _traceLevel = LogLevel.Low;
            return this;
        }

        public bool WillLog(LogLevel level)
        {
            if (Writer == null)
            {
                return false;
            }

            return level >= Writer.LogLevel;
        }

        public ILogger Key(string key)
        {
            _key = key;
            return this;
        }

        public ILogger T(string key, string value)
        {
            _tokens.Add(new Tuple<string, string>(key, value));
            return this;
        }

        public ILogger T(string key, int value)
        {
            return T(key, value + "");
        }

        public void LogException(Exception exc)
        {
            Pre?.Invoke();
            Exception? e = exc;
            int lvl = 0;
            while (e != null)
            {
                _trace.Append($"Exception lvl #{lvl}: {e.Message} StackTrace: {e.StackTrace.Flatten()}");
                e = e.InnerException;
                lvl++;
            }
            Post?.Invoke();

            _builder.Append(DateTime.Now.ToString("HH:MM:ss.ffffff"))
                        .Append('-')
                        .Append(_trace.Length.ToString("00000"))
                        .Append('-')
                        .Append(_trace);
            NewTrace?.Invoke(this, _builder.ToString() ?? "");

            Reset();
        }

        public void TraceFlat(string trace)
        {
            _builder.Append(DateTime.Now.ToString("HH:MM:ss.ffffff"))
                        .Append('-')
                        .Append(trace.Length.ToString("00000"))
                        .Append('-')
                        .Append(trace);
            NewTrace?.Invoke(this, _builder.ToString() ?? "");
        }

        public void Flush()
        {
            if (!WillLog(_traceLevel))
            {
                Reset();
                return;
            }

            Pre?.Invoke();

            if (!string.IsNullOrEmpty(_key))
            {
                _trace.Append($"{{{_key}}}");
            }

            if (_tokens.Count > 0)
            {
                foreach (var t in _tokens)
                {
                    if (_trace.Length > 0)
                    {
                        _trace.Append(' ');
                    }
                    _trace.Append($"{t.Item1} {{{t.Item2}}}");
                }
            }

            if (!string.IsNullOrEmpty(Name))
            {
                if (_trace.Length > 0)
                {
                    _trace.Append(' ');
                }
                _trace.Append($"src {{{Name}}}");
            }

            Post?.Invoke();

            _builder.Append(DateTime.Now.ToString("dd-MM-yyy_HH:mm:ss.ffffff"))
                        .Append('-')
                        .Append(_trace.Length.ToString("00000"))
                        .Append('-')
                        .Append(_trace);

            NewTrace?.Invoke(this, _builder.ToString() ?? "");
            Reset();
        }

        #endregion

        private void Reset()
        {
            _builder.Clear();
            _trace.Clear();
            _key = null;
            _tokens.Clear();
            _traceLevel = LogLevel;
        }

        public void Dispose()
        {
            Reset();
            Pre = null;
            Post = null;
            Writer = null;
            NewTrace = null;
        }
    }
}
