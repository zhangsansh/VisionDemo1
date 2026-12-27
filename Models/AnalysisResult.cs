using System;
using System.Collections.Generic;
using System.Drawing;

namespace VisionDemo1.Models
{
    /// <summary>单次视觉分析的量化指标（三层架构中作为跨层传输的数据契约）。</summary>
    public class VisionMetrics
    {
        public double Mean { get; set; }

        public double StdDev { get; set; }

        public double MinGray { get; set; }

        public double MaxGray { get; set; }

        /// <summary>边缘像素占比（%）。</summary>
        public double EdgeDensity { get; set; }

        public int ContourCount { get; set; }

        /// <summary>最大轮廓面积（mm²）。</summary>
        public double LargestAreaMm2 { get; set; }

        /// <summary>最大轮廓最小外接矩形宽（mm）。</summary>
        public double RectWidthMm { get; set; }

        /// <summary>最大轮廓最小外接矩形高（mm）。</summary>
        public double RectHeightMm { get; set; }

        /// <summary>最大轮廓周长（mm）。</summary>
        public double PerimeterMm { get; set; }

        /// <summary>圆度 4πA/P²（1 表示理论圆）。</summary>
        public double Circularity { get; set; }

        public double CentroidX { get; set; }

        public double CentroidY { get; set; }

        public long ElapsedMs { get; set; }

        /// <summary>综合评分 0-100（演示用启发式评分）。</summary>
        public double Score { get; set; }

        public bool IsOk { get; set; }

        public int RoiX { get; set; }

        public int RoiY { get; set; }

        public int RoiWidth { get; set; }

        public int RoiHeight { get; set; }
    }

    /// <summary>分析结果：包含可视化图像与图表数据，供视图层直接渲染。</summary>
    public class AnalysisResult : IDisposable
    {
        public VisionMetrics Metrics { get; set; }

        public Bitmap SourceImage { get; set; }

        public Bitmap ProcessedImage { get; set; }

        /// <summary>灰度直方图，256 个 bin。</summary>
        public int[] Histogram { get; set; }

        /// <summary>逐列灰度均值曲线（行方向投影）。</summary>
        public double[] ColumnProfile { get; set; }

        /// <summary>逐行灰度均值曲线（列方向投影）。</summary>
        public double[] RowProfile { get; set; }

        public string ImagePath { get; set; }

        public DateTime AnalysisTime { get; set; }

        public string Message { get; set; }

        public void Dispose()
        {
            if (SourceImage != null)
            {
                SourceImage.Dispose();
                SourceImage = null;
            }

            if (ProcessedImage != null)
            {
                ProcessedImage.Dispose();
                ProcessedImage = null;
            }
        }
    }

    /// <summary>工程列表项（ViewModel 展示模型）。</summary>
    public class ProjectListItem
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public string FilePath { get; set; }

        public DateTime ModifyTime { get; set; }

        public string ModifyTimeText
        {
            get { return ModifyTime.ToString("yyyy-MM-dd HH:mm"); }
        }

        public bool Exists { get; set; }
    }
}
