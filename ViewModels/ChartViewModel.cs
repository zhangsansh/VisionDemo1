using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;
using VisionDemo1.BLL;
using VisionDemo1.Common;
using VisionDemo1.Models;

namespace VisionDemo1.ViewModels
{
    /// <summary>评分趋势点。</summary>
    public class TrendPoint
    {
        public int Index { get; set; }

        public double Score { get; set; }

        public string TimeText { get; set; }

        public bool IsOk { get; set; }
    }

    /// <summary>
    /// 分析图表页 ViewModel：把最近一次分析结果整理成图表数据（直方图、投影曲线、评分趋势）。
    /// 具体绘制由视图完成，VM 只提供数据与刷新通知。
    /// </summary>
    public class ChartViewModel : ObservableObject
    {
        private readonly VisionSession _session;
        private readonly IRecordService _records;
        private int[] _histogram = new int[256];
        private double[] _columnProfile = new double[0];
        private double[] _rowProfile = new double[0];
        private string _statusText = "执行分析后自动刷新图表";

        public ChartViewModel()
        {
            _session = AppServices.Session;
            _records = AppServices.RecordService;
            Trend = new BindingList<TrendPoint>();

            RefreshCommand = new RelayCommand(Refresh);

            _session.AnalysisCompleted += (s, e) => Refresh();
            _session.ProjectChanged += (s, e) => Refresh();
            Refresh();
        }

        /// <summary>数据变化通知，视图据此重绘 Chart。</summary>
        public event Action DataChanged;

        public BindingList<TrendPoint> Trend { get; private set; }

        public ICommand RefreshCommand { get; private set; }

        public int[] Histogram
        {
            get { return _histogram; }
            private set { _histogram = value; }
        }

        public double[] ColumnProfile
        {
            get { return _columnProfile; }
            private set { _columnProfile = value; }
        }

        public double[] RowProfile
        {
            get { return _rowProfile; }
            private set { _rowProfile = value; }
        }

        public string StatusText
        {
            get { return _statusText; }
            set { SetProperty(ref _statusText, value); }
        }

        public string HeaderText
        {
            get
            {
                AnalysisResult result = _session.LastResult;
                if (result == null)
                {
                    return "尚无分析数据";
                }

                return string.Format("图像：{0}    评分：{1:F1}    结果：{2}    耗时：{3} ms",
                    System.IO.Path.GetFileName(result.ImagePath),
                    result.Metrics.Score,
                    result.Metrics.IsOk ? "OK" : "NG",
                    result.Metrics.ElapsedMs);
            }
        }

        public void Refresh()
        {
            AnalysisResult result = _session.LastResult;
            if (result != null)
            {
                Histogram = result.Histogram ?? new int[256];
                ColumnProfile = result.ColumnProfile ?? new double[0];
                RowProfile = result.RowProfile ?? new double[0];
                StatusText = string.Format("直方图 256 bin｜投影曲线 {0} 点", ColumnProfile.Length);
            }
            else
            {
                Histogram = new int[256];
                ColumnProfile = new double[0];
                RowProfile = new double[0];
                StatusText = "尚无分析数据，请先在“图像处理与测量”页执行分析。";
            }

            RefreshTrend();
            OnPropertyChanged("HeaderText");

            Action handler = DataChanged;
            if (handler != null)
            {
                handler();
            }
        }

        private void RefreshTrend()
        {
            Trend.RaiseListChangedEvents = false;
            Trend.Clear();

            VisionProject project = _session.CurrentProject;
            if (project != null)
            {
                IList<AnalysisRecord> records = _records.Query(project.Id, DateTime.Today.AddDays(-7), DateTime.Now, false);
                int count = Math.Min(30, records.Count);
                // 记录按时间倒序返回，图表按时间正序展示
                List<AnalysisRecord> ordered = new List<AnalysisRecord>();
                for (int i = 0; i < records.Count; i++)
                {
                    ordered.Add(records[i]);
                }

                ordered.Reverse();
                int start = Math.Max(0, ordered.Count - count);
                for (int i = start; i < ordered.Count; i++)
                {
                    AnalysisRecord record = ordered[i];
                    Trend.Add(new TrendPoint
                    {
                        Index = Trend.Count + 1,
                        Score = record.Score,
                        TimeText = record.Time.ToString("MM-dd HH:mm"),
                        IsOk = record.IsOk
                    });
                }
            }

            Trend.RaiseListChangedEvents = true;
            Trend.ResetBindings();
        }
    }
}
