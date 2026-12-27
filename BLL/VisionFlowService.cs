using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using OpenCvSharp;
using VisionDemo1.Models;
using Point = OpenCvSharp.Point;
using Size = OpenCvSharp.Size;

namespace VisionDemo1.BLL
{
    /// <summary>可视化流程执行服务契约。</summary>
    public interface IVisionFlowService
    {
        /// <summary>按流程连线顺序执行整条视觉分析链。</summary>
        FlowRunResult Run(string imagePath, VisionFlow flow, AlgorithmParameter parameter, RoiRegion roi);

        /// <summary>
        /// 执行流程的一部分：
        /// <paramref name="onlyNode"/> = false 时执行“起点 → endNodeId”的链路；
        /// = true 时只执行 endNodeId 这一个工具（自动补一个输入图像源）。
        /// </summary>
        FlowRunResult RunSegment(string imagePath, VisionFlow flow, AlgorithmParameter parameter, RoiRegion roi,
            string endNodeId, bool onlyNode);
    }

    /// <summary>
    /// 视觉流程业务：把画布上的节点串成一条图像处理链，逐节点执行并输出标注图。
    /// 五类功能节点（计数 / 缺陷 / 尺寸 / 定位 / 识别）全部基于 OpenCV 实现，
    /// 视图层只拿到最终位图与文字结果，不接触任何 OpenCV 类型。
    /// </summary>
    public class VisionFlowService : IVisionFlowService
    {
        /// <summary>缺陷判定的面积上限比例（占图像面积），用于排除整块背景轮廓。</summary>
        private const double DefectMaxAreaRatio = 0.02;

        public FlowRunResult Run(string imagePath, VisionFlow flow, AlgorithmParameter parameter, RoiRegion roi)
        {
            if (flow == null)
            {
                throw new ArgumentNullException("flow");
            }

            string invalid;
            if (!flow.Validate(out invalid))
            {
                throw new InvalidOperationException(invalid);
            }

            // 图像源节点可单独“选择图像”，优先于工程配置的图像
            string effectivePath = ResolveFlowImagePath(flow, imagePath);
            if (string.IsNullOrWhiteSpace(effectivePath) || !File.Exists(effectivePath))
            {
                throw new FileNotFoundException("待分析图像不存在：" + effectivePath, effectivePath);
            }

            AlgorithmParameter p = parameter == null ? new AlgorithmParameter() : parameter;
            List<FlowNode> chain = flow.GetChain();
            FlowRunResult result = new FlowRunResult();
            Stopwatch total = Stopwatch.StartNew();
            flow.ResetRunState();

            using (Mat raw = Cv2.ImRead(effectivePath, ImreadModes.Unchanged))
            {
                if (raw.Empty())
                {
                    throw new InvalidOperationException("图像解码失败，请确认文件格式：" + Path.GetFileName(effectivePath));
                }

                using (Mat bgr = ToBgr(raw))
                {
                    // ROI 由“图像源”节点按自身参数决定是否裁剪，便于在属性面板里开关
                    Mat current = bgr.Clone();
                    try
                    {
                        foreach (FlowNode node in chain)
                        {
                            FlowStepResult step = new FlowStepResult
                            {
                                NodeId = node.Id,
                                NodeType = node.Type,
                                Title = string.IsNullOrWhiteSpace(node.Title) ? FlowCatalog.GetTitle(node.Type) : node.Title,
                                Succeeded = true
                            };

                            Stopwatch watch = Stopwatch.StartNew();
                            try
                            {
                                Mat output = ExecuteNode(node, current, p, roi, step);
                                watch.Stop();
                                step.ElapsedMs = watch.ElapsedMilliseconds;
                                if (output != null && !ReferenceEquals(output, current))
                                {
                                    current.Dispose();
                                    current = output;
                                }
                            }
                            catch (Exception ex)
                            {
                                watch.Stop();
                                step.ElapsedMs = watch.ElapsedMilliseconds;
                                step.Succeeded = false;
                                step.Message = "执行失败：" + ex.Message;
                                node.RunState = NodeRunState.Failed;
                                node.RunMessage = step.Message;
                                node.ElapsedMs = step.ElapsedMs;
                                step.Image = MatToBitmap(current);
                                result.Steps.Add(step);
                                break;
                            }

                            node.RunState = step.Succeeded ? NodeRunState.Success : NodeRunState.Failed;
                            node.RunMessage = step.Message;
                            node.ElapsedMs = step.ElapsedMs;
                            step.Image = MatToBitmap(current);
                            result.Steps.Add(step);
                        }

                        total.Stop();
                        result.ElapsedMs = total.ElapsedMilliseconds;
                        result.Success = true;
                        foreach (FlowStepResult step in result.Steps)
                        {
                            if (!step.Succeeded)
                            {
                                result.Success = false;
                                break;
                            }
                        }

                        result.FinalImage = MatToBitmap(current);
                        result.Message = BuildSummary(result);
                        return result;
                    }
                    finally
                    {
                        current.Dispose();
                    }
                }
            }
        }

        /// <summary>
        /// 解析流程实际使用的图像：优先取“图像源”节点上单独选择的图像，
        /// 未设置或文件已不存在时回落到工程配置的图像。
        /// </summary>
        public static string ResolveFlowImagePath(VisionFlow flow, string projectImagePath)
        {
            if (flow != null && flow.Nodes != null)
            {
                foreach (FlowNode node in flow.Nodes)
                {
                    if (node.Type == FlowNodeType.ImageSource && !string.IsNullOrWhiteSpace(node.ImagePath) &&
                        File.Exists(node.ImagePath))
                    {
                        return node.ImagePath;
                    }
                }
            }

            return projectImagePath;
        }

        /// <summary>“只运行选中工具”时补的合成图像源节点 Id（不属于工程流程）。</summary>
        public const string SyntheticSourceId = "__input__";

        /// <summary>
        /// 执行流程的一部分。“运行单个流程”= 起点到选中节点的链路；“运行选中工具”= 只有选中节点。
        /// 节点按 Id 复制执行，执行结果由调用方按 Id 回写到原节点，因此不会影响流程结构。
        /// </summary>
        public FlowRunResult RunSegment(string imagePath, VisionFlow flow, AlgorithmParameter parameter, RoiRegion roi,
            string endNodeId, bool onlyNode)
        {
            if (flow == null)
            {
                throw new ArgumentNullException("flow");
            }

            VisionFlow segment = BuildSegment(flow, endNodeId, onlyNode);
            if (segment == null)
            {
                throw new InvalidOperationException(onlyNode
                    ? "选中的工具节点不存在，请先在画布上选择一个工具。"
                    : "选中的工具不在主流程链上：请先用连线把它接入流程，或改用“运行选中工具”。");
            }

            return Run(imagePath, segment, parameter, roi);
        }

        /// <summary>按需裁出子流程（节点为深拷贝，保留原 Id）。</summary>
        private static VisionFlow BuildSegment(VisionFlow flow, string endNodeId, bool onlyNode)
        {
            FlowNode end = flow.Find(endNodeId);
            if (end == null)
            {
                return null;
            }

            VisionFlow segment = new VisionFlow();
            if (onlyNode)
            {
                FlowNode source = new FlowNode
                {
                    Id = SyntheticSourceId,
                    Type = FlowNodeType.ImageSource,
                    Title = "输入图像",
                    X = 20,
                    Y = 40
                };
                source.SetBool(FlowParamKeys.UseRoi, false);

                FlowNode copy = end.Clone();
                copy.X = 180;
                copy.Y = 40;
                segment.Nodes.Add(source);
                segment.Nodes.Add(copy);
                segment.Links.Add(new FlowLink { FromId = source.Id, ToId = copy.Id });
                return segment;
            }

            List<FlowNode> chain = flow.GetChain();
            int index = chain.FindIndex(n => n.Id == endNodeId);
            if (index < 0)
            {
                return null;
            }

            for (int i = 0; i <= index; i++)
            {
                FlowNode copy = chain[i].Clone();
                segment.Nodes.Add(copy);
                if (i > 0)
                {
                    segment.Links.Add(new FlowLink { FromId = chain[i - 1].Id, ToId = copy.Id });
                }
            }

            return segment;
        }

        private static string BuildSummary(FlowRunResult result)
        {
            int ok = 0;
            foreach (FlowStepResult step in result.Steps)
            {
                if (step.Succeeded)
                {
                    ok++;
                }
            }

            return string.Format("流程执行完成：{0}/{1} 步成功，总耗时 {2} ms",
                ok, result.Steps.Count, result.ElapsedMs);
        }

        #region 节点执行

        /// <summary>执行单个节点，结果文字写入 step，返回新的输出图像。节点参数全部取自 FlowNode。</summary>
        private Mat ExecuteNode(FlowNode node, Mat input, AlgorithmParameter p, RoiRegion roi, FlowStepResult step)
        {
            switch (node.Type)
            {
                case FlowNodeType.ImageSource:
                    return ExecuteImageSource(node, input, roi, step);
                case FlowNodeType.Count:
                    return ExecuteCount(node, input, step);
                case FlowNodeType.Defect:
                    return ExecuteDefect(node, input, step);
                case FlowNodeType.Dimension:
                    return ExecuteDimension(node, input, p, step);
                case FlowNodeType.Locate:
                    return ExecuteLocate(node, input, p, step);
                case FlowNodeType.Recognize:
                    return ExecuteRecognize(node, input, p, step);
                default:
                    step.Message = "未知节点类型，已透传图像";
                    return input.Clone();
            }
        }

        private Mat ExecuteImageSource(FlowNode node, Mat input, RoiRegion roi, FlowStepResult step)
        {
            bool useRoi = node.GetBool(FlowParamKeys.UseRoi);
            string sourceTag = string.IsNullOrWhiteSpace(node.ImagePath)
                ? "工程图像"
                : Path.GetFileName(node.ImagePath);

            if (!useRoi || roi == null || roi.Width <= 0 || roi.Height <= 0)
            {
                step.Message = string.Format("图像源（{0}）：整图 {1}×{2} px，{3} 通道",
                    sourceTag, input.Width, input.Height, input.Channels());
                return input.Clone();
            }

            Rect rect = ResolveRoi(roi, input.Width, input.Height);
            Mat cropped = new Mat(input, rect).Clone();
            step.Message = string.Format("图像源（{0}）：ROI ({1},{2}) {3}×{4} px",
                sourceTag, rect.X, rect.Y, rect.Width, rect.Height);
            return cropped;
        }

        private Mat ExecuteCount(FlowNode node, Mat input, FlowStepResult step)
        {
            int threshold = (int)node.GetNumber(FlowParamKeys.Threshold);
            bool invert = node.GetBool(FlowParamKeys.Invert);
            double minArea = node.GetNumber(FlowParamKeys.MinArea);
            int openKernel = (int)node.GetNumber(FlowParamKeys.OpenKernel);

            Mat canvas = input.Clone();
            using (Mat gray = ToGray(input))
            using (Mat binary = BuildBinary(gray, threshold, invert, 3))
            using (Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(MakeOdd(Math.Max(1, openKernel)), MakeOdd(Math.Max(1, openKernel)))))
            using (Mat clean = new Mat())
            {
                Cv2.MorphologyEx(binary, clean, MorphTypes.Open, kernel);

                Point[][] contours;
                HierarchyIndex[] hierarchy;
                Cv2.FindContours(clean, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

                int index = 0;
                foreach (Point[] contour in contours)
                {
                    if (Cv2.ContourArea(contour) < Math.Max(0, minArea))
                    {
                        continue;
                    }

                    index++;
                    Cv2.DrawContours(canvas, new[] { contour }, -1, new Scalar(0, 200, 0), 2);
                    Rect box = Cv2.BoundingRect(contour);
                    Cv2.PutText(canvas, "#" + index, new Point(box.X, Math.Max(14, box.Y - 4)),
                        HersheyFonts.HersheySimplex, 0.5, new Scalar(0, 0, 255), 1, LineTypes.AntiAlias);
                }

                step.Message = index == 0
                    ? "计数：未检测到目标（请检查阈值 / 最小面积）"
                    : string.Format("计数：{0} 个目标（阈值 {1}，面积 ≥ {2:F0} px²）", index, threshold, Math.Max(0, minArea));
                DrawBanner(canvas, "COUNT " + index, new Scalar(0, 150, 0));
            }

            return canvas;
        }

        private Mat ExecuteDefect(FlowNode node, Mat input, FlowStepResult step)
        {
            int edgeLow = (int)node.GetNumber(FlowParamKeys.EdgeLow);
            int edgeHigh = (int)node.GetNumber(FlowParamKeys.EdgeHigh);
            double minArea = node.GetNumber(FlowParamKeys.MinArea);
            double maxArea = node.GetNumber(FlowParamKeys.MaxArea);

            Mat canvas = input.Clone();
            using (Mat gray = ToGray(input))
            using (Mat edges = new Mat())
            {
                Cv2.Canny(gray, edges, Clamp(edgeLow, 1, 255), Clamp(edgeHigh, 2, 255));
                using (Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(3, 3)))
                using (Mat closed = new Mat())
                {
                    Cv2.MorphologyEx(edges, closed, MorphTypes.Close, kernel);

                    Point[][] contours;
                    HierarchyIndex[] hierarchy;
                    Cv2.FindContours(closed, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

                    double limit = maxArea > 0
                        ? maxArea
                        : Math.Max(minArea * 20, input.Width * input.Height * DefectMaxAreaRatio);
                    int defects = 0;
                    foreach (Point[] contour in contours)
                    {
                        double area = Cv2.ContourArea(contour);
                        if (area < Math.Max(1, minArea) || area > limit)
                        {
                            continue;
                        }

                        defects++;
                        Rect box = Cv2.BoundingRect(contour);
                        Cv2.Rectangle(canvas, box, new Scalar(0, 0, 255), 2);
                        Cv2.PutText(canvas, "D" + defects, new Point(box.X, Math.Max(14, box.Y - 4)),
                            HersheyFonts.HersheySimplex, 0.45, new Scalar(0, 0, 255), 1, LineTypes.AntiAlias);
                    }

                    step.Message = defects == 0
                        ? "缺陷：未发现异常区域（判定合格）"
                        : string.Format("缺陷：{0} 处可疑区域（面积 {1:F0}~{2:F0} px²）", defects, Math.Max(1, minArea), limit);
                    DrawBanner(canvas, defects == 0 ? "DEFECT NG-FREE" : "DEFECT " + defects,
                        defects == 0 ? new Scalar(0, 150, 0) : new Scalar(0, 0, 220));
                }
            }

            return canvas;
        }

        private Mat ExecuteDimension(FlowNode node, Mat input, AlgorithmParameter p, FlowStepResult step)
        {
            double minArea = node.GetNumber(FlowParamKeys.MinArea);
            Mat canvas = input.Clone();
            using (Mat gray = ToGray(input))
            using (Mat binary = BuildBinary(gray, p))
            {
                Point[] largest = FindLargestContour(binary, minArea);
                if (largest == null)
                {
                    step.Succeeded = false;
                    step.Message = "尺寸：未找到有效轮廓（请调小最小面积或检查阈值）";
                    DrawBanner(canvas, "SIZE FAILED", new Scalar(0, 0, 220));
                    return canvas;
                }

                double pixel = node.GetNumber(FlowParamKeys.PixelSize);
                if (pixel <= 0)
                {
                    pixel = p.PixelSizeMm;
                }

                RotatedRect box = Cv2.MinAreaRect(largest);
                Point2f[] corners = box.Points();
                for (int i = 0; i < corners.Length; i++)
                {
                    Point a = new Point((int)corners[i].X, (int)corners[i].Y);
                    Point b = new Point((int)corners[(i + 1) % corners.Length].X, (int)corners[(i + 1) % corners.Length].Y);
                    Cv2.Line(canvas, a, b, new Scalar(0, 215, 255), 2);
                }

                double widthMm = box.Size.Width * pixel;
                double heightMm = box.Size.Height * pixel;
                string label = string.Format("W {0:F2}mm  H {1:F2}mm", widthMm, heightMm);
                Point textPos = new Point((int)Math.Max(2, box.Center.X - 90), (int)Math.Max(16, box.Center.Y));
                Cv2.PutText(canvas, label, textPos, HersheyFonts.HersheySimplex, 0.55, new Scalar(0, 0, 0), 3, LineTypes.AntiAlias);
                Cv2.PutText(canvas, label, textPos, HersheyFonts.HersheySimplex, 0.55, new Scalar(0, 215, 255), 1, LineTypes.AntiAlias);

                step.Message = string.Format("尺寸：{0:F2} mm × {1:F2} mm（{2:F3} mm/px）",
                    widthMm, heightMm, pixel);
                DrawBanner(canvas, string.Format("SIZE {0:F1}x{1:F1}mm", widthMm, heightMm), new Scalar(120, 90, 0));
            }

            return canvas;
        }

        private Mat ExecuteLocate(FlowNode node, Mat input, AlgorithmParameter p, FlowStepResult step)
        {
            double minArea = node.GetNumber(FlowParamKeys.MinArea);
            bool showAxis = node.GetBool(FlowParamKeys.ShowAxis);
            Mat canvas = input.Clone();
            using (Mat gray = ToGray(input))
            using (Mat binary = BuildBinary(gray, p))
            {
                Point[] largest = FindLargestContour(binary, minArea);
                if (largest == null)
                {
                    step.Succeeded = false;
                    step.Message = "定位：未找到有效目标（请调小最小面积或检查阈值）";
                    DrawBanner(canvas, "LOCATE FAILED", new Scalar(0, 0, 220));
                    return canvas;
                }

                Moments moments = Cv2.Moments(largest);
                if (moments.M00 <= 0)
                {
                    step.Succeeded = false;
                    step.Message = "定位：目标面积异常，无法计算质心";
                    DrawBanner(canvas, "LOCATE FAILED", new Scalar(0, 0, 220));
                    return canvas;
                }

                double cx = moments.M10 / moments.M00;
                double cy = moments.M01 / moments.M00;
                RotatedRect box = Cv2.MinAreaRect(largest);
                double angle = NormalizeAngle(box.Angle);
                Point center = new Point((int)cx, (int)cy);

                Cv2.DrawMarker(canvas, center, new Scalar(0, 0, 255), MarkerTypes.Cross, 26, 2);
                Cv2.Circle(canvas, center, 24, new Scalar(0, 0, 255), 1);
                if (showAxis)
                {
                    Cv2.Line(canvas, new Point(0, center.Y), new Point(canvas.Width - 1, center.Y), new Scalar(200, 200, 200), 1);
                    Cv2.Line(canvas, new Point(center.X, 0), new Point(center.X, canvas.Height - 1), new Scalar(200, 200, 200), 1);
                }

                string label = string.Format("X {0:F1}  Y {1:F1}  A {2:F1}", cx, cy, angle);
                Point textPos = new Point(8, Math.Max(18, center.Y - 30));
                Cv2.PutText(canvas, label, textPos, HersheyFonts.HersheySimplex, 0.55, new Scalar(0, 0, 0), 3, LineTypes.AntiAlias);
                Cv2.PutText(canvas, label, textPos, HersheyFonts.HersheySimplex, 0.55, new Scalar(0, 0, 255), 1, LineTypes.AntiAlias);

                step.Message = string.Format("定位：中心 ({0:F1}, {1:F1}) px，角度 {2:F1}°", cx, cy, angle);
                DrawBanner(canvas, string.Format("LOCATE {0:F0},{1:F0} {2:F1}deg", cx, cy, angle), new Scalar(140, 90, 90));
            }

            return canvas;
        }

        private Mat ExecuteRecognize(FlowNode node, Mat input, AlgorithmParameter p, FlowStepResult step)
        {
            double minArea = node.GetNumber(FlowParamKeys.MinArea);
            double epsilonPercent = node.GetNumber(FlowParamKeys.EpsilonPercent);
            double circularityLimit = node.GetNumber(FlowParamKeys.Circularity);

            Mat canvas = input.Clone();
            using (Mat gray = ToGray(input))
            using (Mat binary = BuildBinary(gray, p))
            {
                Point[][] contours;
                HierarchyIndex[] hierarchy;
                Cv2.FindContours(binary, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

                int total = 0;
                int circles = 0;
                int rectangles = 0;
                int triangles = 0;
                int polygons = 0;

                foreach (Point[] contour in contours)
                {
                    double area = Cv2.ContourArea(contour);
                    if (area < Math.Max(0, minArea))
                    {
                        continue;
                    }

                    total++;
                    double perimeter = Cv2.ArcLength(contour, true);
                    double circularity = perimeter <= 0 ? 0 : 4 * Math.PI * area / (perimeter * perimeter);
                    Point[] approx = Cv2.ApproxPolyDP(contour, epsilonPercent / 100.0 * perimeter, true);

                    string name;
                    if (circularity >= circularityLimit)
                    {
                        name = "CIRCLE";
                        circles++;
                    }
                    else if (approx.Length == 3)
                    {
                        name = "TRIANGLE";
                        triangles++;
                    }
                    else if (approx.Length == 4)
                    {
                        name = "RECT";
                        rectangles++;
                    }
                    else
                    {
                        name = "POLYGON";
                        polygons++;
                    }

                    Cv2.DrawContours(canvas, new[] { contour }, -1, new Scalar(255, 128, 0), 2);
                    Rect box = Cv2.BoundingRect(contour);
                    string tag = name + " #" + total;
                    Cv2.PutText(canvas, tag, new Point(box.X, Math.Max(14, box.Y - 4)),
                        HersheyFonts.HersheySimplex, 0.45, new Scalar(0, 80, 200), 1, LineTypes.AntiAlias);
                }

                step.Message = total == 0
                    ? "识别：未找到可判别目标（请调小最小面积）"
                    : string.Format("识别：共 {0} 个目标 —— 圆 {1}、矩形 {2}、三角形 {3}、多边形 {4}",
                        total, circles, rectangles, triangles, polygons);
                DrawBanner(canvas, string.Format("RECOG C{0} R{1} T{2} P{3}", circles, rectangles, triangles, polygons),
                    new Scalar(140, 60, 120));
            }

            return canvas;
        }

        #endregion

        #region 图像工具

        private static Mat ToBgr(Mat raw)
        {
            if (raw.Channels() == 1)
            {
                Mat bgr = new Mat();
                Cv2.CvtColor(raw, bgr, ColorConversionCodes.GRAY2BGR);
                return bgr;
            }

            if (raw.Channels() == 4)
            {
                Mat bgr = new Mat();
                Cv2.CvtColor(raw, bgr, ColorConversionCodes.BGRA2BGR);
                return bgr;
            }

            return raw.Channels() == 3 ? raw.Clone() : new Mat();
        }

        private static Mat ToGray(Mat input)
        {
            if (input.Channels() == 1)
            {
                return input.Clone();
            }

            Mat gray = new Mat();
            Cv2.CvtColor(input, gray, ColorConversionCodes.BGR2GRAY);
            return gray;
        }

        /// <summary>按工程参数做滤波 + 二值化，作为各节点的公共预处理。</summary>
        private static Mat BuildBinary(Mat gray, AlgorithmParameter p)
        {
            int kernel = MakeOdd(p.BlurKernel);
            Mat blur = new Mat();
            if (kernel > 1)
            {
                Cv2.GaussianBlur(gray, blur, new Size(kernel, kernel), 0);
            }
            else
            {
                gray.CopyTo(blur);
            }

            Mat binary = new Mat();
            if (p.UseAdaptiveThreshold)
            {
                Cv2.AdaptiveThreshold(blur, binary, 255, AdaptiveThresholdTypes.GaussianC, ThresholdTypes.Binary, Math.Max(3, kernel), 5);
            }
            else
            {
                Cv2.Threshold(blur, binary, Clamp(p.Threshold, 0, 255), 255,
                    p.InvertBinary ? ThresholdTypes.BinaryInv : ThresholdTypes.Binary);
            }

            blur.Dispose();
            return binary;
        }

        /// <summary>按节点参数（阈值 / 反相 / 滤波核）二值化。</summary>
        private static Mat BuildBinary(Mat gray, int threshold, bool invert, int blurKernel)
        {
            int kernel = MakeOdd(Math.Max(1, blurKernel));
            Mat blur = new Mat();
            if (kernel > 1)
            {
                Cv2.GaussianBlur(gray, blur, new Size(kernel, kernel), 0);
            }
            else
            {
                gray.CopyTo(blur);
            }

            Mat binary = new Mat();
            Cv2.Threshold(blur, binary, Clamp(threshold, 0, 255), 255,
                invert ? ThresholdTypes.BinaryInv : ThresholdTypes.Binary);
            blur.Dispose();
            return binary;
        }

        private static Point[] FindLargestContour(Mat binary, AlgorithmParameter p)
        {
            return FindLargestContour(binary, p.MinContourArea);
        }

        private static Point[] FindLargestContour(Mat binary, double minArea)
        {
            Point[][] contours;
            HierarchyIndex[] hierarchy;
            Cv2.FindContours(binary, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

            Point[] largest = null;
            double largestArea = 0;
            foreach (Point[] contour in contours)
            {
                double area = Cv2.ContourArea(contour);
                if (area < Math.Max(0, minArea))
                {
                    continue;
                }

                if (area > largestArea)
                {
                    largestArea = area;
                    largest = contour;
                }
            }

            return largest;
        }

        /// <summary>在图像左下角绘制半透明结果条（只支持 ASCII 文本）。</summary>
        private static void DrawBanner(Mat canvas, string text, Scalar color)
        {
            int baseline;
            Size textSize = Cv2.GetTextSize(text, HersheyFonts.HersheySimplex, 0.6, 1, out baseline);
            int width = Math.Min(textSize.Width + 16, canvas.Width - 12);
            Rect box = new Rect(6, Math.Max(4, canvas.Height - textSize.Height - 16), Math.Max(40, width), textSize.Height + 10);

            using (Mat overlay = canvas.Clone())
            {
                Cv2.Rectangle(overlay, box, color, -1);
                Cv2.AddWeighted(overlay, 0.72, canvas, 0.28, 0, canvas);
            }

            Cv2.Rectangle(canvas, box, color, 1);
            Cv2.PutText(canvas, text, new Point(box.X + 8, box.Y + box.Height - 6),
                HersheyFonts.HersheySimplex, 0.6, new Scalar(255, 255, 255), 1, LineTypes.AntiAlias);
        }

        private static Rect ResolveRoi(RoiRegion roi, int width, int height)
        {
            if (roi == null || roi.Width <= 0 || roi.Height <= 0)
            {
                return new Rect(0, 0, width, height);
            }

            int x = Clamp(roi.X, 0, Math.Max(0, width - 1));
            int y = Clamp(roi.Y, 0, Math.Max(0, height - 1));
            int w = Math.Min(roi.Width, width - x);
            int h = Math.Min(roi.Height, height - y);
            if (w <= 1 || h <= 1)
            {
                return new Rect(0, 0, width, height);
            }

            return new Rect(x, y, w, h);
        }

        private static int MakeOdd(int value)
        {
            int v = Math.Max(1, value);
            return v % 2 == 0 ? v + 1 : v;
        }

        private static int Clamp(int value, int min, int max)
        {
            return value < min ? min : (value > max ? max : value);
        }

        private static double NormalizeAngle(float angle)
        {
            double a = angle;
            while (a < 0)
            {
                a += 90;
            }

            while (a >= 90)
            {
                a -= 90;
            }

            return Math.Round(a, 1);
        }

        private static Bitmap MatToBitmap(Mat mat)
        {
            byte[] buffer;
            Cv2.ImEncode(".png", mat, out buffer);
            using (MemoryStream stream = new MemoryStream(buffer))
            using (Bitmap temp = new Bitmap(stream))
            {
                return new Bitmap(temp);
            }
        }

        #endregion
    }
}

