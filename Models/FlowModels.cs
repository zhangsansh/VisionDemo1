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
        Recognize = 5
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
        Bool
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

        public static NodeParameterSpec Bool(string key, string label, bool defaultValue)
        {
            return new NodeParameterSpec(key, label, defaultValue);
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
    }

    /// <summary>节点目录：名称、说明、配色，供工具箱与画布共用（避免视图层硬编码）。</summary>
    public static class FlowCatalog
    {
        public static readonly FlowNodeType[] AllTypes =
        {
            FlowNodeType.ImageSource,
            FlowNodeType.Count,
            FlowNodeType.Defect,
            FlowNodeType.Dimension,
            FlowNodeType.Locate,
            FlowNodeType.Recognize
        };

        public static string GetTitle(FlowNodeType type)
        {
            switch (type)
            {
                case FlowNodeType.ImageSource:
                    return "图像源";
                case FlowNodeType.Count:
                    return "计数";
                case FlowNodeType.Defect:
                    return "缺陷检测";
                case FlowNodeType.Dimension:
                    return "尺寸测量";
                case FlowNodeType.Locate:
                    return "定位";
                case FlowNodeType.Recognize:
                    return "识别";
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
                case FlowNodeType.Count:
                    return "阈值分割 + 轮廓过滤，统计目标数量";
                case FlowNodeType.Defect:
                    return "边缘异常 + 面积区间，标记缺陷位置";
                case FlowNodeType.Dimension:
                    return "最小外接矩形，输出宽高（mm）";
                case FlowNodeType.Locate:
                    return "质心与旋转角，输出定位坐标";
                case FlowNodeType.Recognize:
                    return "多边形逼近 + 圆度，判别形状类别";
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
                case FlowNodeType.Count:
                    return "CNT";
                case FlowNodeType.Defect:
                    return "DEF";
                case FlowNodeType.Dimension:
                    return "DIM";
                case FlowNodeType.Locate:
                    return "LOC";
                case FlowNodeType.Recognize:
                    return "REC";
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
                case FlowNodeType.Count:
                    return Color.FromArgb(22, 138, 104);
                case FlowNodeType.Defect:
                    return Color.FromArgb(191, 74, 62);
                case FlowNodeType.Dimension:
                    return Color.FromArgb(163, 116, 32);
                case FlowNodeType.Locate:
                    return Color.FromArgb(94, 86, 168);
                case FlowNodeType.Recognize:
                    return Color.FromArgb(126, 79, 145);
                default:
                    return Color.Gray;
            }
        }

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
        }

        public string Id { get; set; }

        public FlowNodeType Type { get; set; }

        /// <summary>显示名称，默认取类型名称，可自行改名。</summary>
        public string Title { get; set; }

        public int X { get; set; }

        public int Y { get; set; }

        public bool Enabled { get; set; }

        /// <summary>数值参数（随工程保存，例如阈值、最小面积、像素当量）。</summary>
        public Dictionary<string, double> Numbers { get; set; }

        /// <summary>开关型参数（随工程保存，例如反相、显示轴线）。</summary>
        public Dictionary<string, bool> Flags { get; set; }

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
                ImagePath = ImagePath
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
        }

        public List<FlowNode> Nodes { get; set; }

        public List<FlowLink> Links { get; set; }

        public VisionFlow Clone()
        {
            VisionFlow copy = new VisionFlow();
            foreach (FlowNode node in Nodes)
            {
                copy.Nodes.Add(node.Clone());
            }

            foreach (FlowLink link in Links)
            {
                copy.Links.Add(link.Clone());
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
                X = Math.Max(0, x),
                Y = Math.Max(0, y)
            };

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
        /// 生成示例流程：图像源 → 计数 → 缺陷 → 尺寸 → 定位 → 识别。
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

            string reason;
            flow.Connect(source.Id, count.Id, out reason);
            flow.Connect(count.Id, defect.Id, out reason);
            flow.Connect(defect.Id, dimension.Id, out reason);
            flow.Connect(dimension.Id, locate.Id, out reason);
            flow.Connect(locate.Id, recognize.Id, out reason);
            return flow;
        }
    }

    /// <summary>单个节点的执行结果。</summary>
    public class FlowStepResult
    {
        public string NodeId { get; set; }

        public FlowNodeType NodeType { get; set; }

        public string Title { get; set; }

        public string Message { get; set; }

        public long ElapsedMs { get; set; }

        public bool Succeeded { get; set; }

        /// <summary>该节点执行后的标注图（由 FlowRunResult 统一释放，可转交 ViewModel 使用）。</summary>
        public Bitmap Image { get; set; }
    }

    /// <summary>整条流程的执行结果（FinalImage 与各步 Image 由调用方负责释放）。</summary>
    public class FlowRunResult : IDisposable
    {
        public FlowRunResult()
        {
            Steps = new List<FlowStepResult>();
        }

        public List<FlowStepResult> Steps { get; private set; }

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
