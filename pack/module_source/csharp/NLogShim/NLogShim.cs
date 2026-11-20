using System;
using System.Collections.Generic;

namespace NLog
{
    public class LogLevel
    {
        public string Name { get; private set; }
        public int Ordinal { get; private set; }

        private LogLevel(string name, int ordinal) { Name = name; Ordinal = ordinal; }

        public static readonly LogLevel Trace = new LogLevel("Trace", 0);
        public static readonly LogLevel Debug = new LogLevel("Debug", 1);
        public static readonly LogLevel Info = new LogLevel("Info", 2);
        public static readonly LogLevel Warn = new LogLevel("Warn", 3);
        public static readonly LogLevel Error = new LogLevel("Error", 4);
        public static readonly LogLevel Fatal = new LogLevel("Fatal", 5);
        public static readonly LogLevel Off = new LogLevel("Off", 6);

        public override string ToString() { return Name; }
    }

    public class Logger
    {
        private LogLevel _minLevel = LogLevel.Info;

        internal void SetMinLevel(LogLevel level) { _minLevel = level; }

        private bool IsEnabled(LogLevel level) { return level.Ordinal >= _minLevel.Ordinal; }

        public void Trace(string message) { if (IsEnabled(LogLevel.Trace)) Write("TRACE", message); }
        public void Trace(string format, params object[] args) { if (IsEnabled(LogLevel.Trace)) Write("TRACE", string.Format(format, args)); }
        public void Debug(string message) { if (IsEnabled(LogLevel.Debug)) Write("DEBUG", message); }
        public void Debug(string format, params object[] args) { if (IsEnabled(LogLevel.Debug)) Write("DEBUG", string.Format(format, args)); }
        public void Info(string message) { if (IsEnabled(LogLevel.Info)) Write("INFO", message); }
        public void Info(string format, params object[] args) { if (IsEnabled(LogLevel.Info)) Write("INFO", string.Format(format, args)); }
        public void Warn(string message) { if (IsEnabled(LogLevel.Warn)) Write("WARN", message); }
        public void Warn(string format, params object[] args) { if (IsEnabled(LogLevel.Warn)) Write("WARN", string.Format(format, args)); }
        public void Error(string message) { if (IsEnabled(LogLevel.Error)) Write("ERROR", message); }
        public void Error(string format, params object[] args) { if (IsEnabled(LogLevel.Error)) Write("ERROR", string.Format(format, args)); }
        public void Fatal(string message) { if (IsEnabled(LogLevel.Fatal)) Write("FATAL", message); }
        public void Fatal(string format, params object[] args) { if (IsEnabled(LogLevel.Fatal)) Write("FATAL", string.Format(format, args)); }

        private void Write(string level, string message) { Console.WriteLine("[{0}] {1}", level, message); }
    }

    public static class LogManager
    {
        private static LogLevel _globalMinLevel = LogLevel.Info;
        private static LoggingConfiguration _configuration;

        public static LoggingConfiguration Configuration
        {
            get { return _configuration; }
            set
            {
                _configuration = value;
                if (value != null && value.MinLevel != null)
                    _globalMinLevel = value.MinLevel;
            }
        }

        public static Logger GetCurrentClassLogger()
        {
            var logger = new Logger();
            logger.SetMinLevel(_globalMinLevel);
            return logger;
        }
    }

    public class LoggingConfiguration
    {
        internal LogLevel MinLevel { get; private set; }

        public void AddRule(LogLevel minLevel, LogLevel maxLevel, Target target, string loggerNamePattern)
        {
            MinLevel = minLevel;
        }
    }

    public abstract class Target
    {
        public string Name { get; set; }
        public string Layout { get; set; }
    }
}

namespace NLog.Targets
{
    public class ColoredConsoleTarget : Target
    {
        public List<ConsoleRowHighlightingRule> RowHighlightingRules { get; private set; }

        public ColoredConsoleTarget()
        {
            RowHighlightingRules = new List<ConsoleRowHighlightingRule>();
        }
    }

    public class ConsoleRowHighlightingRule
    {
        public string Condition { get; set; }
        public ConsoleOutputColor ForegroundColor { get; set; }
    }

    public enum ConsoleOutputColor
    {
        NoChange, Black, DarkBlue, DarkGreen, DarkCyan, DarkRed, DarkMagenta,
        DarkYellow, Gray, DarkGray, Blue, Green, Cyan, Red, Magenta, Yellow, White
    }
}

namespace NLog.Config
{
    // Re-export LoggingConfiguration so "using NLog.Config" resolves
}
