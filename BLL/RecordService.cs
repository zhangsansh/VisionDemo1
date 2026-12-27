using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using VisionDemo1.DAL;
using VisionDemo1.Models;

namespace VisionDemo1.BLL
{
    /// <summary>业务逻辑层契约：检测记录查询、归档、导出与统计。</summary>
    public interface IRecordService
    {
        IList<AnalysisRecord> Query(string projectId, DateTime from, DateTime to, bool okOnly);

        void Append(AnalysisRecord record);

        void Clear(string projectId);

        int ExportCsv(IEnumerable<AnalysisRecord> records, string filePath);

        RecordSummary Summarize(IEnumerable<AnalysisRecord> records);
    }

    /// <summary>检测记录业务实现：把仓储的原始记录加工成可直接统计/导出的数据。</summary>
    public class RecordService : IRecordService
    {
        private readonly IRecordRepository _repository;

        public RecordService(IRecordRepository repository)
        {
            if (repository == null)
            {
                throw new ArgumentNullException("repository");
            }

            _repository = repository;
        }

        public IList<AnalysisRecord> Query(string projectId, DateTime from, DateTime to, bool okOnly)
        {
            List<AnalysisRecord> list = new List<AnalysisRecord>();
            if (string.IsNullOrWhiteSpace(projectId))
            {
                return list;
            }

            IList<AnalysisRecord> all = _repository.Load(projectId);
            foreach (AnalysisRecord record in all)
            {
                if (record.Time < from || record.Time > to)
                {
                    continue;
                }

                if (okOnly && !record.IsOk)
                {
                    continue;
                }

                list.Add(record);
            }

            list.Sort((a, b) => b.Time.CompareTo(a.Time));
            return list;
        }

        public void Append(AnalysisRecord record)
        {
            _repository.Append(record);
        }

        public void Clear(string projectId)
        {
            _repository.Clear(projectId);
        }

        public int ExportCsv(IEnumerable<AnalysisRecord> records, string filePath)
        {
            if (records == null)
            {
                throw new ArgumentNullException("records");
            }

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("未指定导出路径。", "filePath");
            }

            StringBuilder builder = new StringBuilder();
            builder.AppendLine("时间,工程,图像,灰度均值,对比度,边缘密度(%),轮廓数,宽度(mm),高度(mm),面积(mm2),耗时(ms),评分,结果");

            int count = 0;
            foreach (AnalysisRecord r in records)
            {
                builder.AppendLine(string.Join(",", new[]
                {
                    r.Time.ToString("yyyy-MM-dd HH:mm:ss"),
                    Csv(r.ProjectName),
                    Csv(r.ImageName),
                    r.Mean.ToString("F2", CultureInfo.InvariantCulture),
                    r.StdDev.ToString("F2", CultureInfo.InvariantCulture),
                    r.EdgeDensity.ToString("F3", CultureInfo.InvariantCulture),
                    r.ContourCount.ToString(CultureInfo.InvariantCulture),
                    r.WidthMm.ToString("F3", CultureInfo.InvariantCulture),
                    r.LengthMm.ToString("F3", CultureInfo.InvariantCulture),
                    r.AreaMm2.ToString("F3", CultureInfo.InvariantCulture),
                    r.ElapsedMs.ToString(CultureInfo.InvariantCulture),
                    r.Score.ToString("F1", CultureInfo.InvariantCulture),
                    r.ResultText
                }));
                count++;
            }

            string directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(filePath, builder.ToString(), new UTF8Encoding(true));
            return count;
        }

        public RecordSummary Summarize(IEnumerable<AnalysisRecord> records)
        {
            RecordSummary summary = new RecordSummary { MinScore = 100, MaxScore = 0 };
            if (records == null)
            {
                return summary;
            }

            double scoreSum = 0;
            long elapsedSum = 0;
            foreach (AnalysisRecord r in records)
            {
                summary.Total++;
                if (r.IsOk)
                {
                    summary.OkCount++;
                }
                else
                {
                    summary.NgCount++;
                }

                scoreSum += r.Score;
                elapsedSum += r.ElapsedMs;
                summary.MinScore = Math.Min(summary.MinScore, r.Score);
                summary.MaxScore = Math.Max(summary.MaxScore, r.Score);
            }

            if (summary.Total > 0)
            {
                summary.OkRate = Math.Round(summary.OkCount * 100.0 / summary.Total, 1);
                summary.AvgScore = Math.Round(scoreSum / summary.Total, 1);
                summary.AvgElapsedMs = Math.Round(elapsedSum / (double)summary.Total, 1);
            }

            return summary;
        }

        private static string Csv(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            if (value.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0)
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            return value;
        }
    }
}
