namespace VisionDemo1.ViewModels
{
    /// <summary>指标网格的展示行（视图只负责显示，不参与计算）。</summary>
    public class MetricItem
    {
        public MetricItem(string name, string value, string unit, string remark)
        {
            Name = name;
            Value = value;
            Unit = unit;
            Remark = remark;
        }

        public string Name { get; set; }

        public string Value { get; set; }

        public string Unit { get; set; }

        public string Remark { get; set; }
    }
}
