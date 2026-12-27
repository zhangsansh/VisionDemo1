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
    /// <summary>视觉分析服务契约。</summary>
    public interface IVisionAnalysisService
    {
        AnalysisResult Analyze(string imagePath, AlgorithmParameter parameter, RoiRegion roi);

        Bitmap LoadBitmap(string imagePath);

        void SaveBitmap(Bitmap bitmap, string filePath);
    }

    /// <summary>
    /// 视觉分析业务：基于 OpenCvSharp 完成 预处理 → 二值化 → 边缘 → 轮廓 → 尺寸测量，
    /// 并输出 灰度直方图、投影曲线、可视化标注图。视图层不接触任何 OpenCV 类型。
    /// </summary>
    public class VisionAnalysisService : IVisionAnalysisService
    {
        private const int MaxProfilePoints = 600;

        public AnalysisResult Analyze(string imagePath, AlgorithmParameter parameter, RoiRegion roi)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                throw new ArgumentException("未指定待分析图像。", "imagePath");
            }

            if (!File.Exists(imagePath))
            {
                throw new FileNotFoundException("图像文件不存在：" + imagePath, imagePath);
            }

            AlgorithmParameter p = parameter == null ? new AlgorithmParameter() : parameter;
            Stopwatch watch = Stopwatch.StartNew();

            using (Mat raw = Cv2.ImRead(imagePath, ImreadModes.Unchanged))
            {
                if (raw.Empty())
                {
                    throw new InvalidOperationException("图像解码失败，请确认文件格式：" + Path.GetFileName(imagePath));
                }

                using (Mat bgr = ToBgr(raw))
                using (Mat gray = ToGray(raw, bgr))
                {
                    Rect roiRect = ResolveRoi(roi, gray.Width, gray.Height);
                    using (Mat grayRoi = roiRect.Width == gray.Width && roiRect.Height == gray.Height ? gray.Clone() : new Mat(gray, roiRect).Clone())
                    using (Mat bgrRoi = new Mat(bgr, roiRect).Clone())
                    {
                        AnalysisResult result = AnalyzeCore(bgrRoi, grayRoi, p, roiRect);
                        result.ImagePath = imagePath;
                        result.AnalysisTime = DateTime.Now;

                        watch.Stop();
                        result.Metrics.ElapsedMs = watch.ElapsedMilliseconds;
                        result.Metrics.Score = CalculateScore(result.Metrics);
                        result.Metrics.IsOk = result.Metrics.Score >= p.ScoreThreshold;
                        result.Message = result.Metrics.IsOk
                            ? string.Format("分析完成，评分 {0:F1}（≥{1:F0} 判定 OK）", result.Metrics.Score, p.ScoreThreshold)
                            : string.Format("分析完成，评分 {0:F1} 低于阈值 {1:F0}，判定 NG", result.Metrics.Score, p.ScoreThreshold);

                        // 原始（ROI 裁剪后）图像 + 标注后的处理图
                        result.SourceImage = MatToBitmap(bgrRoi);
                        result.ProcessedImage = DrawResultImage(bgrRoi, result, p);
                        return result;
                    }
                }
            }
        }

        public Bitmap LoadBitmap(string imagePath)
        {
            if (!File.Exists(imagePath))
            {
                throw new FileNotFoundException("图像文件不存在：" + imagePath, imagePath);
            }

            using (Mat mat = Cv2.ImRead(imagePath, ImreadModes.Color))
            {
                if (mat.Empty())
                {
                    throw new InvalidOperationException("图像解码失败：" + Path.GetFileName(imagePath));
                }

                return MatToBitmap(mat);
            }
        }

        public void SaveBitmap(Bitmap bitmap, string filePath)
        {
            if (bitmap == null)
            {
                throw new ArgumentNullException("bitmap");
            }

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("未指定保存路径。", "filePath");
            }

            using (Mat mat = BitmapToMat(bitmap))
            {
                if (!Cv2.ImWrite(filePath, mat))
                {
                    throw new IOException("图像写入失败：" + filePath);
                }
            }
        }

        #region 核心分析流程

        private AnalysisResult AnalyzeCore(Mat bgrRoi, Mat grayRoi, AlgorithmParameter p, Rect roiRect)
        {
            AnalysisResult result = new AnalysisResult { Metrics = new VisionMetrics() };
            VisionMetrics metrics = result.Metrics;

            int kernel = MakeOdd(p.BlurKernel);

            using (Mat blur = new Mat())
            using (Mat binary = new Mat())
            using (Mat edges = new Mat())
            {
                // 1) 高斯滤波：抑制工业现场常见的高频噪声
                if (kernel > 1)
                {
                    Cv2.GaussianBlur(grayRoi, blur, new Size(kernel, kernel), 0);
                }
                else
                {
                    grayRoi.CopyTo(blur);
                }

                // 2) 二值化：固定阈值 / 自适应阈值
                if (p.UseAdaptiveThreshold)
                {
                    Cv2.AdaptiveThreshold(blur, binary, 255, AdaptiveThresholdTypes.GaussianC, ThresholdTypes.Binary, Math.Max(3, kernel), 5);
                }
                else
                {
                    Cv2.Threshold(blur, binary, Clamp(p.Threshold, 0, 255), 255,
                        p.InvertBinary ? ThresholdTypes.BinaryInv : ThresholdTypes.Binary);
                }

                // 3) 边缘检测：Canny，参数随工程配置
                Cv2.Canny(blur, edges, Clamp(p.EdgeLow, 1, 255), Clamp(p.EdgeHigh, 2, 255));

                // 4) 灰度统计
                Scalar mean;
                Scalar stddev;
                Cv2.MeanStdDev(grayRoi, out mean, out stddev);
                double minGray;
                double maxGray;
                Point minLoc;
                Point maxLoc;
                Cv2.MinMaxLoc(grayRoi, out minGray, out maxGray, out minLoc, out maxLoc);

                metrics.Mean = Math.Round(mean.Val0, 2);
                metrics.StdDev = Math.Round(stddev.Val0, 2);
                metrics.MinGray = minGray;
                metrics.MaxGray = maxGray;
                metrics.RoiX = roiRect.X;
                metrics.RoiY = roiRect.Y;
                metrics.RoiWidth = roiRect.Width;
                metrics.RoiHeight = roiRect.Height;

                int edgeCount = Cv2.CountNonZero(edges);
                metrics.EdgeDensity = Math.Round(edgeCount * 100.0 / Math.Max(1, edges.Rows * edges.Cols), 3);

                double pixelSize = p.PixelSizeMm <= 0 ? 1.0 : p.PixelSizeMm;
                CollectContours(edges, p, pixelSize, metrics);
                result.Histogram = BuildHistogram(grayRoi);
                result.ColumnProfile = BuildProfile(grayRoi, true);
                result.RowProfile = BuildProfile(grayRoi, false);
            }

            return result;
        }

        /// <summary>轮廓统计：数量、最大轮廓面积/最小外接矩形/周长/圆度/质心。</summary>
        private void CollectContours(Mat edges, AlgorithmParameter p, double pixelSize, VisionMetrics metrics)
        {
            Point[][] contours;
            HierarchyIndex[] hierarchy;
            Cv2.FindContours(edges, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

            int validCount = 0;
            double largestArea = 0;
            double largestPerimeter = 0;
            Point[] largest = null;

            foreach (Point[] contour in contours)
            {
                double area = Cv2.ContourArea(contour);
                if (area < Math.Max(0, p.MinContourArea))
                {
                    continue;
                }

                validCount++;
                if (area > largestArea)
                {
                    largestArea = area;
                    largest = contour;
                }
            }

            metrics.ContourCount = validCount;
            if (largest == null)
            {
                return;
            }

            largestPerimeter = Cv2.ArcLength(largest, true);
            RotatedRect box = Cv2.MinAreaRect(largest);
            Moments moments = Cv2.Moments(largest);

            metrics.LargestAreaMm2 = Math.Round(largestArea * pixelSize * pixelSize, 3);
            metrics.RectWidthMm = Math.Round(box.Size.Width * pixelSize, 3);
            metrics.RectHeightMm = Math.Round(box.Size.Height * pixelSize, 3);
            metrics.PerimeterMm = Math.Round(largestPerimeter * pixelSize, 3);
            metrics.Circularity = largestPerimeter <= 0
                ? 0
                : Math.Round(4 * Math.PI * largestArea / (largestPerimeter * largestPerimeter), 3);

            if (moments.M00 > 0)
            {
                metrics.CentroidX = Math.Round(moments.M10 / moments.M00, 2);
                metrics.CentroidY = Math.Round(moments.M01 / moments.M00, 2);
            }
        }

        /// <summary>灰度直方图（256 bin）。</summary>
        private int[] BuildHistogram(Mat gray)
        {
            using (Mat hist = new Mat())
            {
                Cv2.CalcHist(new Mat[] { gray }, new int[] { 0 }, new Mat(), hist, 1, new int[] { 256 }, new Rangef[] { new Rangef(0, 256) });
                int[] bins = new int[256];
                for (int i = 0; i < 256 && i < hist.Rows; i++)
                {
                    bins[i] = (int)Math.Round(hist.At<float>(i, 0));
                }

                return bins;
            }
        }

        /// <summary>灰度投影曲线：byColumn=true 时输出逐列均值（行方向压缩）。</summary>
        private double[] BuildProfile(Mat gray, bool byColumn)
        {
            using (Mat reduced = new Mat())
            {
                Cv2.Reduce(gray, reduced, byColumn ? ReduceDimension.Row : ReduceDimension.Column, ReduceTypes.Avg, MatType.CV_64F);
                int length = byColumn ? reduced.Cols : reduced.Rows;
                double[] raw = new double[length];
                for (int i = 0; i < length; i++)
                {
                    raw[i] = byColumn ? reduced.At<double>(0, i) : reduced.At<double>(i, 0);
                }

                return Downsample(raw, MaxProfilePoints);
            }
        }

        #endregion

        #region 可视化

        /// <summary>在图像上绘制 ROI、轮廓、最小外接矩形与指标文字（OpenCV 仅支持 ASCII 文字）。</summary>
        private Bitmap DrawResultImage(Mat bgrRoi, AnalysisResult result, AlgorithmParameter p)
        {
            using (Mat canvas = bgrRoi.Clone())
            using (Mat gray = new Mat())
            {
                Cv2.CvtColor(canvas, gray, ColorConversionCodes.BGR2GRAY);
                using (Mat edges = new Mat())
                {
                    Cv2.Canny(gray, edges, Clamp(p.EdgeLow, 1, 255), Clamp(p.EdgeHigh, 2, 255));
                    Point[][] contours;
                    HierarchyIndex[] hierarchy;
                    Cv2.FindContours(edges, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

                    List<Point[]> valid = new List<Point[]>();
                    Point[] largest = null;
                    double largestArea = 0;
                    foreach (Point[] contour in contours)
                    {
                        double area = Cv2.ContourArea(contour);
                        if (area < Math.Max(0, p.MinContourArea))
                        {
                            continue;
                        }

                        valid.Add(contour);
                        if (area > largestArea)
                        {
                            largestArea = area;
                            largest = contour;
                        }
                    }

                    Cv2.DrawContours(canvas, valid.ToArray(), -1, new Scalar(0, 255, 0), 2);

                    if (largest != null)
                    {
                        RotatedRect box = Cv2.MinAreaRect(largest);
                        Point2f[] corners = box.Points();
                        for (int i = 0; i < corners.Length; i++)
                        {
                            Point a = new Point((int)corners[i].X, (int)corners[i].Y);
                            Point b = new Point((int)corners[(i + 1) % corners.Length].X, (int)corners[(i + 1) % corners.Length].Y);
                            Cv2.Line(canvas, a, b, new Scalar(0, 215, 255), 2);
                        }

                        Cv2.DrawMarker(canvas, new Point((int)box.Center.X, (int)box.Center.Y), new Scalar(0, 0, 255), MarkerTypes.Cross, 18, 2);
                    }

                    VisionMetrics m = result.Metrics;
                    string[] lines =
                    {
                        string.Format("Mean {0:F1}  Std {1:F1}", m.Mean, m.StdDev),
                        string.Format("Edges {0:F2}%  Blobs {1}", m.EdgeDensity, m.ContourCount),
                        string.Format("W {0:F2}mm  H {1:F2}mm", m.RectWidthMm, m.RectHeightMm),
                        string.Format("Area {0:F2}mm2  Score {1:F1} {2}", m.LargestAreaMm2, m.Score, m.IsOk ? "OK" : "NG")
                    };

                    int y = 24;
                    foreach (string line in lines)
                    {
                        Cv2.PutText(canvas, line, new Point(10, y), HersheyFonts.HersheySimplex, 0.55,
                            new Scalar(0, 0, 0), 3, LineTypes.AntiAlias);
                        Cv2.PutText(canvas, line, new Point(10, y), HersheyFonts.HersheySimplex, 0.55,
                            m.IsOk ? new Scalar(0, 255, 0) : new Scalar(0, 0, 255), 1, LineTypes.AntiAlias);
                        y += 22;
                    }

                    // 分析区域边框：便于在结果图上确认实际参与运算的范围
                    Cv2.Rectangle(canvas, new Rect(0, 0, canvas.Width - 1, canvas.Height - 1), new Scalar(255, 128, 0), 2);
                }

                return MatToBitmap(canvas);
            }
        }

        #endregion

        #region 工具方法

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

        private static Mat ToGray(Mat raw, Mat bgr)
        {
            if (raw.Channels() == 1)
            {
                return raw.Clone();
            }

            Mat gray = new Mat();
            Cv2.CvtColor(bgr, gray, ColorConversionCodes.BGR2GRAY);
            return gray;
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

        private static double[] Downsample(double[] data, int maxPoints)
        {
            if (data == null || data.Length == 0)
            {
                return new double[0];
            }

            if (data.Length <= maxPoints)
            {
                return data;
            }

            double[] output = new double[maxPoints];
            double step = data.Length / (double)maxPoints;
            for (int i = 0; i < maxPoints; i++)
            {
                int start = (int)Math.Floor(i * step);
                int end = Math.Min(data.Length, (int)Math.Floor((i + 1) * step));
                if (end <= start)
                {
                    end = Math.Min(data.Length, start + 1);
                }

                double sum = 0;
                for (int j = start; j < end; j++)
                {
                    sum += data[j];
                }

                output[i] = sum / Math.Max(1, end - start);
            }

            return output;
        }

        /// <summary>
        /// 演示用启发式评分：对比度 55 分 + 边缘丰富度 35 分 + 曝光合理度 10 分。
        /// 实际项目可替换为模板匹配得分、缺陷面积占比等工艺指标。
        /// </summary>
        private static double CalculateScore(VisionMetrics m)
        {
            double contrast = Math.Min(1.0, m.StdDev / 60.0) * 55.0;
            double edge = Math.Min(1.0, m.EdgeDensity / 8.0) * 35.0;
            double exposure = (1.0 - Math.Abs(m.Mean - 128.0) / 128.0) * 10.0;
            double score = contrast + edge + Math.Max(0, exposure);
            return Math.Round(Math.Max(0, Math.Min(100, score)), 1);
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

        private static Mat BitmapToMat(Bitmap bitmap)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                stream.Position = 0;
                Mat mat = Mat.FromStream(stream, ImreadModes.Color);
                if (mat.Empty())
                {
                    mat.Dispose();
                    throw new InvalidOperationException("位图转换为 Mat 失败。");
                }

                return mat;
            }
        }

        #endregion
    }
}
