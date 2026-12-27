using System;
using VisionDemo1.Models;

namespace VisionDemo1.Common
{
    /// <summary>
    /// 会话状态：当前工程、当前图像、最近一次分析结果。
    /// 各页面 ViewModel 共享同一份会话，避免页面之间互相引用（多级页面解耦）。
    /// </summary>
    public class VisionSession : ObservableObject
    {
        private VisionProject _currentProject;
        private string _currentProjectPath;
        private string _currentImagePath;
        private AnalysisResult _lastResult;
        private bool _isDirty;

        /// <summary>工程切换（新建/打开/导入）后触发。</summary>
        public event EventHandler ProjectChanged;

        /// <summary>分析完成后触发（携带最新结果）。</summary>
        public event EventHandler AnalysisCompleted;

        public VisionProject CurrentProject
        {
            get { return _currentProject; }
            private set { SetProperty(ref _currentProject, value); }
        }

        public string CurrentProjectPath
        {
            get { return _currentProjectPath; }
            private set { SetProperty(ref _currentProjectPath, value); }
        }

        public string CurrentImagePath
        {
            get { return _currentImagePath; }
            set { SetProperty(ref _currentImagePath, value); }
        }

        public AnalysisResult LastResult
        {
            get { return _lastResult; }
            private set { SetProperty(ref _lastResult, value); }
        }

        /// <summary>当前工程是否有未保存的修改。</summary>
        public bool IsDirty
        {
            get { return _isDirty; }
            set { SetProperty(ref _isDirty, value); }
        }

        public bool HasProject
        {
            get { return _currentProject != null; }
        }

        public void SetProject(VisionProject project, string filePath)
        {
            CurrentProject = project;
            CurrentProjectPath = filePath;
            IsDirty = false;

            // 释放上一轮分析产生的位图，避免 GDI 句柄泄漏
            AnalysisResult old = LastResult;
            LastResult = null;
            if (old != null)
            {
                old.Dispose();
            }

            OnPropertyChanged("HasProject");
            OnPropertyChanged("ProjectDisplayName");

            EventHandler handler = ProjectChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        public string ProjectDisplayName
        {
            get
            {
                if (_currentProject == null)
                {
                    return "未打开工程";
                }

                if (string.IsNullOrWhiteSpace(_currentProjectPath))
                {
                    return _currentProject.Name + "（未保存）";
                }

                return string.Format("{0}（{1}）", _currentProject.Name, _currentProject.Code);
            }
        }

        /// <summary>保存成功后更新路径与脏标记，不清除当前分析结果。</summary>
        public void MarkSaved(string filePath)
        {
            CurrentProjectPath = filePath;
            IsDirty = false;
            NotifyProjectInfoChanged();
        }

        /// <summary>工程信息（名称/编码/参数）被修改后通知界面刷新。</summary>
        public void NotifyProjectInfoChanged()
        {
            OnPropertyChanged("ProjectDisplayName");
            OnPropertyChanged("CurrentProject");
            OnPropertyChanged("IsDirty");
        }

        public void SetResult(AnalysisResult result)
        {            AnalysisResult old = LastResult;
            LastResult = result;
            CurrentImagePath = result == null ? CurrentImagePath : result.ImagePath;

            if (old != null && !ReferenceEquals(old, result))
            {
                old.Dispose();
            }

            EventHandler handler = AnalysisCompleted;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}
