using System;
using System.Drawing;
using System.Windows.Forms;
using VisionDemo1.Models;
using VisionDemo1.ViewModels;
using VisionDemo1.Views.Controls;

namespace VisionDemo1.Views.Pages
{
    /// <summary>
    /// “视觉分析 / 视觉流程设计”页面：左侧功能节点工具箱（拖拽），中间流程画布（拖拽 + 连线），
    /// 右侧流程输出图像与执行明细。所有交互只改 Model，算法由 BLL 完成。
    /// </summary>
    public partial class FlowDesignUC : UserControl
    {
        private readonly FlowDesignViewModel _vm;
        private int _dragIndex = -1;
        private Point _dragStart;

        public FlowDesignUC()
        {
            InitializeComponent();

            _vm = new FlowDesignViewModel();
            BuildPalette();
            BindCommands();
            BindData();
        }

        /// <summary>供自动化测试（--uitest）或外部宿主驱动：走与“执行流程”按钮相同的 MVVM 命令链路。</summary>
        public string RunFlowFromHost()
        {
            _vm.ExecuteCommand.Execute(null);
            Application.DoEvents();
            return _vm.StatusText;
        }

        private void BuildPalette()
        {
            foreach (FlowNodeType type in FlowCatalog.AllTypes)
            {
                lstPalette.Items.Add(type);
            }
        }

        private void BindCommands()
        {
            btnRun.Click += (s, e) => _vm.ExecuteCommand.Execute(null);
            btnSave.Click += (s, e) => _vm.SaveCommand.Execute(null);
            btnDemo.Click += (s, e) => _vm.ResetDemoCommand.Execute(null);
            btnClear.Click += (s, e) => _vm.ClearCommand.Execute(null);

            lstPalette.DrawItem += OnPaletteDrawItem;
            lstPalette.MouseDown += (s, e) =>
            {
                _dragIndex = lstPalette.IndexFromPoint(e.Location);
                _dragStart = e.Location;
            };
            lstPalette.MouseMove += OnPaletteMouseMove;
            lstPalette.DoubleClick += (s, e) => AddNodeFromPalette();

            flowCanvas.FlowChanged += (s, e) =>
            {
                _vm.NotifyFlowChanged();
                lblSummary.Text = _vm.FlowSummary;
            };
            flowCanvas.Notify += message => lblStatus.Text = message;
        }

        private void BindData()
        {
            flowCanvas.Flow = _vm.Flow;
            lblSummary.Text = _vm.FlowSummary;
            lblStatus.Text = _vm.StatusText;

            _vm.Steps.ListChanged += (s, e) => RebuildSteps();

            _vm.PropertyChanged += (s, e) =>
            {
                switch (e.PropertyName)
                {
                    case "Flow":
                        flowCanvas.Flow = _vm.Flow;
                        lblSummary.Text = _vm.FlowSummary;
                        break;
                    case "FlowSummary":
                    case "HasFlow":
                        lblSummary.Text = _vm.FlowSummary;
                        break;
                    case "PreviewImage":
                        pbPreview.Image = _vm.PreviewImage;
                        pbPreview.Invalidate();
                        break;
                    case "StatusText":
                        lblStatus.Text = _vm.StatusText;
                        break;
                    case "IsBusy":
                        btnRun.Enabled = !_vm.IsBusy;
                        btnSave.Enabled = !_vm.IsBusy;
                        btnDemo.Enabled = !_vm.IsBusy;
                        btnClear.Enabled = !_vm.IsBusy;
                        Cursor = _vm.IsBusy ? Cursors.WaitCursor : Cursors.Default;
                        break;
                }
            };
        }

        private void OnPaletteDrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (e.Index < 0 || e.Index >= lstPalette.Items.Count)
            {
                return;
            }

            FlowNodeType type = (FlowNodeType)lstPalette.Items[e.Index];
            Color theme = FlowCatalog.GetColor(type);
            Rectangle bounds = e.Bounds;

            using (SolidBrush stripe = new SolidBrush(theme))
            {
                e.Graphics.FillRectangle(stripe, bounds.X + 3, bounds.Y + 4, 5, bounds.Height - 8);
            }

            using (Font titleFont = new Font("Microsoft YaHei UI", 8.7F, FontStyle.Bold))
            using (Font descFont = new Font("Microsoft YaHei UI", 7.2F))
            using (SolidBrush titleBrush = new SolidBrush(e.ForeColor))
            using (SolidBrush descBrush = new SolidBrush(Color.DimGray))
            {
                e.Graphics.DrawString(FlowCatalog.GetTitle(type), titleFont, titleBrush, bounds.X + 13, bounds.Y + 2);
                Rectangle descRect = new Rectangle(bounds.X + 13, bounds.Y + 19, bounds.Width - 17, bounds.Height - 20);
                TextRenderer.DrawText(e.Graphics, FlowCatalog.GetDescription(type), descFont, descRect, Color.DimGray,
                    TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }

            e.DrawFocusRectangle();
        }

        private void OnPaletteMouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || _dragIndex < 0 || _dragIndex >= lstPalette.Items.Count)
            {
                return;
            }

            if (Math.Abs(e.X - _dragStart.X) < 5 && Math.Abs(e.Y - _dragStart.Y) < 5)
            {
                return;
            }

            FlowNodeType type = (FlowNodeType)lstPalette.Items[_dragIndex];
            DataObject data = new DataObject(FlowCanvas.NodeTypeFormat, type);
            DragDropEffects effect = DoDragDrop(data, DragDropEffects.Copy);
            _dragIndex = -1;
            if (effect == DragDropEffects.Copy)
            {
                lblStatus.Text = "已把节点拖到画布，可继续拖动调整位置或连线。";
            }
        }

        /// <summary>双击工具箱条目：按层叠位置直接添加节点，方便不习惯拖拽的操作者。</summary>
        private void AddNodeFromPalette()
        {
            if (lstPalette.SelectedIndex < 0 || _vm.Flow == null)
            {
                return;
            }

            FlowNodeType type = (FlowNodeType)lstPalette.SelectedItem;
            int index = _vm.Flow.Nodes.Count;
            int x = 20 + (index % 4) * 150;
            int y = 30 + (index / 4) * 90;
            _vm.Flow.AddNode(type, x, y);
            flowCanvas.Flow = _vm.Flow;
            _vm.NotifyFlowChanged();
            lblSummary.Text = _vm.FlowSummary;
            lblStatus.Text = string.Format("已添加节点：{0}，请拖动到合适位置并连线。", FlowCatalog.GetTitle(type));
        }

        private void RebuildSteps()
        {
            lvSteps.BeginUpdate();
            try
            {
                lvSteps.Items.Clear();
                foreach (FlowStepItem step in _vm.Steps)
                {
                    ListViewItem item = new ListViewItem(step.Index.ToString());
                    item.SubItems.Add(step.Title);
                    item.SubItems.Add(step.Message);
                    item.SubItems.Add(step.ElapsedText);
                    item.ForeColor = step.StateText == "成功" ? Color.Black : Color.Firebrick;
                    lvSteps.Items.Add(item);
                }
            }
            finally
            {
                lvSteps.EndUpdate();
            }
        }
    }
}
