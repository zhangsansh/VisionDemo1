using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using VisionDemo1.ViewModels;

namespace VisionDemo1.Views.Pages
{
    /// <summary>“视觉分析 / 分析图表”页面：直方图、投影曲线、评分趋势。</summary>
    public partial class ChartsUC : UserControl
    {
        private readonly ChartViewModel _vm;

        public ChartsUC()
        {
            InitializeComponent();

            _vm = new ChartViewModel();
            ConfigureCharts();
            BindData();
            RenderAll();
        }

        private void ConfigureCharts()
        {
            // 1) 灰度直方图
            chartHist.Titles.Clear();
            chartHist.Titles.Add(new Title("灰度直方图（256 bin）", Docking.Top, new Font("Microsoft YaHei UI", 10F, FontStyle.Bold), Color.FromArgb(60, 60, 60)));
            chartHist.ChartAreas[0].AxisX.Title = "灰度值";
            chartHist.ChartAreas[0].AxisY.Title = "像素数";
            chartHist.ChartAreas[0].AxisX.Minimum = 0;
            chartHist.ChartAreas[0].AxisX.Maximum = 255;
            chartHist.ChartAreas[0].AxisX.Interval = 32;
            chartHist.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.Gainsboro;
            chartHist.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.Gainsboro;
            chartHist.Series.Clear();
            Series hist = new Series("灰度分布");
            hist.ChartType = SeriesChartType.Column;
            hist.Color = Color.FromArgb(70, 130, 180);
            hist.IsVisibleInLegend = false;
            chartHist.Series.Add(hist);

            // 2) 灰度投影曲线
            chartProfile.Titles.Clear();
            chartProfile.Titles.Add(new Title("灰度投影曲线（逐列均值）", Docking.Top, new Font("Microsoft YaHei UI", 10F, FontStyle.Bold), Color.FromArgb(60, 60, 60)));
            chartProfile.ChartAreas[0].AxisY.Title = "灰度值";
            chartProfile.ChartAreas[0].AxisY.Minimum = 0;
            chartProfile.ChartAreas[0].AxisY.Maximum = 255;
            chartProfile.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.Gainsboro;
            chartProfile.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.Gainsboro;
            chartProfile.Series.Clear();
            Series profile = new Series("投影");
            profile.ChartType = SeriesChartType.Line;
            profile.BorderWidth = 2;
            profile.Color = Color.FromArgb(0, 150, 136);
            profile.IsVisibleInLegend = false;
            chartProfile.Series.Add(profile);

            // 3) 评分趋势
            chartTrend.Titles.Clear();
            chartTrend.Titles.Add(new Title("评分趋势（最近 30 次）", Docking.Top, new Font("Microsoft YaHei UI", 10F, FontStyle.Bold), Color.FromArgb(60, 60, 60)));
            chartTrend.ChartAreas[0].AxisY.Title = "评分";
            chartTrend.ChartAreas[0].AxisY.Minimum = 0;
            chartTrend.ChartAreas[0].AxisY.Maximum = 100;
            chartTrend.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.Gainsboro;
            chartTrend.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.Gainsboro;
            chartTrend.Series.Clear();
            Series trend = new Series("评分");
            trend.ChartType = SeriesChartType.Line;
            trend.BorderWidth = 2;
            trend.MarkerStyle = MarkerStyle.Circle;
            trend.MarkerSize = 7;
            trend.Color = Color.FromArgb(205, 92, 92);
            trend.IsVisibleInLegend = false;
            chartTrend.Series.Add(trend);
        }

        private void BindData()
        {
            btnRefresh.Click += (s, e) => _vm.RefreshCommand.Execute(null);
            _vm.DataChanged += RenderAll;

            _vm.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == "HeaderText")
                {
                    lblHeader.Text = _vm.HeaderText;
                }
                else if (e.PropertyName == "StatusText")
                {
                    lblStatus.Text = _vm.StatusText;
                }
            };

            lblHeader.Text = _vm.HeaderText;
            lblStatus.Text = _vm.StatusText;
        }

        private void RenderAll()
        {
            RenderHistogram();
            RenderProfile();
            RenderTrend();
            lblHeader.Text = _vm.HeaderText;
            lblStatus.Text = _vm.StatusText;
        }

        private void RenderHistogram()
        {
            Series series = chartHist.Series[0];
            series.Points.Clear();
            int[] bins = _vm.Histogram;
            if (bins == null)
            {
                return;
            }

            for (int i = 0; i < bins.Length; i++)
            {
                DataPoint point = new DataPoint(i, bins[i]);
                point.ToolTip = string.Format("灰度 {0}：{1} 像素", i, bins[i]);
                series.Points.Add(point);
            }
        }

        private void RenderProfile()
        {
            Series series = chartProfile.Series[0];
            series.Points.Clear();
            double[] data = _vm.ColumnProfile;
            if (data == null || data.Length == 0)
            {
                return;
            }

            for (int i = 0; i < data.Length; i++)
            {
                series.Points.AddXY(i, Math.Round(data[i], 2));
            }
        }

        private void RenderTrend()
        {
            Series series = chartTrend.Series[0];
            series.Points.Clear();
            if (_vm.Trend.Count == 0)
            {
                return;
            }

            foreach (TrendPoint point in _vm.Trend)
            {
                DataPoint dp = new DataPoint(point.Index, point.Score);
                dp.ToolTip = string.Format("{0}  评分 {1:F1}  {2}", point.TimeText, point.Score, point.IsOk ? "OK" : "NG");
                if (!point.IsOk)
                {
                    dp.MarkerStyle = MarkerStyle.Diamond;
                    dp.MarkerColor = Color.Firebrick;
                }

                series.Points.Add(dp);
            }
        }
    }
}
