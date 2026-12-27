namespace VisionDemo1.Models
{
    /// <summary>
    /// 感兴趣区域（ROI）。工程可以保存多个 ROI，分析时只针对启用的 ROI 计算指标。
    /// </summary>
    public class RoiRegion
    {
        public RoiRegion()
        {
            Enabled = true;
        }

        public string Name { get; set; }

        public int X { get; set; }

        public int Y { get; set; }

        public int Width { get; set; }

        public int Height { get; set; }

        public bool Enabled { get; set; }

        public RoiRegion Clone()
        {
            return (RoiRegion)MemberwiseClone();
        }

        public override string ToString()
        {
            return string.Format("{0}  [{1},{2} {3}×{4}]", Name, X, Y, Width, Height);
        }
    }
}
