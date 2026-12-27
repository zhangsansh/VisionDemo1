using System;
using System.Collections.Generic;

namespace VisionDemo1.Models
{
    /// <summary>
    /// 视觉工程（可保存 / 导入的工程实体，对应磁盘上的 *.vprj 文件）。
    /// </summary>
    public class VisionProject
    {
        public VisionProject()
        {
            Id = Guid.NewGuid().ToString("N");
            CreateTime = DateTime.Now;
            ModifyTime = DateTime.Now;
            Parameter = new AlgorithmParameter();
            Rois = new List<RoiRegion>();
            Job = new JobSetting();
            Flow = VisionFlow.CreateDefault();
        }

        /// <summary>工程唯一标识，检测记录按该 ID 归档。</summary>
        public string Id { get; set; }

        /// <summary>工程名称。</summary>
        public string Name { get; set; }

        /// <summary>工程编码（产线/工位编号）。</summary>
        public string Code { get; set; }

        /// <summary>默认检测图像路径。</summary>
        public string ImagePath { get; set; }

        /// <summary>备注说明。</summary>
        public string Remark { get; set; }

        public DateTime CreateTime { get; set; }

        public DateTime ModifyTime { get; set; }

        /// <summary>算法参数。</summary>
        public AlgorithmParameter Parameter { get; set; }

        /// <summary>ROI 列表。</summary>
        public List<RoiRegion> Rois { get; set; }

        /// <summary>可视化视觉流程（节点 + 连线），随工程一起保存 / 导入。</summary>
        public VisionFlow Flow { get; set; }

        /// <summary>Job 级配置（名称 / 运行模式 / 是否自动写检测记录），随工程保存。</summary>
        public JobSetting Job { get; set; }

        /// <summary>深拷贝，编辑页在“取消/未保存”时可回滚。</summary>
        public VisionProject Clone()
        {
            VisionProject copy = new VisionProject();
            copy.Id = Id;
            copy.Name = Name;
            copy.Code = Code;
            copy.ImagePath = ImagePath;
            copy.Remark = Remark;
            copy.CreateTime = CreateTime;
            copy.ModifyTime = ModifyTime;
            copy.Parameter = Parameter == null ? new AlgorithmParameter() : Parameter.Clone();
            copy.Job = Job == null ? new JobSetting() : Job.Clone();
            copy.Flow = Flow == null ? new VisionFlow() : Flow.Clone();
            copy.Rois = new List<RoiRegion>();
            if (Rois != null)
            {
                foreach (RoiRegion roi in Rois)
                {
                    copy.Rois.Add(roi.Clone());
                }
            }

            return copy;
        }

        /// <summary>取第一个启用的 ROI，没有则返回 null（表示全图分析）。</summary>
        public RoiRegion GetActiveRoi()
        {
            if (Rois == null)
            {
                return null;
            }

            foreach (RoiRegion roi in Rois)
            {
                if (roi.Enabled && roi.Width > 0 && roi.Height > 0)
                {
                    return roi;
                }
            }

            return null;
        }
    }
}
