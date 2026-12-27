using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using VisionDemo1.Common;
using VisionDemo1.Models;

namespace VisionDemo1.BLL
{
    /// <summary>
    /// Job 业务契约：把一次流程执行结果转成 Job 报告、累计 Pass/Fail 统计、
    /// 维护最近若干次运行历史，并可导出报告 / 追加 Job 运行日志。
    /// </summary>
    public interface IJobService
    {
        /// <summary>当前会话的累计统计（PASS / FAIL / 合格率）。</summary>
        JobStatistics Statistics { get; }

        /// <summary>最近一次运行的报告，未运行时为 null。</summary>
        JobReport LastReport { get; }

        /// <summary>最近的运行历史（最新的在最前面，最多 50 条）。</summary>
        ReadOnlyCollection<JobReport> History { get; }

        /// <summary>把一次执行结果登记为 Job 报告：累计统计 + 追加历史 + 按配置写运行日志。</summary>
        JobReport Record(FlowRunResult result, VisionProject project);

        /// <summary>清零统计（不影响历史报告）。</summary>
        void ResetStatistics();

        /// <summary>把报告导出为文本文件，返回实际写入的路径。</summary>
        string ExportReport(JobReport report, string filePath);

        /// <summary>Job 运行日志路径（Data\Jobs\{Job 名}.job.log）。</summary>
        string GetJobLogPath(string jobName);
    }

    /// <summary>
    /// Job 业务实现。统计与历史保存在内存（一个会话一份），运行日志按 Job 名追加到 Data\Jobs。
    /// </summary>
    public class JobService : IJobService
    {
        private const int MaxHistory = 50;
        private readonly ILogService _log;
        private readonly List<JobReport> _history = new List<JobReport>();

        public JobService(ILogService log)
        {
            _log = log;
            Statistics = new JobStatistics();
        }

        public JobStatistics Statistics { get; private set; }

        public JobReport LastReport { get; private set; }

        public ReadOnlyCollection<JobReport> History
        {
            get { return _history.AsReadOnly(); }
        }

        public JobReport Record(FlowRunResult result, VisionProject project)
        {
            if (result == null)
            {
                throw new ArgumentNullException("result");
            }

            JobReport report = Build(result, project);
            Statistics.Add(report.Verdict);
            LastReport = report;

            _history.Insert(0, report);
            while (_history.Count > MaxHistory)
            {
                _history.RemoveAt(_history.Count - 1);
            }

            if (project != null && project.Job != null && project.Job.AutoAppendRecord)
            {
                AppendJobLog(project.Job.Name, report);
            }

            return report;
        }

        public void ResetStatistics()
        {
            Statistics.Reset();
        }

        public string GetJobLogPath(string jobName)
        {
            string safe = AppPaths.ToSafeFileName(string.IsNullOrWhiteSpace(jobName) ? "Job1" : jobName);
            string directory = Path.Combine(AppPaths.DataDirectory, "Jobs");
            return Path.Combine(directory, safe + ".job.log");
        }

        public string ExportReport(JobReport report, string filePath)
        {
            if (report == null)
            {
                throw new ArgumentNullException("report");
            }

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("报告导出路径为空。", "filePath");
            }

            string directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(filePath, report.ToText(), new UTF8Encoding(true));
            _log.Info("导出 Job 报告：" + filePath + "（" + report.VerdictText + "）");
            return filePath;
        }

        /// <summary>把执行结果整理成 Job 报告：输出值按指标目录补名称与单位。</summary>
        public static JobReport Build(FlowRunResult result, VisionProject project)
        {
            JobReport report = new JobReport
            {
                JobName = project == null || project.Job == null || string.IsNullOrWhiteSpace(project.Job.Name)
                    ? "Job1"
                    : project.Job.Name,
                Verdict = result.Verdict,
                RunTime = DateTime.Now,
                ElapsedMs = result.ElapsedMs,
                StepCount = result.Steps.Count
            };

            // 指标值的来源工具：从每个步骤自己的输出端子反查，报告里可追溯
            Dictionary<string, string> owners = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (FlowStepResult step in result.Steps)
            {
                if (step.Succeeded)
                {
                    report.SuccessCount++;
                }
                else
                {
                    report.FailedSteps.Add(string.Format("{0}（{1}）：{2}",
                        step.Title, step.GroupName, step.Message));
                }

                foreach (KeyValuePair<string, double> pair in step.Values)
                {
                    owners[pair.Key] = step.Title;
                }
            }

            List<string> keys = new List<string>(result.Values.Keys);
            keys.Sort(StringComparer.OrdinalIgnoreCase);
            foreach (string key in keys)
            {
                JobMetricSpec spec = JobMetricCatalog.Get(key);
                string owner;
                owners.TryGetValue(key, out owner);
                report.Values.Add(new JobValue
                {
                    Key = key,
                    Label = spec.Label,
                    Value = result.Values[key],
                    Unit = spec.Unit,
                    Source = owner ?? string.Empty
                });
            }

            return report;
        }

        private void AppendJobLog(string jobName, JobReport report)
        {
            try
            {
                string path = GetJobLogPath(jobName);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                StringBuilder builder = new StringBuilder();
                builder.Append(report.RunTime.ToString("yyyy-MM-dd HH:mm:ss"))
                    .Append(" | ").Append(report.VerdictText)
                    .Append(" | ").Append(report.ElapsedMs).Append(" ms | ").Append(report.SuccessCount)
                    .Append("/").Append(report.StepCount).Append(" 步");
                foreach (JobValue value in report.Values)
                {
                    builder.Append(" | ").Append(value.Label).Append("=").Append(value.ValueText).Append(value.Unit);
                }

                File.AppendAllText(path, builder.ToString() + Environment.NewLine, new UTF8Encoding(true));
            }
            catch (Exception ex)
            {
                _log.Error("追加 Job 运行日志失败", ex);
            }
        }
    }
}
