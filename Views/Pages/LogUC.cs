using System;
using System.Drawing;
using System.Windows.Forms;
using VisionDemo1.Models;
using VisionDemo1.ViewModels;

namespace VisionDemo1.Views.Pages
{
    /// <summary>“数据管理 / 运行日志”页面。</summary>
    public partial class LogUC : UserControl
    {
        private readonly LogViewModel _vm;

        public LogUC()
        {
            InitializeComponent();

            _vm = new LogViewModel();
            btnClear.Click += (s, e) => _vm.ClearCommand.Execute(null);
            btnOpenFolder.Click += (s, e) => _vm.OpenFolderCommand.Execute(null);
            lblDir.Text = _vm.LogDirectoryText;
            lblStatus.Text = _vm.StatusText;

            _vm.Entries.ListChanged += (s, e) =>
            {
                if (e.ListChangedType == System.ComponentModel.ListChangedType.ItemAdded)
                {
                    ListViewItem row = new ListViewItem(_vm.Entries[e.NewIndex].TimeText);
                    row.SubItems.Add(_vm.Entries[e.NewIndex].LevelText);
                    row.SubItems.Add(_vm.Entries[e.NewIndex].Message);
                    row.ForeColor = GetColor(_vm.Entries[e.NewIndex].Level);
                    lvLogs.Items.Add(row);
                    if (lvLogs.Items.Count > 800)
                    {
                        lvLogs.Items.RemoveAt(0);
                    }

                    row.EnsureVisible();
                }
                else if (e.ListChangedType == System.ComponentModel.ListChangedType.Reset)
                {
                    ReloadAll();
                }
            };

            _vm.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == "StatusText")
                {
                    lblStatus.Text = _vm.StatusText;
                }
            };

            ReloadAll();
        }

        private void ReloadAll()
        {
            lvLogs.BeginUpdate();
            try
            {
                lvLogs.Items.Clear();
                foreach (LogEntry entry in _vm.Entries)
                {
                    ListViewItem row = new ListViewItem(entry.TimeText);
                    row.SubItems.Add(entry.LevelText);
                    row.SubItems.Add(entry.Message);
                    row.ForeColor = GetColor(entry.Level);
                    lvLogs.Items.Add(row);
                }
            }
            finally
            {
                lvLogs.EndUpdate();
            }
        }

        private static Color GetColor(LogLevel level)
        {
            switch (level)
            {
                case LogLevel.Error:
                    return Color.Firebrick;
                case LogLevel.Warn:
                    return Color.DarkOrange;
                default:
                    return Color.FromArgb(45, 45, 45);
            }
        }
    }
}
