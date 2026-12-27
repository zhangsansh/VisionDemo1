using System;

namespace VisionDemo1.Models
{
    /// <summary>
    /// 一条检测记录（持久化到 Data\Records\{工程ID}.json）。
    /// 检测记录是“数据统计分析”页的数据来源。
    /// </summary>
    public class AnalysisRecord
    {
        public string Id { get; set; }

        public string ProjectId { get; set; }

        public string ProjectName { get; set; }

        public string ImagePath { get; set; }

        public DateTime Time { get; set; }

        public double Mean { get; set; }

        public double StdDev { get; set; }

        public double EdgeDensity { get; set; }

        public int ContourCount { get; set; }

        public double LengthMm { get; set; }

        public double WidthMm { get; set; }

        public double AreaMm2 { get; set; }

        public long ElapsedMs { get; set; }

        public double Score { get; set; }

        public bool IsOk { get; set; }

        public string ResultText
        {
            get { return IsOk ? "OK" : "NG"; }
        }

        public string TimeText
        {
            get { return Time.ToString("yyyy-MM-dd HH:mm:ss"); }
        }

        public string ImageName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(ImagePath))
                {
                    return string.Empty;
                }

                try
                {
                    return System.IO.Path.GetFileName(ImagePath);
                }
                catch
                {
                    return ImagePath;
                }
            }
        }

        public static AnalysisRecord FromResult(string projectId, string projectName, AnalysisResult result)
        {
            if (result == null || result.Metrics == null)
            {
                throw new ArgumentNullException("result");
            }

            VisionMetrics m = result.Metrics;
            return new AnalysisRecord
            {
                Id = Guid.NewGuid().ToString("N"),
                ProjectId = projectId,
                ProjectName = projectName,
                ImagePath = result.ImagePath,
                Time = result.AnalysisTime,
                Mean = m.Mean,
                StdDev = m.StdDev,
                EdgeDensity = m.EdgeDensity,
                ContourCount = m.ContourCount,
                LengthMm = m.RectHeightMm,
                WidthMm = m.RectWidthMm,
                AreaMm2 = m.LargestAreaMm2,
                ElapsedMs = m.ElapsedMs,
                Score = m.Score,
                IsOk = m.IsOk
            };
        }
    }

    /// <summary>记录统计摘要，用于记录页顶部看板。</summary>
    public class RecordSummary
    {
        public int Total { get; set; }

        public int OkCount { get; set; }

        public int NgCount { get; set; }

        public double OkRate { get; set; }

        public double AvgScore { get; set; }

        public double AvgElapsedMs { get; set; }

        public double MaxScore { get; set; }

        public double MinScore { get; set; }
    }
}
