using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using VisionDemo1.Models;

namespace VisionDemo1.Common
{
    /// <summary>日志服务约定（BLL 与 ViewModel 只依赖接口，便于替换与单元测试）。</summary>
    public interface ILogService
    {
        IList<LogEntry> Entries { get; }

        string LogDirectory { get; }

        event Action<LogEntry> EntryAdded;

        void Info(string message);

        void Warn(string message);

        void Error(string message);

        void Error(string message, Exception ex);
    }

    /// <summary>按天写文件的日志服务，实现线程安全的缓存 + 落盘。</summary>
    public class LogService : ILogService
    {
        private readonly object _sync = new object();
        private readonly List<LogEntry> _entries = new List<LogEntry>();
        private readonly string _logDirectory;

        public LogService(string logDirectory)
        {
            _logDirectory = logDirectory;
            Directory.CreateDirectory(_logDirectory);
        }

        public IList<LogEntry> Entries
        {
            get
            {
                lock (_sync)
                {
                    return new List<LogEntry>(_entries);
                }
            }
        }

        public string LogDirectory
        {
            get { return _logDirectory; }
        }

        public event Action<LogEntry> EntryAdded;

        public void Info(string message)
        {
            Write(new LogEntry(LogLevel.Info, message));
        }

        public void Warn(string message)
        {
            Write(new LogEntry(LogLevel.Warn, message));
        }

        public void Error(string message)
        {
            Write(new LogEntry(LogLevel.Error, message));
        }

        public void Error(string message, Exception ex)
        {
            string detail = ex == null ? message : string.Format("{0}：{1}", message, ex.Message);
            Write(new LogEntry(LogLevel.Error, detail));
        }

        private void Write(LogEntry entry)
        {
            lock (_sync)
            {
                _entries.Add(entry);
                if (_entries.Count > 2000)
                {
                    _entries.RemoveRange(0, 500);
                }

                try
                {
                    string file = Path.Combine(_logDirectory, entry.Time.ToString("yyyyMMdd") + ".log");
                    File.AppendAllText(
                        file,
                        string.Format("{0} [{1}] {2}{3}", entry.Time.ToString("yyyy-MM-dd HH:mm:ss.fff"), entry.LevelText, entry.Message, Environment.NewLine),
                        new UTF8Encoding(true));
                }
                catch
                {
                    // 日志写盘失败不应影响主流程
                }
            }

            Action<LogEntry> handler = EntryAdded;
            if (handler != null)
            {
                handler(entry);
            }
        }
    }
}
