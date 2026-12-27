namespace VisionDemo1.Models
{
    /// <summary>
    /// 视觉算法参数（工程级配置，随工程文件持久化）。
    /// </summary>
    public class AlgorithmParameter
    {
        /// <summary>高斯滤波核尺寸（内部会自动修正为奇数，1 表示不滤波）。</summary>
        public int BlurKernel { get; set; }

        /// <summary>固定阈值（0-255）。</summary>
        public int Threshold { get; set; }

        /// <summary>是否使用自适应阈值。</summary>
        public bool UseAdaptiveThreshold { get; set; }

        /// <summary>二值化是否反相。</summary>
        public bool InvertBinary { get; set; }

        /// <summary>Canny 低阈值。</summary>
        public int EdgeLow { get; set; }

        /// <summary>Canny 高阈值。</summary>
        public int EdgeHigh { get; set; }

        /// <summary>轮廓最小面积（像素²），用于过滤噪点。</summary>
        public double MinContourArea { get; set; }

        /// <summary>像素当量（mm/px），用于把像素尺寸换算成物理尺寸。</summary>
        public double PixelSizeMm { get; set; }

        /// <summary>判定合格的评分阈值（0-100）。</summary>
        public double ScoreThreshold { get; set; }

        public AlgorithmParameter()
        {
            BlurKernel = 5;
            Threshold = 128;
            UseAdaptiveThreshold = false;
            InvertBinary = false;
            EdgeLow = 50;
            EdgeHigh = 150;
            MinContourArea = 120;
            PixelSizeMm = 0.05;
            ScoreThreshold = 60;
        }

        public AlgorithmParameter Clone()
        {
            return (AlgorithmParameter)MemberwiseClone();
        }
    }
}
