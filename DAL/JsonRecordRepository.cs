using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using VisionDemo1.Common;
using VisionDemo1.Models;

namespace VisionDemo1.DAL
{
    /// <summary>
    /// 检测记录仓储：每个工程一个 JSON 文件，避免引入额外数据库依赖，
    /// 同时满足“按工程归档、可导出、可清空”的持久化需求。
    /// </summary>
    public class JsonRecordRepository : IRecordRepository
    {
        private readonly string _recordDirectory;
        private readonly object _sync = new object();

        public JsonRecordRepository()
            : this(AppPaths.RecordDirectory)
        {
        }

        public JsonRecordRepository(string recordDirectory)
        {
            _recordDirectory = recordDirectory;
            Directory.CreateDirectory(_recordDirectory);
        }

        public string GetStorePath(string projectId)
        {
            string name = AppPaths.ToSafeFileName(string.IsNullOrWhiteSpace(projectId) ? "default" : projectId);
            return Path.Combine(_recordDirectory, name + ".record.json");
        }

        public IList<AnalysisRecord> Load(string projectId)
        {
            lock (_sync)
            {
                return LoadCore(projectId);
            }
        }

        private List<AnalysisRecord> LoadCore(string projectId)
        {
            string file = GetStorePath(projectId);
            if (!File.Exists(file))
            {
                return new List<AnalysisRecord>();
            }

            try
            {
                string content = File.ReadAllText(file, Encoding.UTF8);
                List<AnalysisRecord> records = JsonConvert.DeserializeObject<List<AnalysisRecord>>(content, JsonProjectRepository.SerializerSettings);
                return records ?? new List<AnalysisRecord>();
            }
            catch (Exception)
            {
                // 记录文件损坏时不阻塞业务，返回空集合并保留原文件
                return new List<AnalysisRecord>();
            }
        }

        public void Append(AnalysisRecord record)
        {
            if (record == null)
            {
                throw new ArgumentNullException("record");
            }

            if (string.IsNullOrWhiteSpace(record.ProjectId))
            {
                throw new ArgumentException("检测记录缺少工程 ID，无法归档。", "record");
            }

            lock (_sync)
            {
                List<AnalysisRecord> records = LoadCore(record.ProjectId);
                records.Add(record);

                // 保留最近 5000 条，避免文件无限增长
                if (records.Count > 5000)
                {
                    records.RemoveRange(0, records.Count - 5000);
                }

                WriteCore(record.ProjectId, records);
            }
        }

        public void SaveAll(string projectId, IEnumerable<AnalysisRecord> records)
        {
            lock (_sync)
            {
                WriteCore(projectId, new List<AnalysisRecord>(records ?? new AnalysisRecord[0]));
            }
        }

        public void Clear(string projectId)
        {
            lock (_sync)
            {
                string file = GetStorePath(projectId);
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }
        }

        private void WriteCore(string projectId, List<AnalysisRecord> records)
        {
            string file = GetStorePath(projectId);
            string temp = file + ".tmp";
            File.WriteAllText(temp, JsonConvert.SerializeObject(records, JsonProjectRepository.SerializerSettings), new UTF8Encoding(true));
            if (File.Exists(file))
            {
                File.Replace(temp, file, null);
            }
            else
            {
                File.Move(temp, file);
            }
        }
    }
}
