using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Input;
using VisionDemo1.BLL;
using VisionDemo1.Common;
using VisionDemo1.Models;

namespace VisionDemo1.ViewModels
{
    /// <summary>运行日志页 ViewModel：实时显示日志并可打开日志目录。</summary>
    public class LogViewModel : ObservableObject
    {
        private readonly ILogService _log;
        private string _statusText = "日志实时刷新";

        public LogViewModel()
        {
            _log = AppServices.Log;
            Entries = new BindingList<LogEntry>();

            foreach (LogEntry entry in _log.Entries)
            {
                Entries.Add(entry);
            }

            _log.EntryAdded += OnEntryAdded;

            ClearCommand = new RelayCommand(() =>
            {
                Entries.Clear();
                StatusText = "已清空界面日志（磁盘日志保留）";
            });

            OpenFolderCommand = new RelayCommand(() =>
            {
                try
                {
                    Process.Start("explorer.exe", _log.LogDirectory);
                }
                catch (Exception ex)
                {
                    StatusText = "打开日志目录失败：" + ex.Message;
                }
            });
        }

        public BindingList<LogEntry> Entries { get; private set; }

        public ICommand ClearCommand { get; private set; }

        public ICommand OpenFolderCommand { get; private set; }

        public string LogDirectoryText
        {
            get { return "日志目录：" + _log.LogDirectory; }
        }

        public string StatusText
        {
            get { return _statusText; }
            set { SetProperty(ref _statusText, value); }
        }

        private void OnEntryAdded(LogEntry entry)
        {
            // 日志可能来自后台线程，BindingList 非线程安全，这里忽略跨线程异常交由界面自行刷新
            try
            {
                Entries.Add(entry);
                while (Entries.Count > 500)
                {
                    Entries.RemoveAt(0);
                }
            }
            catch (InvalidOperationException)
            {
            }
        }
    }
}
