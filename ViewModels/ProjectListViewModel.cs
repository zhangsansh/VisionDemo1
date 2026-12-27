using System;
using System.ComponentModel;
using System.IO;
using System.Windows.Input;
using VisionDemo1.BLL;
using VisionDemo1.Common;
using VisionDemo1.Models;

namespace VisionDemo1.ViewModels
{
    /// <summary>
    /// 工程列表页 ViewModel：读取最近工程 + 工程目录下的全部工程，支持打开、删除、刷新。
    /// </summary>
    public class ProjectListViewModel : ObservableObject
    {
        private readonly IProjectService _projectService;
        private readonly IDialogService _dialog;
        private readonly ILogService _log;
        private readonly VisionSession _session;

        private ProjectListItem _selectedItem;
        private string _statusText = "双击列表中的工程可直接打开";

        public ProjectListViewModel()
        {
            _projectService = AppServices.ProjectService;
            _dialog = AppServices.DialogService;
            _log = AppServices.Log;
            _session = AppServices.Session;

            Projects = new BindingList<ProjectListItem>();

            RefreshCommand = new RelayCommand(Refresh);
            OpenCommand = new RelayCommand(OpenSelected);
            NewCommand = new RelayCommand(NewProject);
            DeleteCommand = new RelayCommand(DeleteSelected);
            OpenFolderCommand = new RelayCommand(OpenFolder);

            _session.ProjectChanged += (s, e) => OnPropertyChanged("CurrentProjectText");
            Refresh();
        }

        public BindingList<ProjectListItem> Projects { get; private set; }

        public ICommand RefreshCommand { get; private set; }

        public ICommand OpenCommand { get; private set; }

        public ICommand NewCommand { get; private set; }

        public ICommand DeleteCommand { get; private set; }

        public ICommand OpenFolderCommand { get; private set; }

        public ProjectListItem SelectedItem
        {
            get { return _selectedItem; }
            set
            {
                if (SetProperty(ref _selectedItem, value))
                {
                    OnPropertyChanged("SelectedDetail");
                }
            }
        }

        public string CurrentProjectText
        {
            get { return "当前工程：" + _session.ProjectDisplayName; }
        }

        public string SelectedDetail
        {
            get
            {
                if (_selectedItem == null)
                {
                    return "选择左侧工程查看详情";
                }

                return string.Format("名称：{0}\r\n编码：{1}\r\n修改时间：{2}\r\n路径：{3}",
                    _selectedItem.Name, _selectedItem.Code, _selectedItem.ModifyTimeText, _selectedItem.FilePath);
            }
        }

        public string StatusText
        {
            get { return _statusText; }
            set { SetProperty(ref _statusText, value); }
        }

        public void Refresh()
        {
            try
            {
                Projects.RaiseListChangedEvents = false;
                Projects.Clear();
                foreach (ProjectListItem item in _projectService.GetProjectList())
                {
                    Projects.Add(item);
                }

                Projects.RaiseListChangedEvents = true;
                Projects.ResetBindings();
                StatusText = string.Format("共 {0} 个工程，工程目录：{1}", Projects.Count, AppPaths.DefaultProjectDirectory);
            }
            catch (Exception ex)
            {
                _log.Error("刷新工程列表失败", ex);
                StatusText = "刷新失败：" + ex.Message;
            }
        }

        /// <summary>打开指定工程文件（列表双击时调用）。</summary>
        public void OpenProject(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return;
            }

            try
            {
                VisionProject project = _projectService.Load(filePath);
                _session.SetProject(project, filePath);
                _projectService.MarkRecent(filePath);
                _log.Info("打开工程：" + filePath);
                StatusText = "已打开工程：" + project.Name;
                OnPropertyChanged("CurrentProjectText");
                AppServices.Navigation.Navigate(PageKeys.ImageAnalysis);
            }
            catch (Exception ex)
            {
                _log.Error("打开工程失败：" + filePath, ex);
                _dialog.ShowError("打开工程失败：" + ex.Message);
            }
        }

        private void OpenSelected()
        {
            if (SelectedItem == null)
            {
                _dialog.ShowWarning("请先选择一个工程。");
                return;
            }

            if (!File.Exists(SelectedItem.FilePath))
            {
                _dialog.ShowError("工程文件已不存在：" + SelectedItem.FilePath);
                return;
            }

            OpenProject(SelectedItem.FilePath);
        }

        private void NewProject()
        {
            try
            {
                VisionProject project = _projectService.CreateNew(null, null);
                _session.SetProject(project, null);
                _log.Info("新建工程：" + project.Name);
                AppServices.Navigation.Navigate(PageKeys.ProjectProperty);
            }
            catch (Exception ex)
            {
                _log.Error("新建工程失败", ex);
                _dialog.ShowError("新建工程失败：" + ex.Message);
            }
        }

        private void DeleteSelected()
        {
            if (SelectedItem == null)
            {
                _dialog.ShowWarning("请先选择要删除的工程。");
                return;
            }

            string path = SelectedItem.FilePath;
            if (!_dialog.Confirm(string.Format("确定删除工程文件吗？\r\n{0}\r\n\r\n该操作会同时删除该工程的检测记录，且不可恢复。", path)))
            {
                return;
            }

            try
            {
                // 先取工程 ID，检测记录按 ID 归档
                string projectId = null;
                try
                {
                    projectId = _projectService.Load(path).Id;
                }
                catch (Exception)
                {
                    projectId = null;
                }

                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                if (!string.IsNullOrWhiteSpace(projectId))
                {
                    AppServices.RecordService.Clear(projectId);
                }

                _log.Warn("删除工程：" + path);
                StatusText = "已删除工程：" + path;
                Refresh();
            }
            catch (Exception ex)
            {
                _log.Error("删除工程失败：" + path, ex);
                _dialog.ShowError("删除工程失败：" + ex.Message);
            }
        }

        private void OpenFolder()
        {
            try
            {
                Directory.CreateDirectory(AppPaths.DefaultProjectDirectory);
                System.Diagnostics.Process.Start("explorer.exe", AppPaths.DefaultProjectDirectory);
            }
            catch (Exception ex)
            {
                _log.Error("打开工程目录失败", ex);
            }
        }
    }
}
