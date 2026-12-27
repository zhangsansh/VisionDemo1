using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace VisionDemo1.Models
{
    /// <summary>Job 运行模式（对照 VisionPro QuickBuild 的 Run 方式）。</summary>
    public enum JobRunMode
    {
        /// <summary>单次运行：点一次跑一次（调试 / 手动取像）。</summary>
        Single = 0,

        /// <summary>连续运行：按固定间隔反复执行，用于在线连续检测。</summary>
        Continuous = 1
    }

    /// <summary>Job 判定结果（Pass / Fail）。Unknown 表示还没跑过。</summary>
    public enum JobVerdict
    {
        Unknown = 0,
        Pass = 1,
        Fail = 2
    }

    /// <summary>端子方向：输入 / 输出。</summary>
    public enum TerminalDirection
    {
        Input = 0,
        Output = 1
    }

    /// <summary>端子数据类型：图像 / 数值 / 文本 / 判定结果。</summary>
    public enum TerminalDataType
    {
        Image = 0,
        Number = 1,
        Text = 2,
        Result = 3
    }

    /// <summary>
    /// 工具端子说明：对应 VisionPro 每个 Tool 的 Inputs / Outputs（Terminal）。
    /// 工具箱、属性面板与 Job 报告都用它描述“这个工具吃什么、吐出什么”。
    /// </summary>
    public sealed class FlowTerminalSpec
    {
        private FlowTerminalSpec(TerminalDirection direction, string key, string label, TerminalDataType dataType)
        {
            Direction = direction;
            Key = key;
            Label = label;
            DataType = dataType;
        }

        public TerminalDirection Direction { get; private set; }

        /// <summary>端子键（输出端子的键同时作为 Job 报告里的指标键，例如 count.total）。</summary>
        public string Key { get; private set; }

        public string Label { get; private set; }

        public TerminalDataType DataType { get; private set; }

        public static FlowTerminalSpec In(string key, string label, TerminalDataType dataType)
        {
            return new FlowTerminalSpec(TerminalDirection.Input, key, label, dataType);
        }

        public static FlowTerminalSpec Out(string key, string label, TerminalDataType dataType)
        {
            return new FlowTerminalSpec(TerminalDirection.Output, key, label, dataType);
        }

        /// <summary>形如“输出 Image（图像）”。</summary>
        public string Describe()
        {
            return string.Format("{0} {1}", Direction == TerminalDirection.Input ? "输入" : "输出",
                string.IsNullOrWhiteSpace(Label) ? Key : Label);
        }
    }

    /// <summary>工具组（工具树的分组节点，可折叠）。</summary>
    public sealed class ToolGroup
    {
        public ToolGroup()
        {
            Id = Guid.NewGuid().ToString("N");
            Collapsed = false;
        }

        public ToolGroup(string id, string name)
        {
            Id = id;
            Name = name;
            Collapsed = false;
        }

        public string Id { get; set; }

        public string Name { get; set; }

        /// <summary>工具树里是否折叠（只影响显示）。</summary>
        public bool Collapsed { get; set; }
    }

    /// <summary>内置工具组 Id（工具树按“输入 → 图像处理 → 检测 → 判定”四段组织）。</summary>
    public static class JobGroupKeys
    {
        public const string Input = "group.input";
        public const string ImageProc = "group.image";
        public const string Inspect = "group.inspect";
        public const string Result = "group.result";

        public static string GetName(string groupId)
        {
            switch (groupId)
            {
                case Input:
                    return "图像输入";
                case ImageProc:
                    return "图像处理";
                case Inspect:
                    return "检测工具";
                case Result:
                    return "结果判定";
                default:
                    return "其他工具";
            }
        }
    }

    /// <summary>判定比较运算符。</summary>
    public enum JobRuleOperator
    {
        GreaterOrEqual = 0,
        LessOrEqual = 1,
        Greater = 2,
        Less = 3,
        Equal = 4,
        NotEqual = 5
    }

    /// <summary>
    /// 判定规则：在 Job 汇总指标上做一次比较（例如“宽度 ≥ 1.00 mm”）。
    /// 存储在“结果判定”节点上，随工程保存。
    /// </summary>
    public sealed class JobRule
    {
        public JobRule()
        {
            MetricKey = JobMetricCatalog.DefaultKey;
            Operator = JobRuleOperator.GreaterOrEqual;
            Threshold = 1;
        }

        public JobRule(string metricKey, JobRuleOperator op, double threshold)
        {
            MetricKey = metricKey;
            Operator = op;
            Threshold = threshold;
        }

        public string MetricKey { get; set; }

        public JobRuleOperator Operator { get; set; }

        public double Threshold { get; set; }

        /// <summary>按规则判定一个指标值是否合格。</summary>
        public bool Evaluate(double value)
        {
            switch (Operator)
            {
                case JobRuleOperator.GreaterOrEqual:
                    return value >= Threshold;
                case JobRuleOperator.LessOrEqual:
                    return value <= Threshold;
                case JobRuleOperator.Greater:
                    return value > Threshold;
                case JobRuleOperator.Less:
                    return value < Threshold;
                case JobRuleOperator.Equal:
                    return Math.Abs(value - Threshold) < 1e-9;
                case JobRuleOperator.NotEqual:
                    return Math.Abs(value - Threshold) >= 1e-9;
                default:
                    return false;
            }
        }

        public string Describe()
        {
            JobMetricSpec metric = JobMetricCatalog.Get(MetricKey);
            return string.Format("{0} {1} {2:F3}{3}", metric.Label, JobRuleText.ToText(Operator), Threshold,
                string.IsNullOrWhiteSpace(metric.Unit) ? string.Empty : " " + metric.Unit);
        }

        public JobRule Clone()
        {
            return new JobRule(MetricKey, Operator, Threshold);
        }
    }

    /// <summary>判定运算符与界面文字的互转（ComboBox 显示 / 解析）。</summary>
    public static class JobRuleText
    {
        public static readonly string[] OperatorOptions = { "≥", "≤", ">", "<", "=", "≠" };

        public static string ToText(JobRuleOperator op)
        {
            switch (op)
            {
                case JobRuleOperator.GreaterOrEqual:
                    return "≥";
                case JobRuleOperator.LessOrEqual:
                    return "≤";
                case JobRuleOperator.Greater:
                    return ">";
                case JobRuleOperator.Less:
                    return "<";
                case JobRuleOperator.Equal:
                    return "=";
                default:
                    return "≠";
            }
        }

        public static JobRuleOperator Parse(string text)
        {
            switch ((text ?? string.Empty).Trim())
            {
                case "≥":
                case ">=":
                    return JobRuleOperator.GreaterOrEqual;
                case "≤":
                case "<=":
                    return JobRuleOperator.LessOrEqual;
                case ">":
                    return JobRuleOperator.Greater;
                case "<":
                    return JobRuleOperator.Less;
                case "=":
                case "==":
                    return JobRuleOperator.Equal;
                default:
                    return JobRuleOperator.NotEqual;
            }
        }

        /// <summary>把 ComboBox 里的运算符文字转成枚举（找不到时回落到第一个）。</summary>
        public static JobRuleOperator ParseOrFirst(string text)
        {
            foreach (string option in OperatorOptions)
            {
                if (option == (text ?? string.Empty).Trim())
                {
                    return Parse(option);
                }
            }

            return JobRuleOperator.GreaterOrEqual;
        }
    }

    /// <summary>Job 可判定指标（各工具输出端子的汇总视图）。</summary>
    public sealed class JobMetricSpec
    {
        public JobMetricSpec(string key, string label, string unit)
        {
            Key = key;
            Label = label;
            Unit = unit;
        }

        public string Key { get; private set; }

        public string Label { get; private set; }

        public string Unit { get; private set; }
    }

    /// <summary>指标目录：结果判定节点可选哪些指标、Job 报告怎么显示。</summary>
    public static class JobMetricCatalog
    {
        public const string DefaultKey = "dimension.width";

        public static readonly JobMetricSpec[] All =
        {
            new JobMetricSpec("count.total", "目标数量", "个"),
            new JobMetricSpec("blob.count", "斑点数量", "个"),
            new JobMetricSpec("blob.areaMax", "最大斑点面积", "px²"),
            new JobMetricSpec("blob.areaMean", "平均斑点面积", "px²"),
            new JobMetricSpec("defect.count", "缺陷数量", "处"),
            new JobMetricSpec("caliper.width", "卡尺测量宽度", "mm"),
            new JobMetricSpec("caliper.count", "卡尺边缘数", "个"),
            new JobMetricSpec("dimension.width", "宽度", "mm"),
            new JobMetricSpec("dimension.height", "高度", "mm"),
            new JobMetricSpec("circle.count", "圆数量", "个"),
            new JobMetricSpec("circle.radius", "圆半径", "px"),
            new JobMetricSpec("locate.x", "定位中心 X", "px"),
            new JobMetricSpec("locate.y", "定位中心 Y", "px"),
            new JobMetricSpec("locate.angle", "定位角度", "°"),
            new JobMetricSpec("recognize.total", "识别目标数", "个"),
            new JobMetricSpec("recognize.circle", "圆数量（识别）", "个"),
            new JobMetricSpec("match.score", "模板匹配得分", string.Empty),
            new JobMetricSpec("match.angle", "匹配角度", "°"),
            new JobMetricSpec("convert.mean", "输出平均灰度", string.Empty),
            new JobMetricSpec("hist.mean", "灰度均值", string.Empty),
            new JobMetricSpec("hist.std", "灰度标准差", string.Empty),
            new JobMetricSpec("hist.max", "灰度最大", string.Empty)
        };

        public static JobMetricSpec Get(string key)
        {
            foreach (JobMetricSpec spec in All)
            {
                if (string.Equals(spec.Key, key, StringComparison.OrdinalIgnoreCase))
                {
                    return spec;
                }
            }

            return new JobMetricSpec(string.IsNullOrWhiteSpace(key) ? DefaultKey : key, key, string.Empty);
        }

        /// <summary>ComboBox 选项（“宽度（mm）”形式），与 Keys 顺序一一对应。</summary>
        public static string[] Labels
        {
            get
            {
                string[] labels = new string[All.Length];
                for (int i = 0; i < All.Length; i++)
                {
                    labels[i] = string.IsNullOrWhiteSpace(All[i].Unit)
                        ? All[i].Label
                        : string.Format("{0}（{1}）", All[i].Label, All[i].Unit);
                }

                return labels;
            }
        }

        /// <summary>取指标标签对应的键，解析失败时返回默认键。</summary>
        public static string KeyFromLabel(string label)
        {
            string[] labels = Labels;
            for (int i = 0; i < labels.Length; i++)
            {
                if (labels[i] == label)
                {
                    return All[i].Key;
                }
            }

            return DefaultKey;
        }

        /// <summary>取指标键对应的界面标签。</summary>
        public static string LabelFromKey(string key)
        {
            JobMetricSpec spec = Get(key);
            return string.IsNullOrWhiteSpace(spec.Unit) ? spec.Label : string.Format("{0}（{1}）", spec.Label, spec.Unit);
        }
    }

    /// <summary>
    /// Job 汇总出来的一个输出值（对应 VisionPro 结果面板里的一行 Result）。
    /// </summary>
    public sealed class JobValue
    {
        public string Key { get; set; }

        public string Label { get; set; }

        public double Value { get; set; }

        public string Unit { get; set; }

        /// <summary>产生该值的工具名称。</summary>
        public string Source { get; set; }

        public string ValueText
        {
            get { return Value.ToString("F3", CultureInfo.InvariantCulture); }
        }

        public JobValue Clone()
        {
            return new JobValue { Key = Key, Label = Label, Value = Value, Unit = Unit, Source = Source };
        }
    }

    /// <summary>Job 累计统计（Pass / Fail / 合格率），一个会话内按工程累计。</summary>
    public sealed class JobStatistics
    {
        public int PassCount { get; set; }

        public int FailCount { get; set; }

        public JobVerdict LastVerdict { get; set; }

        public DateTime LastRunTime { get; set; }

        public int TotalCount
        {
            get { return PassCount + FailCount; }
        }

        public double PassRate
        {
            get { return TotalCount == 0 ? 0 : (double)PassCount / TotalCount * 100.0; }
        }

        public string LastVerdictText
        {
            get
            {
                switch (LastVerdict)
                {
                    case JobVerdict.Pass:
                        return "PASS";
                    case JobVerdict.Fail:
                        return "FAIL";
                    default:
                        return "未运行";
                }
            }
        }

        public string Summary
        {
            get
            {
                return string.Format("运行 {0} 次：PASS {1} / FAIL {2}，合格率 {3:F1}%（最近 {4}）",
                    TotalCount, PassCount, FailCount, PassRate, LastVerdictText);
            }
        }

        public void Add(JobVerdict verdict)
        {
            if (verdict == JobVerdict.Pass)
            {
                PassCount++;
            }
            else if (verdict == JobVerdict.Fail)
            {
                FailCount++;
            }
            else
            {
                return;
            }

            LastVerdict = verdict;
            LastRunTime = DateTime.Now;
        }

        public void Reset()
        {
            PassCount = 0;
            FailCount = 0;
            LastVerdict = JobVerdict.Unknown;
            LastRunTime = DateTime.MinValue;
        }
    }

    /// <summary>
    /// Job 级配置（随工程保存）：名称、运行模式、是否自动写入检测记录。
    /// 对应 QuickBuild 里 Job 的属性，而不是某个 Tool 的属性。
    /// </summary>
    public class JobSetting
    {
        public JobSetting()
        {
            Name = "Job1";
            RunMode = JobRunMode.Single;
            AutoAppendRecord = false;
        }

        public string Name { get; set; }

        public JobRunMode RunMode { get; set; }

        /// <summary>每次判定后是否自动写一条检测记录（CSV/记录仓储）。</summary>
        public bool AutoAppendRecord { get; set; }

        public JobSetting Clone()
        {
            return new JobSetting { Name = Name, RunMode = RunMode, AutoAppendRecord = AutoAppendRecord };
        }
    }

    /// <summary>
    /// 一次 Job 运行的完整报告：判定、耗时、全部输出值、失败步骤。
    /// 用于 Job 状态栏、检测记录与“导出报告”。
    /// </summary>
    public class JobReport
    {
        public JobReport()
        {
            Values = new List<JobValue>();
            FailedSteps = new List<string>();
        }

        public string JobName { get; set; }

        public JobVerdict Verdict { get; set; }

        public DateTime RunTime { get; set; }

        public long ElapsedMs { get; set; }

        public int StepCount { get; set; }

        public int SuccessCount { get; set; }

        public List<JobValue> Values { get; private set; }

        public List<string> FailedSteps { get; private set; }

        public string VerdictText
        {
            get { return Verdict == JobVerdict.Pass ? "PASS" : (Verdict == JobVerdict.Fail ? "FAIL" : "未判定"); }
        }

        public string Summary
        {
            get
            {
                return string.Format("{0}：{1}（{2}/{3} 步成功，{4} ms）", JobName, VerdictText,
                    SuccessCount, StepCount, ElapsedMs);
            }
        }

        public JobValue FindValue(string key)
        {
            foreach (JobValue value in Values)
            {
                if (string.Equals(value.Key, key, StringComparison.OrdinalIgnoreCase))
                {
                    return value;
                }
            }

            return null;
        }

        /// <summary>导出为可读文本（贴到 MES / 邮件 / 报表里）。</summary>
        public string ToText()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("==== 视觉 Job 运行报告 ====");
            builder.AppendLine("Job 名称：" + JobName);
            builder.AppendLine("运行时间：" + RunTime.ToString("yyyy-MM-dd HH:mm:ss"));
            builder.AppendLine("判定结果：" + VerdictText);
            builder.AppendLine(string.Format("步骤：{0}/{1} 成功，耗时 {2} ms", SuccessCount, StepCount, ElapsedMs));
            if (FailedSteps.Count > 0)
            {
                builder.AppendLine("失败步骤：");
                foreach (string step in FailedSteps)
                {
                    builder.AppendLine("  - " + step);
                }
            }

            builder.AppendLine("输出值：");
            foreach (JobValue value in Values)
            {
                builder.AppendLine(string.Format("  {0} = {1} {2}（{3}）", value.Label, value.ValueText, value.Unit, value.Source));
            }

            return builder.ToString();
        }

        public string ToCsv()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("Key,Label,Value,Unit,Source");
            foreach (JobValue value in Values)
            {
                builder.AppendLine(string.Join(",", new[]
                {
                    Csv(value.Key), Csv(value.Label), value.ValueText, Csv(value.Unit), Csv(value.Source)
                }));
            }

            return builder.ToString();
        }

        private static string Csv(string text)
        {
            string value = text ?? string.Empty;
            if (value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0)
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            return value;
        }
    }
}
