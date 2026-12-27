using System;

namespace VisionDemo1.Models
{
    /// <summary>日志级别。</summary>
    public enum LogLevel
    {
        Info = 0,
        Warn = 1,
        Error = 2
    }

    /// <summary>一条运行日志。</summary>
    public class LogEntry
    {
        public LogEntry()
        {
        }

        public LogEntry(LogLevel level, string message)
        {
            Level = level;
            Message = message;
            Time = DateTime.Now;
        }

        public DateTime Time { get; set; }

        public LogLevel Level { get; set; }

        public string Message { get; set; }

        public string LevelText
        {
            get
            {
                switch (Level)
                {
                    case LogLevel.Warn:
                        return "警告";
                    case LogLevel.Error:
                        return "错误";
                    default:
                        return "信息";
                }
            }
        }

        public string TimeText
        {
            get { return Time.ToString("HH:mm:ss.fff"); }
        }
    }
}
