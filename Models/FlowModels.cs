using System;
using System.Collections.Generic;
using System.Drawing;

namespace VisionDemo1.Models
{
    /// <summary>流程节点类型：对应工业视觉的五类功能 + 图像输入源。</summary>
    public enum FlowNodeType
    {
        /// <summary>图像源（流程起点）。</summary>
        ImageSource = 0,

        /// <summary>计数：统计目标个数。</summary>
        Count = 1,

        /// <summary>缺陷：检测异常区域。</summary>
        Defect = 2,

        /// <summary>尺寸：测量外接矩形宽高。</summary>
        Dimension = 3,

        /// <summary>定位：输出中心坐标与角度。</summary>
        Locate = 4,

        /// <summary>识别：形状/类别判别。</summary>
        Recognize = 5,

        /// <summary>结果判定：汇总上游输出端子，按判定规则给出 PASS / FAIL（对应 VisionPro 的 Result 工具）。</summary>
        Result = 6,

        /// <summary>图像转换：灰度 / 反相 / 缩放（对应 CogImageConvertTool），只改图像不改显式结果。</summary>
        Convert = 7,

        /// <summary>直方图统计：灰度均值 / 标准差 / 极值（对应 CogHistogramTool）。</summary>
        Histogram = 8,

        /// <summary>斑点分析：阈值分割后的连通斑点数与面积分布（对应 CogBlobTool）。</summary>
        Blob = 9,

        /// <summary>卡尺测距：单条扫描线上找边缘并测距（对应 CogCaliperTool）。</summary>
        Caliper = 10,

        /// <summary>圆查找：霍夫圆检测，输出圆心与半径（对应 CogFindCircleTool）。</summary>
        Circle = 11,

        /// <summary>模板匹配：模板图像相关匹配（对应 CogPMAlignTool，简化版不走旋转不变特征）。</summary>
        Pattern = 12
    }

    /// <summary>节点运行状态：用于画布把成功节点显示为绿色背景、失败节点显示为红色背景。</summary>
    public enum NodeRunState
    {
        /// <summary>尚未运行 / 参数已改动。</summary>
        None = 0,

        /// <summary>本次运行成功。</summary>
        Success = 1,

        /// <summary>本次运行失败。</summary>
        Failed = 2
    }

    /// <summary>节点参数类型。</summary>
    public enum NodeParameterKind
    {
        Number,
        Bool,

        /// <summary>枚举型参数（属性面板渲染为下拉框，例如结果判定节点选择指标 / 运算符）。</summary>
        Choice
    }

    /// <summary>节点参数描述：工具箱下方“工具属性”面板据此自动生成编辑控件。</summary>
    public sealed class NodeParameterSpec
    {
        public NodeParameterSpec(string key, string label, double min, double max, double defaultValue,
            int decimals, double increment, string unit)
        {
            Key = key;
            Label = label;
            Kind = NodeParameterKind.Number;
            Min = min;
            Max = max;
            DefaultNumber = defaultValue;
            Decimals = decimals;
            Increment = increment;
            Unit = unit;
        }

        private NodeParameterSpec(string key, string label, bool defaultValue)
        {
            Key = key;
            Label = label;
            Kind = NodeParameterKind.Bool;
            DefaultBool = defaultValue;
            Increment = 1;
        }

        private NodeParameterSpec(string key, string label, string[] options, string defaultOption)
        {
            Key = key;
            Label = label;
            Kind = NodeParameterKind.Choice;
            Options = options ?? new string[0];
            DefaultText = defaultOption;
            Increment = 1;
        }

        public string Key { get; private set; }

        public string Label { get; private set; }

        public NodeParameterKind Kind { get; private set; }

        public double Min { get; private set; }

        public double Max { get; private set; }

        public int Decimals { get; private set; }

        public double Increment { get; private set; }

        public string Unit { get; private set; }

        public double DefaultNumber { get; private set; }

        public bool DefaultBool { get; private set; }

        /// <summary>枚举型参数的候选项（Choice 专用）。</summary>
        public string[] Options { get; private set; }

        /// <summary>枚举型参数的默认文本（Choice 专用）。</summary>
        public string DefaultText { get; private set; }

        public static NodeParameterSpec Bool(string key, string label, bool defaultValue)
        {
            return new NodeParameterSpec(key, label, defaultValue);
        }

        /// <summary>枚举型参数：属性面板用 ComboBox 渲染，值存放在 FlowNode.Texts 中。</summary>
        public static NodeParameterSpec Choice(string key, string label, string[] options, string defaultOption)
        {
            return new NodeParameterSpec(key, label, options, defaultOption);
        }
    }

    /// <summary>节点参数键（模型 / BLL / 视图共用，避免字符串散落）。</summary>
    public static class FlowParamKeys
    {
        public const string UseRoi = "UseRoi";
        public const string Threshold = "Threshold";
        public const string Invert = "Invert";
        public const string OpenKernel = "OpenKernel";
        public const string MinArea = "MinArea";
        public const string MaxArea = "MaxArea";
        public const string EdgeLow = "EdgeLow";
        public const string EdgeHigh = "EdgeHigh";
        public const string PixelSize = "PixelSize";
        public const string ShowAxis = "ShowAxis";
        public const string EpsilonPercent = "EpsilonPercent";
        public const string Circularity = "Circularity";

        /// <summary>结果判定节点：判定指标（存 Texts，取值见 JobMetricCatalog）。</summary>
        public const string RuleMetric = "RuleMetric";

        /// <summary>结果判定节点：比较运算符（存 Texts，取值为 ≥ ≤ &gt; &lt; = ≠）。</summary>
        public const string RuleOperator = "RuleOperator";

        /// <summary>结果判定节点：判定阈值（存 Numbers）。</summary>
        public const string RuleThreshold = "RuleThreshold";

        // —— 图像转换（CogImageConvertTool）——
        /// <summary>图像转换模式（存 Texts，取值为 保持原图 / 转灰度 / 反相 / 缩放 50% / 缩放 200%）。</summary>
        public const string ConvertMode = "ConvertMode";

        // —— 直方图（CogHistogramTool）——
        /// <summary>直方图分箱数量（存 Numbers）。</summary>
        public const string Bins = "Bins";

        // —— 卡尺（CogCaliperTool）——
        /// <summary>扫描方向（存 Texts，取值 水平 / 垂直）。</summary>
        public const string ScanDirection = "ScanDirection";

        /// <summary>边缘梯度阈值（相邻像素灰度差，存 Numbers）。</summary>
        public const string EdgeThreshold = "EdgeThreshold";

        // —— 圆查找（CogFindCircleTool）——
        public const string MinRadius = "MinRadius";
        public const string MaxRadius = "MaxRadius";

        /// <summary>霍夫圆累加器阈值（越小越敏感）。</summary>
        public const string AccumulatorThreshold = "AccumulatorThreshold";

        // —— 模板匹配（CogPMAlignTool）——
        /// <summary>模板匹配得分下限（0.3–0.999）。</summary>
        public const string MatchThreshold = "MatchThreshold";

        /// <summary>模板搜索的角度范围（±度，0 = 只做 0° 匹配）。</summary>
        public const string AngleRange = "AngleRange";

        /// <summary>角度搜索步长（度）。</summary>
        public const string AngleStep = "AngleStep";

        /// <summary>模板图像路径（存 Texts；为空时使用输入图像中央区域自动取模板）。</summary>
        public const string TemplatePath = "TemplatePath";
    }

    /// <summary>节点目录：名称、说明、配色，供工具箱与画布共用（避免视图层硬编码）。</summary>
    public static class FlowCatalog
    {
        public static readonly FlowNodeType[] AllTypes =
        {
            FlowNodeType.ImageSource,
            FlowNodeType.Convert,
            FlowNodeType.Histogram,
            FlowNodeType.Count,
            FlowNodeType.Blob,
            FlowNodeType.Defect,
            FlowNodeType.Caliper,
            FlowNodeType.Dimension,
            FlowNodeType.Circle,
            FlowNodeType.Locate,
            FlowNodeType.Recognize,
            FlowNodeType.Pattern,
            FlowNodeType.Result
        };

        /// <summary>工具树分组顺序（对应 QuickBuild 工具树的“输入 → 图像处理 → 检测 → 判定”）。</summary>
        public static readonly string[] GroupOrder =
        {
            JobGroupKeys.Input,
            JobGroupKeys.ImageProc,
            JobGroupKeys.Inspect,
            JobGroupKeys.Result
        };

        /// <summary>工具所属默认工具组。</summary>
        public static string GetDefaultGroupId(FlowNodeType type)
        {
            switch (type)
            {
                case FlowNodeType.ImageSource:
                    return JobGroupKeys.Input;
                case FlowNodeType.Convert:
                case FlowNodeType.Histogram:
                    return JobGroupKeys.ImageProc;
                case FlowNodeType.Result:
                    return JobGroupKeys.Result;
                default:
                    return JobGroupKeys.Inspect;
            }
        }

        /// <summary>
        /// 变换类工具：执行后像素/尺寸会真正改变（图像源裁 ROI、图像转换），其输出直接接续下游。
        /// 其余检测类工具不改变像素，只在无标注底图上画自己的标注，因此每个工具的分析图只含本工具数据。
        /// </summary>
        public static bool IsImageTransform(FlowNodeType type)
        {
            return type == FlowNodeType.ImageSource || type == FlowNodeType.Convert;
        }

        public static string GetTitle(FlowNodeType type)
        {
            switch (type)
            {
                case FlowNodeType.ImageSource:
                    return "图像源";
                case FlowNodeType.Convert:
                    return "图像转换";
                case FlowNodeType.Histogram:
                    return "直方图";
                case FlowNodeType.Count:
                    return "计数";
                case FlowNodeType.Blob:
                    return "斑点分析";
                case FlowNodeType.Defect:
                    return "缺陷检测";
                case FlowNodeType.Caliper:
                    return "卡尺测距";
                case FlowNodeType.Dimension:
                    return "尺寸测量";
                case FlowNodeType.Circle:
                    return "圆查找";
                case FlowNodeType.Locate:
                    return "定位";
                case FlowNodeType.Recognize:
                    return "识别";
                case FlowNodeType.Pattern:
                    return "模板匹配";
                case FlowNodeType.Result:
                    return "结果判定";
                default:
                    return "节点";
            }
        }

        public static string GetDescription(FlowNodeType type)
        {
            switch (type)
            {
                case FlowNodeType.ImageSource:
                    return "读取工程图像 / ROI，作为流程起点";
                case FlowNodeType.Convert:
                    return "灰度 / 反相 / 缩放，为下游工具准备图像";
                case FlowNodeType.Histogram:
                    return "灰度统计：均值、标准差、极值与峰值";
                case FlowNodeType.Count:
                    return "阈值分割 + 轮廓过滤，统计目标数量";
                case FlowNodeType.Blob:
                    return "斑点分析：数量与面积分布";
                case FlowNodeType.Defect:
                    return "边缘异常 + 面积区间，标记缺陷位置";
                case FlowNodeType.Caliper:
                    return "沿扫描线找边缘，输出宽度（mm）";
                case FlowNodeType.Dimension:
                    return "最小外接矩形，输出宽高（mm）";
                case FlowNodeType.Circle:
                    return "霍夫圆检测，输出圆心与半径";
                case FlowNodeType.Locate:
                    return "质心与旋转角，输出定位坐标";
                case FlowNodeType.Recognize:
                    return "多边形逼近 + 圆度，判别形状类别";
                case FlowNodeType.Pattern:
                    return "模板相关匹配，输出得分与位置";
                case FlowNodeType.Result:
                    return "汇总上游输出指标，按规则判 PASS / FAIL";
                default:
                    return string.Empty;
            }
        }

        /// <summary>画布上节点头部的短标签。</summary>
        public static string GetShortCode(FlowNodeType type)
        {
            switch (type)
            {
                case FlowNodeType.ImageSource:
                    return "SRC";
                case FlowNodeType.Convert:
                    return "CVT";
                case FlowNodeType.Histogram:
                    return "HIST";
                case FlowNodeType.Count:
                    return "CNT";
                case FlowNodeType.Blob:
                    return "BLOB";
                case FlowNodeType.Defect:
                    return "DEF";
                case FlowNodeType.Caliper:
                    return "CAL";
                case FlowNodeType.Dimension:
                    return "DIM";
                case FlowNodeType.Circle:
                    return "CIR";
                case FlowNodeType.Locate:
                    return "LOC";
                case FlowNodeType.Recognize:
                    return "REC";
                case FlowNodeType.Pattern:
                    return "PAT";
                case FlowNodeType.Result:
                    return "RSLT";
                default:
                    return "NODE";
            }
        }

        /// <summary>节点主题色（表头/边框）。</summary>
        public static Color GetColor(FlowNodeType type)
        {
            switch (type)
            {
                case FlowNodeType.ImageSource:
                    return Color.FromArgb(47, 110, 168);
                case FlowNodeType.Convert:
                    return Color.FromArgb(62, 119, 148);
                case FlowNodeType.Histogram:
                    return Color.FromArgb(105, 108, 62);
                case FlowNodeType.Count:
                    return Color.FromArgb(22, 138, 104);
                case FlowNodeType.Blob:
                    return Color.FromArgb(24, 126, 122);
                case FlowNodeType.Defect:
                    return Color.FromArgb(191, 74, 62);
                case FlowNodeType.Caliper:
                    return Color.FromArgb(156, 92, 46);
                case FlowNodeType.Dimension:
                    return Color.FromArgb(163, 116, 32);
                case FlowNodeType.Circle:
                    return Color.FromArgb(52, 100, 176);
                case FlowNodeType.Locate:
                    return Color.FromArgb(94, 86, 168);
                case FlowNodeType.Recognize:
                    return Color.FromArgb(126, 79, 145);
                case FlowNodeType.Pattern:
                    return Color.FromArgb(140, 62, 116);
                case FlowNodeType.Result:
                    return Color.FromArgb(58, 62, 72);
                default:
                    return Color.Gray;
            }
        }

        #region 端子（Inputs / Outputs）

        private static readonly Dictionary<FlowNodeType, FlowTerminalSpec[]> Terminals =
            new Dictionary<FlowNodeType, FlowTerminalSpec[]>
            {
                {
                    FlowNodeType.ImageSource, new[]
                    {
                        FlowTerminalSpec.Out("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("image.width", "图像宽度", TerminalDataType.Number),
                        FlowTerminalSpec.Out("image.height", "图像高度", TerminalDataType.Number)
                    }
                },
                {
                    FlowNodeType.Convert, new[]
                    {
                        FlowTerminalSpec.In("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("convert.mean", "输出平均灰度", TerminalDataType.Number)
                    }
                },
                {
                    FlowNodeType.Histogram, new[]
                    {
                        FlowTerminalSpec.In("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("hist.mean", "灰度均值", TerminalDataType.Number),
                        FlowTerminalSpec.Out("hist.std", "灰度标准差", TerminalDataType.Number),
                        FlowTerminalSpec.Out("hist.min", "灰度最小", TerminalDataType.Number),
                        FlowTerminalSpec.Out("hist.max", "灰度最大", TerminalDataType.Number)
                    }
                },
                {
                    FlowNodeType.Blob, new[]
                    {
                        FlowTerminalSpec.In("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("blob.count", "斑点数量", TerminalDataType.Number),
                        FlowTerminalSpec.Out("blob.areaMax", "最大斑点面积", TerminalDataType.Number),
                        FlowTerminalSpec.Out("blob.areaMean", "平均斑点面积", TerminalDataType.Number)
                    }
                },
                {
                    FlowNodeType.Caliper, new[]
                    {
                        FlowTerminalSpec.In("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("caliper.width", "测量宽度", TerminalDataType.Number),
                        FlowTerminalSpec.Out("caliper.count", "边缘数量", TerminalDataType.Number),
                        FlowTerminalSpec.Out("caliper.centerX", "中心 X", TerminalDataType.Number),
                        FlowTerminalSpec.Out("caliper.centerY", "中心 Y", TerminalDataType.Number)
                    }
                },
                {
                    FlowNodeType.Circle, new[]
                    {
                        FlowTerminalSpec.In("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("circle.count", "圆数量", TerminalDataType.Number),
                        FlowTerminalSpec.Out("circle.radius", "圆半径", TerminalDataType.Number),
                        FlowTerminalSpec.Out("circle.centerX", "圆心 X", TerminalDataType.Number),
                        FlowTerminalSpec.Out("circle.centerY", "圆心 Y", TerminalDataType.Number)
                    }
                },
                {
                    FlowNodeType.Pattern, new[]
                    {
                        FlowTerminalSpec.In("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("match.score", "匹配得分", TerminalDataType.Number),
                        FlowTerminalSpec.Out("match.count", "匹配数量", TerminalDataType.Number),
                        FlowTerminalSpec.Out("match.x", "匹配 X", TerminalDataType.Number),
                        FlowTerminalSpec.Out("match.y", "匹配 Y", TerminalDataType.Number),
                        FlowTerminalSpec.Out("match.angle", "匹配角度", TerminalDataType.Number)
                    }
                },
                {
                    FlowNodeType.Count, new[]
                    {
                        FlowTerminalSpec.In("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("count.total", "目标数量", TerminalDataType.Number)
                    }
                },
                {
                    FlowNodeType.Defect, new[]
                    {
                        FlowTerminalSpec.In("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("defect.count", "缺陷数量", TerminalDataType.Number)
                    }
                },
                {
                    FlowNodeType.Dimension, new[]
                    {
                        FlowTerminalSpec.In("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("dimension.width", "宽度", TerminalDataType.Number),
                        FlowTerminalSpec.Out("dimension.height", "高度", TerminalDataType.Number)
                    }
                },
                {
                    FlowNodeType.Locate, new[]
                    {
                        FlowTerminalSpec.In("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("locate.x", "中心 X", TerminalDataType.Number),
                        FlowTerminalSpec.Out("locate.y", "中心 Y", TerminalDataType.Number),
                        FlowTerminalSpec.Out("locate.angle", "角度", TerminalDataType.Number)
                    }
                },
                {
                    FlowNodeType.Recognize, new[]
                    {
                        FlowTerminalSpec.In("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.Out("recognize.total", "识别目标数", TerminalDataType.Number),
                        FlowTerminalSpec.Out("recognize.circle", "圆数量", TerminalDataType.Number)
                    }
                },
                {
                    FlowNodeType.Result, new[]
                    {
                        FlowTerminalSpec.In("image", "Image", TerminalDataType.Image),
                        FlowTerminalSpec.In("values", "上游输出值", TerminalDataType.Number),
                        FlowTerminalSpec.Out("result.verdict", "PASS / FAIL", TerminalDataType.Result)
                    }
                }
            };

        /// <summary>取节点的端子说明（输入在前、输出在后）。</summary>
        public static FlowTerminalSpec[] GetTerminals(FlowNodeType type)
        {
            FlowTerminalSpec[] terminals;
            return Terminals.TryGetValue(type, out terminals) ? terminals : new FlowTerminalSpec[0];
        }

        public static FlowTerminalSpec[] GetTerminals(FlowNodeType type, TerminalDirection direction)
        {
            List<FlowTerminalSpec> list = new List<FlowTerminalSpec>();
            foreach (FlowTerminalSpec spec in GetTerminals(type))
            {
                if (spec.Direction == direction)
                {
                    list.Add(spec);
                }
            }

            return list.ToArray();
        }

        /// <summary>属性面板里显示的端子摘要：输入 Image → 输出 Image / 目标数量。</summary>
        public static string DescribeTerminals(FlowNodeType type)
        {
            FlowTerminalSpec[] inputs = GetTerminals(type, TerminalDirection.Input);
            FlowTerminalSpec[] outputs = GetTerminals(type, TerminalDirection.Output);

            string inText = inputs.Length == 0 ? "（无）" : string.Join(" / ", ToLabels(inputs));
            string outText = outputs.Length == 0 ? "（无）" : string.Join(" / ", ToLabels(outputs));
            return string.Format("输入端子：{0}\r\n输出端子：{1}", inText, outText);
        }

        private static string[] ToLabels(FlowTerminalSpec[] specs)
        {
            string[] labels = new string[specs.Length];
            for (int i = 0; i < specs.Length; i++)
            {
                labels[i] = specs[i].Label;
            }

            return labels;
        }

        #endregion


        #region 节点参数目录

        private static readonly Dictionary<FlowNodeType, NodeParameterSpec[]> Specs =
            new Dictionary<FlowNodeType, NodeParameterSpec[]>
            {
                {
                    FlowNodeType.ImageSource, new[]
                    {
                        NodeParameterSpec.Bool(FlowParamKeys.UseRoi, "按工程 ROI 裁剪", true)
                    }
                },
                {
                    FlowNodeType.Convert, new[]
                    {
                        NodeParameterSpec.Choice(FlowParamKeys.ConvertMode, "转换方式",
                            new[] { "保持原图", "转灰度", "反相", "缩放 50%", "缩放 200%" }, "转灰度")
                    }
                },
                {
                    FlowNodeType.Histogram, new[]
                    {
                        new NodeParameterSpec(FlowParamKeys.Bins, "直方图分箱数", 8, 256, 64, 0, 8, string.Empty)
                    }
                },
                {
                    FlowNodeType.Blob, new[]
                    {
                        new NodeParameterSpec(FlowParamKeys.Threshold, "二值化阈值", 0, 255, 128, 0, 1, string.Empty),
                        new NodeParameterSpec(FlowParamKeys.MinArea, "最小斑点面积", 1, 200000, 120, 0, 10, "px²"),
                        new NodeParameterSpec(FlowParamKeys.MaxArea, "最大斑点面积", 0, 1000000, 0, 0, 100, "px²（0=自动）"),
                        NodeParameterSpec.Bool(FlowParamKeys.Invert, "反相二值化", false)
                    }
                },
                {
                    FlowNodeType.Caliper, new[]
                    {
                        NodeParameterSpec.Choice(FlowParamKeys.ScanDirection, "扫描方向", new[] { "水平", "垂直" }, "水平"),
                        new NodeParameterSpec(FlowParamKeys.EdgeThreshold, "边缘梯度阈值", 2, 255, 40, 0, 2, "灰度差"),
                        new NodeParameterSpec(FlowParamKeys.PixelSize, "像素当量", 0.0001, 10, 0.05, 4, 0.005, "mm/px")
                    }
                },
                {
                    FlowNodeType.Circle, new[]
                    {
                        new NodeParameterSpec(FlowParamKeys.MinRadius, "最小半径", 1, 2000, 10, 0, 2, "px"),
                        new NodeParameterSpec(FlowParamKeys.MaxRadius, "最大半径", 0, 2000, 0, 0, 5, "px（0=自动）"),
                        new NodeParameterSpec(FlowParamKeys.AccumulatorThreshold, "累加器阈值", 5, 200, 30, 0, 2, string.Empty)
                    }
                },
                {
                    FlowNodeType.Pattern, new[]
                    {
                        new NodeParameterSpec(FlowParamKeys.MatchThreshold, "匹配得分下限", 0.3, 0.999, 0.75, 3, 0.01, string.Empty),
                        new NodeParameterSpec(FlowParamKeys.AngleRange, "角度搜索范围", 0, 30, 0, 0, 5, "±°"),
                        new NodeParameterSpec(FlowParamKeys.AngleStep, "角度步长", 1, 15, 5, 0, 1, "°")
                    }
                },
                {
                    FlowNodeType.Count, new[]
                    {
                        new NodeParameterSpec(FlowParamKeys.Threshold, "二值化阈值", 0, 255, 128, 0, 1, string.Empty),
                        new NodeParameterSpec(FlowParamKeys.MinArea, "最小目标面积", 1, 200000, 120, 0, 10, "px²"),
                        new NodeParameterSpec(FlowParamKeys.OpenKernel, "开运算核大小", 1, 15, 3, 0, 2, string.Empty),
                        NodeParameterSpec.Bool(FlowParamKeys.Invert, "反相二值化", false)
                    }
                },
                {
                    FlowNodeType.Defect, new[]
                    {
                        new NodeParameterSpec(FlowParamKeys.EdgeLow, "Canny 低阈值", 1, 255, 50, 0, 5, string.Empty),
                        new NodeParameterSpec(FlowParamKeys.EdgeHigh, "Canny 高阈值", 2, 255, 150, 0, 5, string.Empty),
                        new NodeParameterSpec(FlowParamKeys.MinArea, "缺陷最小面积", 1, 200000, 120, 0, 10, "px²"),
                        new NodeParameterSpec(FlowParamKeys.MaxArea, "缺陷最大面积", 0, 1000000, 0, 0, 100, "px²（0=自动）")
                    }
                },
                {
                    FlowNodeType.Dimension, new[]
                    {
                        new NodeParameterSpec(FlowParamKeys.PixelSize, "像素当量", 0.0001, 10, 0.05, 4, 0.005, "mm/px"),
                        new NodeParameterSpec(FlowParamKeys.MinArea, "最小轮廓面积", 1, 200000, 120, 0, 10, "px²")
                    }
                },
                {
                    FlowNodeType.Locate, new[]
                    {
                        new NodeParameterSpec(FlowParamKeys.MinArea, "最小目标面积", 1, 200000, 120, 0, 10, "px²"),
                        NodeParameterSpec.Bool(FlowParamKeys.ShowAxis, "显示十字轴线", true)
                    }
                },
                {
                    FlowNodeType.Recognize, new[]
                    {
                        new NodeParameterSpec(FlowParamKeys.EpsilonPercent, "多边形逼近精度", 0.1, 10, 2, 1, 0.5, "%"),
                        new NodeParameterSpec(FlowParamKeys.Circularity, "圆度判定阈值", 0.5, 1, 0.82, 2, 0.02, string.Empty),
                        new NodeParameterSpec(FlowParamKeys.MinArea, "最小目标面积", 1, 200000, 120, 0, 10, "px²")
                    }
                },
                {
                    FlowNodeType.Result, new[]
                    {
                        NodeParameterSpec.Choice(FlowParamKeys.RuleMetric, "判定指标",
                            JobMetricCatalog.Labels, JobMetricCatalog.LabelFromKey(JobMetricCatalog.DefaultKey)),
                        NodeParameterSpec.Choice(FlowParamKeys.RuleOperator, "比较运算符",
                            JobRuleText.OperatorOptions, JobRuleText.ToText(JobRuleOperator.GreaterOrEqual)),
                        new NodeParameterSpec(FlowParamKeys.RuleThreshold, "判定阈值", 0, 1000000, 1, 3, 0.1, string.Empty)
                    }
                }
            };

        /// <summary>取节点类型的参数描述（数量固定，可安全返回内部数组）。</summary>
        public static NodeParameterSpec[] GetParameterSpecs(FlowNodeType type)
        {
            NodeParameterSpec[] specs;
            return Specs.TryGetValue(type, out specs) ? specs : new NodeParameterSpec[0];
        }

        public static NodeParameterSpec GetSpec(FlowNodeType type, string key)
        {
            foreach (NodeParameterSpec spec in GetParameterSpecs(type))
            {
                if (spec.Key == key)
                {
                    return spec;
                }
            }

            return null;
        }

        public static double GetDefaultNumber(FlowNodeType type, string key)
        {
            NodeParameterSpec spec = GetSpec(type, key);
            return spec == null ? 0 : spec.DefaultNumber;
        }

        public static bool GetDefaultBool(FlowNodeType type, string key)
        {
            NodeParameterSpec spec = GetSpec(type, key);
            return spec != null && spec.DefaultBool;
        }

        public static string GetDefaultText(FlowNodeType type, string key)
        {
            NodeParameterSpec spec = GetSpec(type, key);
            return spec == null ? string.Empty : (spec.DefaultText ?? string.Empty);
        }

        #endregion
    }

    /// <summary>流程节点（画布上的一个功能块，坐标以画布逻辑像素计）。</summary>
    public class FlowNode
    {
        public FlowNode()
        {
            Id = Guid.NewGuid().ToString("N");
            Enabled = true;
            Numbers = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            Flags = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            Texts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }

        public string Id { get; set; }

        public FlowNodeType Type { get; set; }

        /// <summary>显示名称，默认取类型名称，可自行改名。</summary>
        public string Title { get; set; }

        public int X { get; set; }

        public int Y { get; set; }

        public bool Enabled { get; set; }

        /// <summary>所属工具组 Id（工具树分组，见 JobGroupKeys）。</summary>
        public string GroupId { get; set; }

        /// <summary>数值参数（随工程保存，例如阈值、最小面积、像素当量）。</summary>
        public Dictionary<string, double> Numbers { get; set; }

        /// <summary>开关型参数（随工程保存，例如反相、显示轴线）。</summary>
        public Dictionary<string, bool> Flags { get; set; }

        /// <summary>枚举型参数文本（随工程保存，例如判定指标 / 运算符）。</summary>
        public Dictionary<string, string> Texts { get; set; }

        /// <summary>
        /// 结果判定节点专用：判定规则（指标 + 运算符 + 阈值），随工程保存。
        /// 其他类型节点为 null。
        /// </summary>
        public JobRule Rule { get; set; }

        /// <summary>
        /// 图像源节点专用：本流程使用的检测图像路径（随工程保存）。
        /// 为空时回落到工程（VisionProject.ImagePath）配置的图像。
        /// </summary>
        public string ImagePath { get; set; }

        /// <summary>最近一次运行的节点状态（运行期字段，不参与序列化语义）。</summary>
        public NodeRunState RunState { get; set; }

        /// <summary>最近一次运行的结果文字。</summary>
        public string RunMessage { get; set; }

        /// <summary>最近一次运行的耗时（毫秒）。</summary>
        public long ElapsedMs { get; set; }

        public double GetNumber(string key)
        {
            double value;
            if (Numbers != null && Numbers.TryGetValue(key, out value))
            {
                return value;
            }

            return FlowCatalog.GetDefaultNumber(Type, key);
        }

        public bool GetBool(string key)
        {
            bool value;
            if (Flags != null && Flags.TryGetValue(key, out value))
            {
                return value;
            }

            return FlowCatalog.GetDefaultBool(Type, key);
        }

        public void SetNumber(string key, double value)
        {
            if (Numbers == null)
            {
                Numbers = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            }

            Numbers[key] = value;
            RunState = NodeRunState.None;
            RefreshRuleIfNeeded();
        }

        public void SetBool(string key, bool value)
        {
            if (Flags == null)
            {
                Flags = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            }

            Flags[key] = value;
            RunState = NodeRunState.None;
        }

        /// <summary>取枚举型参数文本，未设置时回落到该参数的默认值。</summary>
        public string GetText(string key)
        {
            string value;
            if (Texts != null && Texts.TryGetValue(key, out value))
            {
                return value;
            }

            return FlowCatalog.GetDefaultText(Type, key);
        }

        public void SetText(string key, string value)
        {
            if (Texts == null)
            {
                Texts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }

            Texts[key] = value ?? string.Empty;
            RunState = NodeRunState.None;
            RefreshRuleIfNeeded();
        }

        /// <summary>取结果判定节点的判定规则（非结果节点返回 null）。</summary>
        public JobRule GetRule()
        {
            if (Type != FlowNodeType.Result)
            {
                return null;
            }

            if (Rule == null)
            {
                Rule = BuildRule();
            }

            return Rule;
        }

        /// <summary>参数被修改后重算判定规则，保证“属性面板改参数 → 立即按新规则判定”。</summary>
        public void RefreshRuleIfNeeded()
        {
            if (Type == FlowNodeType.Result)
            {
                Rule = BuildRule();
            }
        }

        private JobRule BuildRule()
        {
            string metricKey = JobMetricCatalog.KeyFromLabel(GetText(FlowParamKeys.RuleMetric));
            JobRuleOperator op = JobRuleText.ParseOrFirst(GetText(FlowParamKeys.RuleOperator));
            double threshold = GetNumber(FlowParamKeys.RuleThreshold);
            return new JobRule(metricKey, op, threshold);
        }

        public FlowNode Clone()
        {
            FlowNode copy = new FlowNode
            {
                Id = Id,
                Type = Type,
                Title = Title,
                X = X,
                Y = Y,
                Enabled = Enabled,
                GroupId = GroupId,
                ImagePath = ImagePath,
                Rule = Rule == null ? null : Rule.Clone()
            };
            if (Numbers != null)
            {
                foreach (KeyValuePair<string, double> pair in Numbers)
                {
                    copy.Numbers[pair.Key] = pair.Value;
                }
            }

            if (Flags != null)
            {
                foreach (KeyValuePair<string, bool> pair in Flags)
                {
                    copy.Flags[pair.Key] = pair.Value;
                }
            }

            if (Texts != null)
            {
                foreach (KeyValuePair<string, string> pair in Texts)
                {
                    copy.Texts[pair.Key] = pair.Value;
                }
            }

            return copy;
        }
    }

    /// <summary>节点连线（From 的输出 → To 的输入）。</summary>
    public class FlowLink
    {
        public string FromId { get; set; }

        public string ToId { get; set; }

        public FlowLink Clone()
        {
            return new FlowLink { FromId = FromId, ToId = ToId };
        }
    }

    /// <summary>
    /// 视觉流程：节点集合 + 连线集合，随工程（*.vprj）一起序列化保存 / 导入。
    /// 执行时按连线顺序串成一条分析链。
    /// </summary>
    public class VisionFlow
    {
        public VisionFlow()
        {
            Nodes = new List<FlowNode>();
            Links = new List<FlowLink>();
            Groups = CreateDefaultGroups();
        }

        public List<FlowNode> Nodes { get; set; }

        public List<FlowLink> Links { get; set; }

        /// <summary>工具组（工具树分组，随工程保存）。</summary>
        public List<ToolGroup> Groups { get; set; }

        /// <summary>内置四段工具组：图像输入 / 图像处理 / 检测工具 / 结果判定。</summary>
        public static List<ToolGroup> CreateDefaultGroups()
        {
            return new List<ToolGroup>
            {
                new ToolGroup(JobGroupKeys.Input, JobGroupKeys.GetName(JobGroupKeys.Input)),
                new ToolGroup(JobGroupKeys.ImageProc, JobGroupKeys.GetName(JobGroupKeys.ImageProc)),
                new ToolGroup(JobGroupKeys.Inspect, JobGroupKeys.GetName(JobGroupKeys.Inspect)),
                new ToolGroup(JobGroupKeys.Result, JobGroupKeys.GetName(JobGroupKeys.Result))
            };
        }

        /// <summary>
        /// 补齐工具组：旧工程没有 Groups、或节点没有 GroupId 时，
        /// 按节点类型回填到默认组（只改分组显示，不动连线与参数）。
        /// </summary>
        public void NormalizeGroups()
        {
            if (Groups == null)
            {
                Groups = new List<ToolGroup>();
            }

            foreach (string groupId in FlowCatalog.GroupOrder)
            {
                if (!Groups.Exists(g => g.Id == groupId))
                {
                    Groups.Add(new ToolGroup(groupId, JobGroupKeys.GetName(groupId)));
                }
            }

            foreach (FlowNode node in Nodes)
            {
                if (string.IsNullOrWhiteSpace(node.GroupId))
                {
                    node.GroupId = FlowCatalog.GetDefaultGroupId(node.Type);
                }
            }

            // 结果判定节点必须带规则：旧工程补一条默认规则，避免载入后无法判定
            foreach (FlowNode node in Nodes)
            {
                if (node.Type == FlowNodeType.Result && node.Rule == null)
                {
                    node.RefreshRuleIfNeeded();
                }
            }
        }

        /// <summary>取节点所在工具组的名称（找不到时回落到默认组名）。</summary>
        public string GetGroupName(FlowNode node)
        {
            if (node == null)
            {
                return string.Empty;
            }

            string groupId = string.IsNullOrWhiteSpace(node.GroupId)
                ? FlowCatalog.GetDefaultGroupId(node.Type)
                : node.GroupId;
            ToolGroup group = Groups == null ? null : Groups.Find(g => g.Id == groupId);
            return group == null ? JobGroupKeys.GetName(groupId) : group.Name;
        }

        public VisionFlow Clone()
        {
            VisionFlow copy = new VisionFlow();
            copy.Nodes.Clear();
            copy.Links.Clear();
            copy.Groups.Clear();
            foreach (FlowNode node in Nodes)
            {
                copy.Nodes.Add(node.Clone());
            }

            foreach (FlowLink link in Links)
            {
                copy.Links.Add(link.Clone());
            }

            if (Groups != null)
            {
                foreach (ToolGroup group in Groups)
                {
                    copy.Groups.Add(new ToolGroup(group.Id, group.Name) { Collapsed = group.Collapsed });
                }
            }

            return copy;
        }

        public FlowNode Find(string nodeId)
        {
            if (string.IsNullOrEmpty(nodeId) || Nodes == null)
            {
                return null;
            }

            foreach (FlowNode node in Nodes)
            {
                if (node.Id == nodeId)
                {
                    return node;
                }
            }

            return null;
        }

        public FlowNode AddNode(FlowNodeType type, int x, int y)
        {
            FlowNode node = new FlowNode
            {
                Type = type,
                Title = FlowCatalog.GetTitle(type),
                GroupId = FlowCatalog.GetDefaultGroupId(type),
                X = Math.Max(0, x),
                Y = Math.Max(0, y)
            };

            if (type == FlowNodeType.Result)
            {
                node.RefreshRuleIfNeeded();
            }

            Nodes.Add(node);
            return node;
        }

        public void RemoveNode(string nodeId)
        {
            Nodes.RemoveAll(n => n.Id == nodeId);
            Links.RemoveAll(l => l.FromId == nodeId || l.ToId == nodeId);
        }

        /// <summary>
        /// 建立连线：每个节点最多一条输入、一条输出，并做环路检查。
        /// </summary>
        public bool Connect(string fromId, string toId, out string reason)
        {
            reason = null;
            if (fromId == toId)
            {
                reason = "不能连接到自身";
                return false;
            }

            if (Find(fromId) == null || Find(toId) == null)
            {
                reason = "节点不存在";
                return false;
            }

            if (Links.Exists(l => l.FromId == fromId))
            {
                reason = "该节点已有输出连线";
                return false;
            }

            if (Links.Exists(l => l.ToId == toId))
            {
                reason = "该节点已有输入连线";
                return false;
            }

            if (WouldCreateCycle(fromId, toId))
            {
                reason = "不允许形成环路";
                return false;
            }

            Links.Add(new FlowLink { FromId = fromId, ToId = toId });
            return true;
        }

        private bool WouldCreateCycle(string fromId, string toId)
        {
            // 若从 toId 沿连线能走回 fromId，则新增这条边会成环
            string cursor = toId;
            int guard = 0;
            while (!string.IsNullOrEmpty(cursor) && guard++ < 256)
            {
                if (cursor == fromId)
                {
                    return true;
                }

                FlowLink next = Links.Find(l => l.FromId == cursor);
                cursor = next == null ? null : next.ToId;
            }

            return false;
        }

        /// <summary>取流程起点：没有输入连线的节点（多个时取第一个）。</summary>
        public FlowNode GetStartNode()
        {
            foreach (FlowNode node in Nodes)
            {
                if (!Links.Exists(l => l.ToId == node.Id))
                {
                    return node;
                }
            }

            return null;
        }

        /// <summary>执行前清空各节点的运行状态，避免上一轮的绿/红背景误导操作者。</summary>
        public void ResetRunState()
        {
            foreach (FlowNode node in Nodes)
            {
                node.RunState = NodeRunState.None;
                node.RunMessage = null;
                node.ElapsedMs = 0;
            }
        }

        /// <summary>按连线顺序展开执行链。</summary>
        public List<FlowNode> GetChain()
        {
            List<FlowNode> chain = new List<FlowNode>();
            FlowNode node = GetStartNode();
            int guard = 0;
            while (node != null && guard++ < 256)
            {
                if (chain.Contains(node))
                {
                    break;
                }

                chain.Add(node);
                FlowLink next = Links.Find(l => l.FromId == node.Id);
                node = next == null ? null : Find(next.ToId);
            }

            return chain;
        }

        public bool Validate(out string message)
        {
            message = null;
            if (Nodes == null || Nodes.Count == 0)
            {
                message = "流程为空，请从左侧工具箱拖入功能节点。";
                return false;
            }

            if (GetStartNode() == null)
            {
                message = "流程缺少起点节点（所有节点都有输入连线）。";
                return false;
            }

            if (GetChain().Count == 0)
            {
                message = "流程无法展开执行链。";
                return false;
            }

            return true;
        }

        /// <summary>
        /// 兼容旧工程（横向摆放）：执行链不是一列、y 不递增时，自动重排成“从上到下”。
        /// 返回是否发生了调整；仅改坐标，不动连线与参数。
        /// </summary>
        public bool NormalizeVerticalLayout()
        {
            const int columnX = 60;
            const int startY = 24;
            const int stepY = 92;

            List<FlowNode> chain = GetChain();
            if (chain.Count < 2)
            {
                return false;
            }

            bool alreadyVertical = true;
            for (int i = 1; i < chain.Count; i++)
            {
                if (chain[i].X != chain[0].X || chain[i].Y <= chain[i - 1].Y)
                {
                    alreadyVertical = false;
                    break;
                }
            }

            if (alreadyVertical)
            {
                return false;
            }

            for (int i = 0; i < chain.Count; i++)
            {
                chain[i].X = columnX;
                chain[i].Y = startY + stepY * i;
            }

            // 未接入执行链的节点放在右侧一列，避免盖住主链
            int sideX = columnX + 220;
            int sideY = startY;
            foreach (FlowNode node in Nodes)
            {
                if (chain.Contains(node))
                {
                    continue;
                }

                node.X = sideX;
                node.Y = sideY;
                sideY += stepY;
            }

            return true;
        }

        /// <summary>
        /// 生成示例流程：图像源 → 计数 → 缺陷 → 尺寸 → 定位 → 识别 → 结果判定。
        /// 节点自上而下纵向排列（x 相同、y 递增），连线方向与执行顺序一致。
        /// </summary>
        public static VisionFlow CreateDefault()
        {
            VisionFlow flow = new VisionFlow();
            const int columnX = 60;
            const int startY = 24;
            const int stepY = 92;

            FlowNode source = flow.AddNode(FlowNodeType.ImageSource, columnX, startY);
            FlowNode count = flow.AddNode(FlowNodeType.Count, columnX, startY + stepY);
            FlowNode defect = flow.AddNode(FlowNodeType.Defect, columnX, startY + stepY * 2);
            FlowNode dimension = flow.AddNode(FlowNodeType.Dimension, columnX, startY + stepY * 3);
            FlowNode locate = flow.AddNode(FlowNodeType.Locate, columnX, startY + stepY * 4);
            FlowNode recognize = flow.AddNode(FlowNodeType.Recognize, columnX, startY + stepY * 5);
            FlowNode result = flow.AddNode(FlowNodeType.Result, columnX, startY + stepY * 6);

            // 默认判定规则：宽度 ≥ 1 mm（示例图像实测约 20 mm，应判 PASS）
            result.SetText(FlowParamKeys.RuleMetric, JobMetricCatalog.LabelFromKey("dimension.width"));
            result.SetText(FlowParamKeys.RuleOperator, JobRuleText.ToText(JobRuleOperator.GreaterOrEqual));
            result.SetNumber(FlowParamKeys.RuleThreshold, 1);

            string reason;
            flow.Connect(source.Id, count.Id, out reason);
            flow.Connect(count.Id, defect.Id, out reason);
            flow.Connect(defect.Id, dimension.Id, out reason);
            flow.Connect(dimension.Id, locate.Id, out reason);
            flow.Connect(locate.Id, recognize.Id, out reason);
            flow.Connect(recognize.Id, result.Id, out reason);
            flow.NormalizeGroups();
            return flow;
        }
    }

    /// <summary>单个节点的执行结果。</summary>
    public class FlowStepResult
    {
        public FlowStepResult()
        {
            Values = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        }

        public string NodeId { get; set; }

        public FlowNodeType NodeType { get; set; }

        public string Title { get; set; }

        /// <summary>节点所属工具组名称（Job 报告按组显示）。</summary>
        public string GroupName { get; set; }

        public string Message { get; set; }

        public long ElapsedMs { get; set; }

        public bool Succeeded { get; set; }

        /// <summary>本节点输出端子的数值（键与 JobMetricCatalog 一致，例如 count.total）。</summary>
        public Dictionary<string, double> Values { get; private set; }

        /// <summary>该节点执行后的标注图（由 FlowRunResult 统一释放，可转交 ViewModel 使用）。</summary>
        public Bitmap Image { get; set; }

        /// <summary>写入一个输出端子值（同时供 Job 判定与报告使用）。</summary>
        public void SetValue(string key, double value)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return;
            }

            Values[key] = value;
        }
    }

    /// <summary>整条流程的执行结果（FinalImage 与各步 Image 由调用方负责释放）。</summary>
    public class FlowRunResult : IDisposable
    {
        public FlowRunResult()
        {
            Steps = new List<FlowStepResult>();
            Values = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        }

        public List<FlowStepResult> Steps { get; private set; }

        /// <summary>汇总后的全部输出端子值（后执行的节点覆盖同名键）。</summary>
        public Dictionary<string, double> Values { get; private set; }

        /// <summary>Job 判定：由流程里的“结果判定”节点给出；没有该节点时按全部步骤是否成功。</summary>
        public JobVerdict Verdict { get; set; }

        /// <summary>判定说明（例如“判定 PASS：宽度 20.000 mm ≥ 1.000 mm”）。</summary>
        public string VerdictMessage { get; set; }

        /// <summary>最后一个节点的输出图像（带标注）。</summary>
        public Bitmap FinalImage { get; set; }

        public string Message { get; set; }

        public long ElapsedMs { get; set; }

        public bool Success { get; set; }

        public void Dispose()
        {
            if (FinalImage != null)
            {
                FinalImage.Dispose();
                FinalImage = null;
            }

            foreach (FlowStepResult step in Steps)
            {
                if (step.Image != null)
                {
                    step.Image.Dispose();
                    step.Image = null;
                }
            }
        }
    }
}
