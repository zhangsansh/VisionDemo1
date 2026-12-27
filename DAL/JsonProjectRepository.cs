using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using VisionDemo1.Common;
using VisionDemo1.Models;

namespace VisionDemo1.DAL
{
    /// <summary>
    /// 基于 JSON 文本的工程文件仓储。工程文件为自描述格式（*.vprj），
    /// 便于人工查看、版本管理以及“导入/导出一个文件即可迁移”。
    /// </summary>
    public class JsonProjectRepository : IProjectRepository
    {
        internal static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            DateFormatHandling = DateFormatHandling.IsoDateFormat,
            DateTimeZoneHandling = DateTimeZoneHandling.Local,
            NullValueHandling = NullValueHandling.Ignore,
            ObjectCreationHandling = ObjectCreationHandling.Replace,
            // 枚举按名称序列化（流程节点类型在 *.vprj 中可读）
            Converters = { new StringEnumConverter() }
        };

        public VisionProject Load(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("工程文件路径为空。", "filePath");
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("工程文件不存在：" + filePath, filePath);
            }

            string content = File.ReadAllText(filePath, Encoding.UTF8);
            VisionProject project;
            try
            {
                project = JsonConvert.DeserializeObject<VisionProject>(content, SerializerSettings);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("工程文件格式不正确，无法解析：" + Path.GetFileName(filePath), ex);
            }

            if (project == null)
            {
                throw new InvalidDataException("工程文件内容为空：" + Path.GetFileName(filePath));
            }

            if (project.Parameter == null)
            {
                project.Parameter = new AlgorithmParameter();
            }

            if (project.Job == null)
            {
                project.Job = new JobSetting();
            }

            if (project.Rois == null)
            {
                project.Rois = new List<RoiRegion>();
            }

            // 旧版工程文件没有流程字段：补齐默认流程，保证流程页可用
            if (project.Flow == null)
            {
                project.Flow = VisionFlow.CreateDefault();
            }
            else
            {
                if (project.Flow.Nodes == null)
                {
                    project.Flow.Nodes = new List<FlowNode>();
                }

                if (project.Flow.Links == null)
                {
                    project.Flow.Links = new List<FlowLink>();
                }

                // 旧工程：补工具组、给节点补 GroupId、给结果判定节点补默认规则
                project.Flow.NormalizeGroups();
            }

            if (string.IsNullOrWhiteSpace(project.Id))
            {
                project.Id = Guid.NewGuid().ToString("N");
            }

            return project;
        }

        public void Save(VisionProject project, string filePath)
        {
            if (project == null)
            {
                throw new ArgumentNullException("project");
            }

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("工程文件路径为空。", "filePath");
            }

            string directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            project.ModifyTime = DateTime.Now;
            string json = JsonConvert.SerializeObject(project, SerializerSettings);

            // 先写临时文件再替换，避免写入中断导致工程文件损坏
            string tempFile = filePath + ".tmp";
            File.WriteAllText(tempFile, json, new UTF8Encoding(true));
            if (File.Exists(filePath))
            {
                File.Replace(tempFile, filePath, null);
            }
            else
            {
                File.Move(tempFile, filePath);
            }
        }

        public bool Exists(string filePath)
        {
            return !string.IsNullOrWhiteSpace(filePath) && File.Exists(filePath);
        }

        public IEnumerable<string> ListProjectFiles(string directory)
        {
            if (string.IsNullOrWhiteSpace(directory) || !Directory.Exists(directory))
            {
                return new string[0];
            }

            string[] files = Directory.GetFiles(directory, "*" + AppPaths.ProjectExtension, SearchOption.TopDirectoryOnly);
            Array.Sort(files, StringComparer.OrdinalIgnoreCase);
            return files;
        }
    }
}
