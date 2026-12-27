using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;
using VisionDemo1.BLL;
using VisionDemo1.Common;
using VisionDemo1.Models;

namespace VisionDemo1.ViewModels
{
    /// <summary>
    /// 检测记录页 ViewModel：按时间/结果查询记录，展示看板统计，支持导出 CSV 与清空。
    /// </summary>
    public class RecordViewModel : ObservableObject
    {
        private readonly IRecordService _records;
        private readonly IDialogService _dialog;
        private readonly ILogService _log;
        private readonly VisionSession _session;

        private DateTime _fromDate = DateTime.Today.AddDays(-7);
        private DateTime _toDate = DateTime.Today;
        private bool _okOnly;
        private string _statusText = "就绪";
        private RecordSummary _summary = new RecordSummary();

        public RecordViewModel()
        {
            _records = AppServices.RecordService;
            _dialog = AppServices.DialogService;
            _log = AppServices.Log;
            _session = AppServices.Session;

            RecordList = new BindingList<AnalysisRecord>();

            QueryCommand = new RelayCommand(Query);
            ExportCommand = new RelayCommand(Export);
            ClearCommand = new RelayCommand(Clear);
            TodayCommand = new RelayCommand(() =>
            {
                FromDate = DateTime.Today;
                ToDate = DateTime.Today;
                Query();
            });

            _session.ProjectChanged += (s, e) =>
            {
                OnPropertyChanged("ProjectText");
                Query();
            };

            Query();
        }

        public BindingList<AnalysisRecord> RecordList { get; private set; }

        public ICommand QueryCommand { get; private set; }

        public ICommand ExportCommand { get; private set; }

        public ICommand ClearCommand { get; private set; }

        public ICommand TodayCommand { get; private set; }

        public DateTime FromDate
        {
            get { return _fromDate; }
            set { SetProperty(ref _fromDate, value); }
        }

        public DateTime ToDate
        {
            get { return _toDate; }
            set { SetProperty(ref _toDate, value); }
        }

        public bool OkOnly
        {
            get { return _okOnly; }
            set { SetProperty(ref _okOnly, value); }
        }

        public string StatusText
        {
            get { return _statusText; }
            set { SetProperty(ref _statusText, value); }
        }

        public string ProjectText
        {
            get
            {
                VisionProject project = _session.CurrentProject;
                return project == null ? "当前工程：无" : "当前工程：" + project.Name;
            }
        }

        public string TotalText
        {
            get { return _summary.Total.ToString(); }
        }

        public string OkRateText
        {
            get { return _summary.OkRate.ToString("F1") + " %"; }
        }

        public string AvgScoreText
        {
            get { return _summary.AvgScore.ToString("F1"); }
        }

        public string AvgElapsedText
        {
            get { return _summary.AvgElapsedMs.ToString("F0") + " ms"; }
        }

        public void Query()
        {
            VisionProject project = _session.CurrentProject;
            RecordList.RaiseListChangedEvents = false;
            RecordList.Clear();

            if (project == null)
            {
                RecordList.RaiseListChangedEvents = true;
                RecordList.ResetBindings();
                UpdateSummary(new RecordSummary());
                StatusText = "当前没有打开的工程，无法查询记录。";
                return;
            }

            try
            {
                DateTime from = FromDate.Date;
                DateTime to = ToDate.Date.AddDays(1).AddSeconds(-1);
                IList<AnalysisRecord> list = _records.Query(project.Id, from, to, OkOnly);
                foreach (AnalysisRecord record in list)
                {
                    RecordList.Add(record);
                }

                RecordList.RaiseListChangedEvents = true;
                RecordList.ResetBindings();

                UpdateSummary(_records.Summarize(list));
                StatusText = string.Format("查询完成：{0} 条记录（{1:yyyy-MM-dd} ~ {2:yyyy-MM-dd}）",
                    list.Count, FromDate, ToDate);
            }
            catch (Exception ex)
            {
                _log.Error("查询检测记录失败", ex);
                StatusText = "查询失败：" + ex.Message;
            }
        }

        private void UpdateSummary(RecordSummary summary)
        {
            _summary = summary ?? new RecordSummary();
            OnPropertyChanged("TotalText", "OkRateText", "AvgScoreText", "AvgElapsedText");
        }

        private void Export()
        {
            if (RecordList.Count == 0)
            {
                _dialog.ShowWarning("当前没有可导出的记录。");
                return;
            }

            string fileName = string.Format("检测记录_{0:yyyyMMdd_HHmm}.csv", DateTime.Now);
            string path = _dialog.SaveFile("导出检测记录", "CSV 文件 (*.csv)|*.csv", fileName, AppPaths.DataDirectory);
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            try
            {
                int count = _records.ExportCsv(RecordList, path);
                _log.Info(string.Format("导出检测记录 {0} 条 -> {1}", count, path));
                StatusText = string.Format("已导出 {0} 条记录：{1}", count, path);
                _dialog.ShowInfo("导出成功，共 " + count + " 条记录。\r\n" + path);
            }
            catch (Exception ex)
            {
                _log.Error("导出检测记录失败", ex);
                _dialog.ShowError("导出失败：" + ex.Message);
            }
        }

        private void Clear()
        {
            VisionProject project = _session.CurrentProject;
            if (project == null)
            {
                _dialog.ShowWarning("当前没有打开的工程。");
                return;
            }

            if (!_dialog.Confirm("确定清空当前工程的全部检测记录吗？该操作不可恢复。"))
            {
                return;
            }

            try
            {
                _records.Clear(project.Id);
                _log.Warn("清空检测记录：" + project.Name);
                Query();
            }
            catch (Exception ex)
            {
                _log.Error("清空检测记录失败", ex);
                _dialog.ShowError("清空失败：" + ex.Message);
            }
        }
    }
}
