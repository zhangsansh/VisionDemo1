using System;
using System.ComponentModel;
using System.Windows.Input;
using VisionDemo1.BLL;
using VisionDemo1.Common;
using VisionDemo1.Models;

namespace VisionDemo1.ViewModels
{
    /// <summary>
    /// 工程属性页 ViewModel：编辑工程基本信息与 ROI 列表，并保存工程文件。
    /// </summary>
    public class ProjectPropertyViewModel : ObservableObject
    {
        private readonly IProjectService _projectService;
        private readonly IDialogService _dialog;
        private readonly ILogService _log;
        private readonly VisionSession _session;

        private string _projectName;
        private string _projectCode;
        private string _imagePath;
        private string _remark;
        private double _pixelSizeMm = 0.05;
        private RoiRegion _selectedRoi;
        private string _statusText = "修改后请点击“保存工程”";

        public ProjectPropertyViewModel()
        {
            _projectService = AppServices.ProjectService;
            _dialog = AppServices.DialogService;
            _log = AppServices.Log;
            _session = AppServices.Session;

            RoiList = new BindingList<RoiRegion>();

            SaveCommand = new RelayCommand(SaveProject);
            BrowseImageCommand = new RelayCommand(BrowseImage);
            AddRoiCommand = new RelayCommand(AddRoi);
            RemoveRoiCommand = new RelayCommand(RemoveRoi);
            ReloadCommand = new RelayCommand(LoadFromSession);

            _session.ProjectChanged += (s, e) => LoadFromSession();
            LoadFromSession();
        }

        public BindingList<RoiRegion> RoiList { get; private set; }

        public ICommand SaveCommand { get; private set; }

        public ICommand BrowseImageCommand { get; private set; }

        public ICommand AddRoiCommand { get; private set; }

        public ICommand RemoveRoiCommand { get; private set; }

        public ICommand ReloadCommand { get; private set; }

        public string ProjectName
        {
            get { return _projectName; }
            set { if (SetProperty(ref _projectName, value)) MarkDirty(); }
        }

        public string ProjectCode
        {
            get { return _projectCode; }
            set { if (SetProperty(ref _projectCode, value)) MarkDirty(); }
        }

        public string ImagePath
        {
            get { return _imagePath; }
            set { if (SetProperty(ref _imagePath, value)) MarkDirty(); }
        }

        public string Remark
        {
            get { return _remark; }
            set { if (SetProperty(ref _remark, value)) MarkDirty(); }
        }

        public double PixelSizeMm
        {
            get { return _pixelSizeMm; }
            set { if (SetProperty(ref _pixelSizeMm, value)) MarkDirty(); }
        }

        public RoiRegion SelectedRoi
        {
            get { return _selectedRoi; }
            set { SetProperty(ref _selectedRoi, value); }
        }

        public string StatusText
        {
            get { return _statusText; }
            set { SetProperty(ref _statusText, value); }
        }

        public string ProjectIdText
        {
            get { return _session.CurrentProject == null ? "-" : _session.CurrentProject.Id; }
        }

        public bool HasProject
        {
            get { return _session.CurrentProject != null; }
        }

        public void LoadFromSession()
        {
            VisionProject project = _session.CurrentProject;
            if (project == null)
            {
                ProjectName = string.Empty;
                ProjectCode = string.Empty;
                ImagePath = string.Empty;
                Remark = string.Empty;
                RoiList.Clear();
                StatusText = "当前没有打开的工程，请先在“工程列表”新建或打开工程。";
                OnPropertyChanged("HasProject", "ProjectIdText");
                return;
            }

            ProjectName = project.Name;
            ProjectCode = project.Code;
            ImagePath = project.ImagePath;
            Remark = project.Remark;
            PixelSizeMm = project.Parameter == null ? 0.05 : project.Parameter.PixelSizeMm;

            RoiList.RaiseListChangedEvents = false;
            RoiList.Clear();
            if (project.Rois != null)
            {
                foreach (RoiRegion roi in project.Rois)
                {
                    RoiList.Add(roi);
                }
            }

            RoiList.RaiseListChangedEvents = true;
            RoiList.ResetBindings();

            OnPropertyChanged("HasProject", "ProjectIdText");
            StatusText = "工程信息已加载，修改后请点击“保存工程”。";
        }

        private void MarkDirty()
        {
            _session.IsDirty = true;
        }

        private void BrowseImage()
        {
            string path = _dialog.OpenFile("选择默认检测图像", AppPaths.ImageFilter,
                System.IO.Path.GetDirectoryName(ImagePath));
            if (!string.IsNullOrWhiteSpace(path))
            {
                ImagePath = path;
            }
        }

        private void AddRoi()
        {
            RoiRegion roi = new RoiRegion
            {
                Name = "ROI-" + (RoiList.Count + 1),
                X = 100,
                Y = 100,
                Width = 300,
                Height = 200,
                Enabled = true
            };

            RoiList.Add(roi);
            SelectedRoi = roi;
            MarkDirty();
            StatusText = "已新增 ROI，可直接在表格中修改坐标与尺寸。";
        }

        private void RemoveRoi()
        {
            if (SelectedRoi == null)
            {
                _dialog.ShowWarning("请先在表格中选择要删除的 ROI。");
                return;
            }

            RoiList.Remove(SelectedRoi);
            SelectedRoi = null;
            MarkDirty();
            StatusText = "已删除 ROI。";
        }

        private void SaveProject()
        {
            VisionProject project = _session.CurrentProject;
            if (project == null)
            {
                _dialog.ShowWarning("当前没有打开的工程，无法保存。");
                return;
            }

            if (string.IsNullOrWhiteSpace(ProjectName))
            {
                _dialog.ShowWarning("工程名称不能为空。");
                return;
            }

            project.Name = ProjectName.Trim();
            project.Code = ProjectCode;
            project.ImagePath = ImagePath;
            project.Remark = Remark;
            if (project.Parameter == null)
            {
                project.Parameter = new AlgorithmParameter();
            }

            project.Parameter.PixelSizeMm = PixelSizeMm;
            project.Rois = new System.Collections.Generic.List<RoiRegion>(RoiList);

            string path = _session.CurrentProjectPath;
            if (string.IsNullOrWhiteSpace(path))
            {
                path = _dialog.SaveFile("保存视觉工程", AppPaths.ProjectFilter,
                    _projectService.GetDefaultProjectPath(project), AppPaths.DefaultProjectDirectory);
                if (string.IsNullOrWhiteSpace(path))
                {
                    return;
                }
            }

            try
            {
                _projectService.Save(project, path);
                _session.MarkSaved(path);
                _log.Info("工程属性已保存：" + path);
                StatusText = "保存成功：" + path;
                _dialog.ShowInfo("工程已保存。\r\n" + path);
            }
            catch (Exception ex)
            {
                _log.Error("保存工程属性失败", ex);
                _dialog.ShowError("保存失败：" + ex.Message);
            }
        }
    }
}
