using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using VisionDemo1.Models;

namespace VisionDemo1.Views.Controls
{
    /// <summary>
    /// 流程画布：以“图像化标签”方式承载视觉节点。
    /// 支持：从工具箱拖入节点、拖动节点改位置、从输出圆点拖到目标节点建立连线、
    /// 选中/删除节点、滚轮缩放（自动适应窗口）。画布只操作 Model，不承担业务计算。
    /// </summary>
    public class FlowCanvas : Control
    {
        public const string NodeTypeFormat = "VisionDemo1.FlowNodeType";

        public const int NodeWidth = 128;
        public const int NodeHeight = 66;
        private const int HeaderHeight = 20;
        private const int PortRadius = 5;

        /// <summary>端口鼠标命中半径（屏幕像素，缩放无关）。</summary>
        private const float PortHitScreenRadius = 16f;

        /// <summary>节点底部这一条带内按下即可开始拉线（世界坐标高度）。</summary>
        private const float OutputHotZoneHeight = 20f;

        private VisionFlow _flow;
        private string _selectedId;
        private readonly List<string> _selectedIds = new List<string>();
        private readonly Dictionary<string, Point> _moveOrigins = new Dictionary<string, Point>();
        private string _connectFromId;
        private Point _dragPoint;
        private bool _moving;
        private bool _connectByDrag;
        private bool _connectMode;
        private string _hoverTargetId;
        private PointF _moveOffset;

        /// <summary>鼠标中键框选中（正在拖出 ROI 矩形）。</summary>
        private bool _roiSelecting;
        private bool _roiAdditive;
        private Point _roiStartClient;
        private Point _roiCurrentClient;

        /// <summary>框选完成后保留下来的 ROI 区域（世界坐标），用于持续高亮“框到了哪一片”。</summary>
        private RectangleF _roiRectWorld;
        private bool _hasRoiRect;

        private float _scale = 1f;
        private float _offsetX;
        private float _offsetY;
        private float _userZoom = 1f;

        public FlowCanvas()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            AllowDrop = true;
            BackColor = Color.FromArgb(248, 249, 251);
            TabStop = true;
            Font = new Font("Microsoft YaHei UI", 9F);
        }

        /// <summary>画布内容变化（增删节点、连线、拖动位置）后通知外部标记工程为“未保存”。</summary>
        public event EventHandler FlowChanged;

        /// <summary>选中节点变化。</summary>
        public event EventHandler SelectionChanged;

        /// <summary>操作提示（连线失败原因等），由页面显示到状态栏。</summary>
        public event Action<string> Notify;

        public VisionFlow Flow
        {
            get { return _flow; }
            set
            {
                _flow = value;
                _selectedId = null;
                _selectedIds.Clear();
                _hasRoiRect = false;
                _connectFromId = null;
                Invalidate();
            }
        }

        public string SelectedNodeId
        {
            get { return _selectedId; }
        }

        /// <summary>当前选中节点（多选时返回主节点；无选中返回 null）。</summary>
        public FlowNode SelectedNode
        {
            get { return _flow == null ? null : _flow.Find(_selectedId); }
        }

        /// <summary>已选中的节点 Id 集合（中键框选后可能多于一个）。</summary>
        public IList<string> SelectedNodeIds
        {
            get { return _selectedIds.AsReadOnly(); }
        }

        /// <summary>已选中节点数量。</summary>
        public int SelectedCount
        {
            get { return _selectedIds.Count; }
        }

        /// <summary>当前是否显示着框选区域。</summary>
        public bool HasSelectionRoi
        {
            get { return _hasRoiRect; }
        }

        /// <summary>外部（属性面板 / 自动化测试）设置选中节点。</summary>
        public void SelectNode(string nodeId)
        {
            SetSelection(nodeId);
        }

        #region 多选与框选（鼠标中键拖出 ROI）

        /// <summary>
        /// 用世界坐标矩形框选节点：与矩形相交的节点全部选中。
        /// 鼠标中键拖动、右键“框选”或自动化测试都走这里，返回选中数量。
        /// </summary>
        public int SelectNodesInWorldRect(RectangleF worldRect)
        {
            return SelectNodesInWorldRect(worldRect, false);
        }

        /// <summary>
        /// 用世界坐标矩形框选节点：与矩形相交的节点全部选中。
        /// <paramref name="additive"/> 为 true 时保留原有选择（Ctrl + 中键拖动累加）。
        /// </summary>
        public int SelectNodesInWorldRect(RectangleF worldRect, bool additive)
        {
            if (_flow == null)
            {
                return 0;
            }

            if (worldRect.Width < 0)
            {
                worldRect = new RectangleF(worldRect.Right, worldRect.Y, -worldRect.Width, worldRect.Height);
            }

            if (worldRect.Height < 0)
            {
                worldRect = new RectangleF(worldRect.X, worldRect.Bottom, worldRect.Width, -worldRect.Height);
            }

            List<string> hits = new List<string>();
            foreach (FlowNode node in _flow.Nodes)
            {
                if (worldRect.IntersectsWith(NodeRect(node)))
                {
                    hits.Add(node.Id);
                }
            }

            if (additive)
            {
                foreach (string id in _selectedIds)
                {
                    if (!hits.Contains(id) && _flow.Find(id) != null)
                    {
                        hits.Insert(0, id);
                    }
                }
            }

            _roiRectWorld = worldRect;
            _hasRoiRect = hits.Count > 0;
            ApplySelection(hits, hits.Count > 0 ? hits[0] : null);

            if (hits.Count == 0)
            {
                NotifyMessage("框选区域里没有工具，请重新框选。");
            }
            else
            {
                NotifyMessage(hits.Count == 1
                    ? string.Format("框选到 1 个工具：{0}", TitleOf(hits[0]))
                    : string.Format("框选到 {0} 个工具（已全部选中）：右键可整理、对齐、删除。", hits.Count));
            }

            return hits.Count;
        }

        /// <summary>
        /// 中键单击（不拖动）选中鼠标下的一个工具；点在空白处则取消选择。
        /// 这样“中键点一下 = 选一个，中键拖一下 = 选一片”。
        /// </summary>
        public void SelectSingleNodeAtClient(Point clientPoint)
        {
            if (_flow == null)
            {
                return;
            }

            FlowNode hit = FindNodeAt(ToWorld(clientPoint));
            _hasRoiRect = false;

            if (hit == null)
            {
                ApplySelection(new List<string>(), null);
                NotifyMessage("中键单击空白处：已取消选择。");
                return;
            }

            ApplySelection(new List<string> { hit.Id }, hit.Id);
            NotifyMessage(string.Format("中键单击选中 1 个工具：{0}", hit.Title));
        }

        /// <summary>取某个节点卡片中心在客户区的位置（供自动化测试模拟“中键单击该工具”）。</summary>
        public Point ClientPointOfNode(string nodeId)
        {
            FlowNode node = _flow == null ? null : _flow.Find(nodeId);
            if (node == null)
            {
                return Point.Empty;
            }

            RectangleF bounds = NodeRect(node);
            PointF center = ToScreen(new PointF(bounds.Left + bounds.Width / 2f, bounds.Top + bounds.Height / 2f));
            return Point.Round(center);
        }

        /// <summary>供界面/测试用：按客户区两个角点框选。</summary>
        public int SelectNodesByClientRect(Point start, Point end)
        {
            return SelectNodesByClientRect(start, end, false);
        }

        /// <summary>供界面/测试用：按客户区两个角点框选，<paramref name="additive"/> 表示累加到当前选择。</summary>
        public int SelectNodesByClientRect(Point start, Point end, bool additive)
        {
            PointF a = ToWorld(start);
            PointF b = ToWorld(end);
            return SelectNodesInWorldRect(RectangleF.FromLTRB(
                Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y)), additive);
        }

        public void SelectAll()
        {
            if (_flow == null)
            {
                return;
            }

            List<string> ids = _flow.Nodes.ConvertAll(n => n.Id);
            _hasRoiRect = false;
            ApplySelection(ids, ids.Count > 0 ? ids[0] : null);
            NotifyMessage(string.Format("已选中全部 {0} 个工具。", ids.Count));
        }

        public void ClearSelection()
        {
            _hasRoiRect = false;
            ApplySelection(new List<string>(), null);
        }

        /// <summary>
        /// 整理选中节点：按执行链顺序（不在链上则按 Y/X）从上到下摆成一列，间距与“纵向排列”一致。
        /// </summary>
        public void ArrangeSelectedVertical()
        {
            List<FlowNode> selected = GetSelectedNodesInFlowOrder();
            if (selected.Count < 2)
            {
                NotifyMessage("请先框选（中键拖动或空白处左键拖动）至少 2 个工具再整理。");
                return;
            }

            int columnX = selected[0].X;
            int startY = selected[0].Y;
            foreach (FlowNode node in selected)
            {
                startY = Math.Min(startY, node.Y);
            }

            const int stepY = 92;
            for (int i = 0; i < selected.Count; i++)
            {
                selected[i].X = columnX;
                selected[i].Y = startY + stepY * i;
            }

            RaiseFlowChanged();
            NotifyMessage(string.Format("已把选中的 {0} 个工具整理成一列（从上到下）。", selected.Count));
        }

        /// <summary>
        /// 整理选中节点：按同样的顺序从左到右排成一行（间距 = 节点宽 + 24 px）。
        /// </summary>
        public void ArrangeSelectedRow()
        {
            List<FlowNode> selected = GetSelectedNodesInFlowOrder();
            if (selected.Count < 2)
            {
                NotifyMessage("请先框选（中键拖动或空白处左键拖动）至少 2 个工具再整理。");
                return;
            }

            int rowY = selected[0].Y;
            int startX = selected[0].X;
            foreach (FlowNode node in selected)
            {
                rowY = Math.Min(rowY, node.Y);
                startX = Math.Min(startX, node.X);
            }

            int stepX = NodeWidth + 24;
            for (int i = 0; i < selected.Count; i++)
            {
                selected[i].X = startX + stepX * i;
                selected[i].Y = rowY;
            }

            RaiseFlowChanged();
            NotifyMessage(string.Format("已把选中的 {0} 个工具整理成一行（从左到右）。", selected.Count));
        }

        /// <summary>选中节点水平居中对齐（X 取平均值）。</summary>
        public void AlignSelectedCenterX()
        {
            List<FlowNode> selected = GetSelectedNodesInFlowOrder();
            if (selected.Count < 2)
            {
                NotifyMessage("请先框选（中键拖动或空白处左键拖动）至少 2 个工具再对齐。");
                return;
            }

            int sum = 0;
            foreach (FlowNode node in selected)
            {
                sum += node.X;
            }

            int centerX = (int)Math.Round((double)sum / selected.Count);
            foreach (FlowNode node in selected)
            {
                node.X = centerX;
            }

            RaiseFlowChanged();
            NotifyMessage(string.Format("已把选中的 {0} 个工具水平居中对齐。", selected.Count));
        }

        /// <summary>选中节点左对齐（X 取最小值）。</summary>
        public void AlignSelectedLeft()
        {
            List<FlowNode> selected = GetSelectedNodesInFlowOrder();
            if (selected.Count < 2)
            {
                NotifyMessage("请先框选（中键拖动或空白处左键拖动）至少 2 个工具再对齐。");
                return;
            }

            int left = int.MaxValue;
            foreach (FlowNode node in selected)
            {
                left = Math.Min(left, node.X);
            }

            foreach (FlowNode node in selected)
            {
                node.X = left;
            }

            RaiseFlowChanged();
            NotifyMessage(string.Format("已把选中的 {0} 个工具左对齐。", selected.Count));
        }

        /// <summary>选中节点顶部对齐（Y 取最小值）。</summary>
        public void AlignSelectedTop()
        {
            List<FlowNode> selected = GetSelectedNodesInFlowOrder();
            if (selected.Count < 2)
            {
                NotifyMessage("请先框选（中键拖动或空白处左键拖动）至少 2 个工具再对齐。");
                return;
            }

            int top = int.MaxValue;
            foreach (FlowNode node in selected)
            {
                top = Math.Min(top, node.Y);
            }

            foreach (FlowNode node in selected)
            {
                node.Y = top;
            }

            RaiseFlowChanged();
            NotifyMessage(string.Format("已把选中的 {0} 个工具顶部对齐。", selected.Count));
        }

        /// <summary>选中节点垂直等距分布（首尾不动，中间按顺序均分）。</summary>
        public void DistributeSelectedVertical()
        {
            List<FlowNode> selected = GetSelectedNodesInFlowOrder();
            if (selected.Count < 3)
            {
                NotifyMessage("垂直等距分布至少需要 3 个工具。");
                return;
            }

            int top = selected[0].Y;
            int bottom = selected[selected.Count - 1].Y;
            if (bottom <= top)
            {
                bottom = top + NodeHeight;
            }

            double step = (double)(bottom - top) / (selected.Count - 1);
            for (int i = 1; i < selected.Count - 1; i++)
            {
                selected[i].Y = top + (int)Math.Round(step * i);
                selected[i].X = selected[0].X;
            }

            RaiseFlowChanged();
            NotifyMessage(string.Format("已把选中的 {0} 个工具垂直等距分布。", selected.Count));
        }

        /// <summary>选中节点吸附到网格（默认 20 px）。</summary>
        public void SnapSelectedToGrid(int grid)
        {
            List<FlowNode> selected = GetSelectedNodesInFlowOrder();
            if (selected.Count == 0 || grid <= 0)
            {
                return;
            }

            foreach (FlowNode node in selected)
            {
                node.X = (int)Math.Round((double)node.X / grid) * grid;
                node.Y = (int)Math.Round((double)node.Y / grid) * grid;
            }

            RaiseFlowChanged();
            NotifyMessage(string.Format("已把选中的 {0} 个工具对齐到 {1} px 网格。", selected.Count, grid));
        }

        /// <summary>按执行链顺序（链上的在前）返回选中节点。</summary>
        private List<FlowNode> GetSelectedNodesInFlowOrder()
        {
            List<FlowNode> selected = new List<FlowNode>();
            if (_flow == null || _selectedIds.Count == 0)
            {
                return selected;
            }

            foreach (FlowNode node in _flow.GetChain())
            {
                if (_selectedIds.Contains(node.Id))
                {
                    selected.Add(node);
                }
            }

            List<FlowNode> rest = new List<FlowNode>();
            foreach (string id in _selectedIds)
            {
                FlowNode node = _flow.Find(id);
                if (node != null && !selected.Contains(node))
                {
                    rest.Add(node);
                }
            }

            rest.Sort((a, b) => a.Y == b.Y ? a.X.CompareTo(b.X) : a.Y.CompareTo(b.Y));
            selected.AddRange(rest);
            return selected;
        }

        /// <summary>统一更新多选状态并通知外部（属性面板只关心主节点）。</summary>
        private void ApplySelection(List<string> ids, string primaryId)
        {
            _selectedIds.Clear();
            if (ids != null)
            {
                _selectedIds.AddRange(ids);
            }

            _selectedId = primaryId;
            if (_selectedIds.Count <= 1)
            {
                _hasRoiRect = false;
            }

            Invalidate();
            EventHandler handler = SelectionChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        public bool IsSelected(string nodeId)
        {
            return nodeId != null && _selectedIds.Contains(nodeId);
        }

        #endregion

        #region 连接工具（从上到下连线）

        /// <summary>连线工具是否开启：开启后依次点击两个节点即可连接（Esc / 右键取消）。</summary>
        public bool ConnectMode
        {
            get { return _connectMode; }
        }

        public void SetConnectMode(bool on)
        {
            _connectMode = on;
            if (!on)
            {
                CancelPendingConnect();
            }

            Cursor = on ? Cursors.Cross : Cursors.Default;
            NotifyMessage(on
                ? "连线工具已开启：先点起点工具，再点目标工具即可连线（Esc 取消）。"
                : "连线工具已关闭，仍可从节点底部圆点直接拖到下个节点连线。");
            Invalidate();
        }

        /// <summary>是否正在等待选择连线终点。</summary>
        public bool IsConnecting
        {
            get { return _connectFromId != null; }
        }

        /// <summary>用代码直接连接两个节点（供右键菜单 / 自动化测试）。</summary>
        public bool ConnectNodes(string fromId, string toId)
        {
            if (_flow == null)
            {
                return false;
            }

            string reason;
            if (!_flow.Connect(fromId, toId, out reason))
            {
                NotifyMessage("无法连接：" + reason);
                return false;
            }

            NotifyMessage(string.Format("已连接：{0} → {1}", TitleOf(fromId), TitleOf(toId)));
            RaiseFlowChanged();
            return true;
        }

        /// <summary>断开某节点的输入连线（只保留一条输入）。</summary>
        public bool DisconnectInput(string nodeId)
        {
            if (_flow == null)
            {
                return false;
            }

            int removed = _flow.Links.RemoveAll(l => l.ToId == nodeId);
            if (removed > 0)
            {
                NotifyMessage("已断开输入连线：" + TitleOf(nodeId));
                RaiseFlowChanged();
                return true;
            }

            return false;
        }

        /// <summary>断开某节点的输出连线。</summary>
        public bool DisconnectOutput(string nodeId)
        {
            if (_flow == null)
            {
                return false;
            }

            int removed = _flow.Links.RemoveAll(l => l.FromId == nodeId);
            if (removed > 0)
            {
                NotifyMessage("已断开输出连线：" + TitleOf(nodeId));
                RaiseFlowChanged();
                return true;
            }

            return false;
        }

        private void CancelPendingConnect()
        {
            if (_connectFromId == null)
            {
                return;
            }

            _connectFromId = null;
            _connectByDrag = false;
            _hoverTargetId = null;
            Invalidate();
        }

        /// <summary>
        /// 纵向重排：按执行链从上到下摆成一列，未接入主链的节点排列在右侧。
        /// 连线也因此都是自上而下的短弧线，便于阅读与拖拽。
        /// </summary>
        public void ArrangeVertical()
        {
            if (_flow == null || _flow.Nodes.Count == 0)
            {
                return;
            }

            // 统一用模型里的重排逻辑：即使已经纵向，也按执行链重新对齐一次
            const int columnX = 60;
            const int startY = 24;
            const int stepY = 92;

            List<FlowNode> chain = _flow.GetChain();
            for (int i = 0; i < chain.Count; i++)
            {
                chain[i].X = columnX;
                chain[i].Y = startY + stepY * i;
            }

            int sideX = columnX + 220;
            int sideY = startY;
            foreach (FlowNode node in _flow.Nodes)
            {
                if (chain.Contains(node))
                {
                    continue;
                }

                node.X = sideX;
                node.Y = sideY;
                sideY += stepY;
            }

            Invalidate();
            NotifyMessage("已纵向排列：执行链从上到下，连线全部改为向下流动。");
            RaiseFlowChanged();
        }

        private static PointF InputPort(FlowNode node)
        {
            return new PointF(node.X + NodeWidth / 2f, node.Y);
        }

        private static PointF OutputPort(FlowNode node)
        {
            return new PointF(node.X + NodeWidth / 2f, node.Y + NodeHeight);
        }

        #endregion

        #region 交互

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();

            if (_flow == null)
            {
                return;
            }

            if (e.Button == MouseButtons.Right)
            {
                ShowNodeMenu(e.Location);
                return;
            }

            // 鼠标中键：单击选一个，拖动框选一片（按住 Ctrl 拖动可累加）
            if (e.Button == MouseButtons.Middle)
            {
                _roiSelecting = true;
                _roiAdditive = (ModifierKeys & Keys.Control) == Keys.Control;
                _roiStartClient = e.Location;
                _roiCurrentClient = e.Location;
                Cursor = Cursors.Cross;
                Invalidate();
                return;
            }

            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            PointF world = ToWorld(e.Location);
            FlowNode hit = FindNodeAt(world);
            if (hit == null)
            {
                CancelPendingConnect();
                if (_connectMode)
                {
                    // 连线工具模式下点空白 = 放弃当前起点
                    SetSelection(null);
                    return;
                }

                // 空白处按下左键并拖动 = 框选（不拖动则松开时清空选择，行为与原来一致）
                _roiAdditive = (ModifierKeys & Keys.Control) == Keys.Control;
                if (!_roiAdditive)
                {
                    _hasRoiRect = false;
                    ApplySelection(new List<string>(), null);
                }

                _roiSelecting = true;
                _roiStartClient = e.Location;
                _roiCurrentClient = e.Location;
                Cursor = Cursors.Cross;
                Invalidate();
                return;
            }

            // 连线工具模式：第一次点击选起点，第二次点击选终点
            if (_connectMode)
            {
                SetSelection(hit.Id);
                ClickConnect(hit);
                return;
            }

            // 从节点底部圆点（或底部热区）按下，直接拖到目标节点连线
            if (IsOutputPort(hit, world) || IsBottomHotZone(hit, world))
            {
                _connectFromId = hit.Id;
                _connectByDrag = true;
                _hoverTargetId = null;
                _dragPoint = e.Location;
                Invalidate();
                return;
            }

            // 左键点已被框选的节点：保留多选，只换主节点；点未选中的节点：改为单选
            if (!IsSelected(hit.Id))
            {
                SetSelection(hit.Id);
            }
            else if (_selectedId != hit.Id)
            {
                _selectedId = hit.Id;
                Invalidate();
                EventHandler changed = SelectionChanged;
                if (changed != null)
                {
                    changed(this, EventArgs.Empty);
                }
            }

            _moving = true;
            _moveOffset = new PointF(world.X - hit.X, world.Y - hit.Y);

            // 记录所有选中节点的起始位置，拖动时整体平移
            _moveOrigins.Clear();
            foreach (string id in _selectedIds)
            {
                FlowNode node = _flow.Find(id);
                if (node != null)
                {
                    _moveOrigins[id] = new Point(node.X, node.Y);
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (_flow == null)
            {
                return;
            }

            if (_roiSelecting)
            {
                _roiCurrentClient = e.Location;
                Invalidate();
                return;
            }

            if (_connectFromId != null)
            {
                _dragPoint = e.Location;
                FlowNode target = FindNodeAt(ToWorld(e.Location));
                _hoverTargetId = target != null && target.Id != _connectFromId ? target.Id : null;
                Cursor = Cursors.Cross;
                Invalidate();
                return;
            }

            if (_connectMode)
            {
                Cursor = FindNodeAt(ToWorld(e.Location)) != null ? Cursors.Hand : Cursors.Cross;
                return;
            }

            if (!_moving || _selectedId == null)
            {
                PointF probe = ToWorld(e.Location);
                FlowNode hover = FindNodeAt(probe);
                Cursor = hover == null
                    ? Cursors.Default
                    : (IsOutputPort(hover, probe) || IsBottomHotZone(hover, probe) ? Cursors.Cross : Cursors.Hand);
                return;
            }

            FlowNode node = _flow.Find(_selectedId);
            if (node == null)
            {
                return;
            }

            PointF world = ToWorld(e.Location);
            int anchorX = Math.Max(0, (int)Math.Round(world.X - _moveOffset.X));
            int anchorY = Math.Max(0, (int)Math.Round(world.Y - _moveOffset.Y));

            Point origin;
            if (!_moveOrigins.TryGetValue(_selectedId, out origin) || _moveOrigins.Count == 0)
            {
                node.X = anchorX;
                node.Y = anchorY;
                Invalidate();
                return;
            }

            // 整组一起平移：保持组内相对位置
            int dx = anchorX - origin.X;
            int dy = anchorY - origin.Y;
            foreach (KeyValuePair<string, Point> pair in _moveOrigins)
            {
                FlowNode target = _flow.Find(pair.Key);
                if (target == null)
                {
                    continue;
                }

                target.X = Math.Max(0, pair.Value.X + dx);
                target.Y = Math.Max(0, pair.Value.Y + dy);
            }

            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            // 框选结束：中键或“空白处左键”拖动。拖动则矩形内节点全选；
            // 几乎没动则：中键 = 选中鼠标下的一个工具，左键 = 取消选择（与原来点空白一致）
            if (_roiSelecting && (e.Button == MouseButtons.Middle || e.Button == MouseButtons.Left))
            {
                _roiSelecting = false;
                Cursor = Cursors.Default;
                int dx = Math.Abs(e.X - _roiStartClient.X);
                int dy = Math.Abs(e.Y - _roiStartClient.Y);
                bool tiny = dx < 4 && dy < 4;

                if (tiny)
                {
                    if (e.Button == MouseButtons.Middle)
                    {
                        SelectSingleNodeAtClient(e.Location);
                    }
                    else
                    {
                        _hasRoiRect = false;
                        ApplySelection(new List<string>(), null);
                    }

                    _roiAdditive = false;
                    Invalidate();
                    return;
                }

                SelectNodesByClientRect(_roiStartClient, e.Location, _roiAdditive);
                _roiAdditive = false;
                return;
            }

            if (_connectFromId != null)
            {
                if (!_connectByDrag)
                {
                    // 点选连线模式：第一次点击已结束，等待第二次点击选择终点
                    return;
                }

                string fromId = _connectFromId;
                _connectFromId = null;
                _connectByDrag = false;
                _hoverTargetId = null;

                FlowNode target = FindNodeAt(ToWorld(e.Location)) ?? FindNodeNearInput(ToWorld(e.Location));
                if (target != null && target.Id != fromId)
                {
                    ConnectNodes(fromId, target.Id);
                }
                else
                {
                    NotifyMessage("未连接到目标工具：请把线拖到目标节点上（也可开启连线工具点选两端）。");
                }

                Invalidate();
                return;
            }

            if (_moving)
            {
                _moving = false;
                RaiseFlowChanged();
            }
        }

        /// <summary>
        /// 拖动框选/连线途中失去鼠标捕获（Alt+Tab、弹窗抢焦点等）时放弃本次操作，
        /// 避免界面卡在“框选态”或“连线态”而后续鼠标都失效。
        /// </summary>
        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);
            if (Capture)
            {
                return;
            }

            if (_roiSelecting)
            {
                _roiSelecting = false;
                _roiAdditive = false;
                Cursor = Cursors.Default;
                Invalidate();
            }
        }

        /// <summary>连线工具的点选连线：无待连起点则记录起点，否则连接。</summary>
        private void ClickConnect(FlowNode hit)
        {
            if (_connectFromId == null)
            {
                _connectFromId = hit.Id;
                _connectByDrag = false;
                _hoverTargetId = null;
                NotifyMessage(string.Format("已选起点“{0}”，请点击目标工具完成连线（Esc 取消）。", hit.Title));
                Invalidate();
                return;
            }

            string fromId = _connectFromId;
            if (fromId == hit.Id)
            {
                CancelPendingConnect();
                NotifyMessage("已取消连线：起点与终点是同一个工具。");
                return;
            }

            CancelPendingConnect();
            ConnectNodes(fromId, hit.Id);
        }

        /// <summary>
        /// 右键菜单：
        /// 单选/空白 = 连接、断开、删除、纵向排列；
        /// 中键框选多个后 = 整理（排成一列）、水平/左/顶部对齐、垂直等距、网格对齐、批量删除。
        /// 右键点已选中节点不会打散多选，只有点在选区外的节点才会切换成单选。
        /// </summary>
        private void ShowNodeMenu(Point clientPoint)
        {
            PointF world = ToWorld(clientPoint);
            FlowNode hit = FindNodeAt(world);
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Font = Font;

            if (hit != null && !IsSelected(hit.Id))
            {
                SetSelection(hit.Id);
            }
            else if (hit != null && _selectedId != hit.Id)
            {
                _selectedId = hit.Id;
                Invalidate();
            }
            else if (hit == null && _hasRoiRect && !_roiRectWorld.Contains(world))
            {
                // 点在框选区域外：清空选择，回到“空白菜单”
                ClearSelection();
            }

            int selectedCount = _selectedIds.Count;
            FlowNode primary = SelectedNode;

            if (selectedCount > 1)
            {
                ToolStripMenuItem header = new ToolStripMenuItem(string.Format("已框选 {0} 个工具", selectedCount));
                header.Enabled = false;
                menu.Items.Add(header);
                menu.Items.Add("整理成一列（从上到下）", null, (s, e) => ArrangeSelectedVertical());
                menu.Items.Add("整理成一行（从左到右）", null, (s, e) => ArrangeSelectedRow());
                menu.Items.Add("水平居中对齐", null, (s, e) => AlignSelectedCenterX());
                menu.Items.Add("水平左对齐", null, (s, e) => AlignSelectedLeft());
                menu.Items.Add("顶部对齐", null, (s, e) => AlignSelectedTop());
                menu.Items.Add("垂直等距分布", null, (s, e) => DistributeSelectedVertical());
                menu.Items.Add("对齐到 20 px 网格", null, (s, e) => SnapSelectedToGrid(20));
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add(string.Format("删除选中的 {0} 个工具", selectedCount), null, (s, e) => DeleteSelected());
                menu.Items.Add("取消选择", null, (s, e) => ClearSelection());
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add("全部选中", null, (s, e) => SelectAll());
                menu.Items.Add("纵向排列（整条执行链）", null, (s, e) => ArrangeVertical());
                menu.Items.Add("适应窗口（F）", null, (s, e) => ResetZoom());
                menu.Show(this, clientPoint);
                return;
            }

            if (primary != null)
            {
                ToolStripMenuItem connectTo = new ToolStripMenuItem("连接到 →");
                foreach (FlowNode other in _flow.Nodes)
                {
                    if (other.Id == primary.Id)
                    {
                        continue;
                    }

                    string targetId = other.Id;
                    string sourceId = primary.Id;
                    connectTo.DropDownItems.Add(other.Title, null, (s, e) => ConnectNodes(sourceId, targetId));
                }

                if (connectTo.DropDownItems.Count > 0)
                {
                    menu.Items.Add(connectTo);
                }

                if (_flow.Links.Exists(l => l.ToId == primary.Id))
                {
                    menu.Items.Add("断开输入连线", null, (s, e) => DisconnectInput(primary.Id));
                }

                if (_flow.Links.Exists(l => l.FromId == primary.Id))
                {
                    menu.Items.Add("断开输出连线", null, (s, e) => DisconnectOutput(primary.Id));
                }

                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add("删除该节点", null, (s, e) => DeleteSelected());
                menu.Items.Add(new ToolStripSeparator());
            }

            menu.Items.Add("全部选中", null, (s, e) => SelectAll());
            menu.Items.Add("纵向排列（从上到下）", null, (s, e) => ArrangeVertical());
            menu.Items.Add("适应窗口（F）", null, (s, e) => ResetZoom());
            if (_connectFromId != null)
            {
                menu.Items.Add("取消当前连线", null, (s, e) => CancelPendingConnect());
            }

            menu.Show(this, clientPoint);
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (_flow == null)
            {
                return;
            }

            FlowNode hit = FindNodeAt(ToWorld(e.Location));
            if (hit != null && hit.Type != FlowNodeType.ImageSource)
            {
                // 双击快速切换节点启用状态（演示用）
                hit.Enabled = !hit.Enabled;
                NotifyMessage(string.Format("节点“{0}”已{1}", hit.Title, hit.Enabled ? "启用" : "禁用"));
                Invalidate();
            }
            else if (hit == null)
            {
                // 双击画布空白处：复位缩放
                ResetZoom();
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            _userZoom = Math.Max(0.5f, Math.Min(2.0f, _userZoom * (e.Delta > 0 ? 1.1f : 0.9f)));
            Invalidate();
        }

        /// <summary>放弃手动缩放，回到“适应窗口”自适应比例（快捷键 F）。</summary>
        public void ResetZoom()
        {
            _userZoom = 1f;
            UpdateTransform();
            Invalidate();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Delete)
            {
                DeleteSelected();
            }
            else if (e.KeyCode == Keys.A && e.Control)
            {
                SelectAll();
            }
            else if (e.KeyCode == Keys.F)
            {
                ResetZoom();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                if (_connectFromId != null || _connectMode)
                {
                    CancelPendingConnect();
                    if (_connectMode)
                    {
                        SetConnectMode(false);
                    }

                    NotifyMessage("已取消连线。");
                }
            }
        }

        protected override void OnDragEnter(DragEventArgs drgevent)
        {
            base.OnDragEnter(drgevent);
            drgevent.Effect = CanAcceptDrop(drgevent.Data) ? DragDropEffects.Copy : DragDropEffects.None;
        }

        protected override void OnDragOver(DragEventArgs drgevent)
        {
            base.OnDragOver(drgevent);
            drgevent.Effect = CanAcceptDrop(drgevent.Data) ? DragDropEffects.Copy : DragDropEffects.None;
        }

        protected override void OnDragDrop(DragEventArgs drgevent)
        {
            base.OnDragDrop(drgevent);
            FlowNodeType? type = ReadDropType(drgevent.Data);
            if (_flow == null || !type.HasValue)
            {
                return;
            }

            AddNodeAtClientPoint(type.Value, PointToClient(new Point(drgevent.X, drgevent.Y)));
        }

        /// <summary>
        /// 判断拖入数据是否是可接受的工具箱条目。
        /// 同时兼容按类型格式（typeof(FlowNodeType)）与按名称格式（NodeTypeFormat）两种打包方式，
        /// 避免不同 DoDragDrop 打包方式造成“能看到拖动光标但放不下”的问题。
        /// </summary>
        private static bool CanAcceptDrop(IDataObject data)
        {
            return data != null && (data.GetDataPresent(NodeTypeFormat) || data.GetDataPresent(typeof(FlowNodeType)));
        }

        private static FlowNodeType? ReadDropType(IDataObject data)
        {
            if (data == null)
            {
                return null;
            }

            object raw = data.GetDataPresent(NodeTypeFormat)
                ? data.GetData(NodeTypeFormat)
                : data.GetDataPresent(typeof(FlowNodeType)) ? data.GetData(typeof(FlowNodeType)) : null;

            if (raw is FlowNodeType)
            {
                return (FlowNodeType)raw;
            }

            // 极端情况下拖入的是字符串枚举名
            string text = raw as string;
            if (!string.IsNullOrWhiteSpace(text))
            {
                try
                {
                    return (FlowNodeType)Enum.Parse(typeof(FlowNodeType), text, true);
                }
                catch (ArgumentException)
                {
                    return null;
                }
            }

            return null;
        }

        /// <summary>供自动化测试：判断某个拖入数据能否被画布接收（与真实拖放同一判定）。</summary>
        public bool CanAcceptData(IDataObject data)
        {
            return CanAcceptDrop(data);
        }

        /// <summary>在画布客户区坐标处添加一个工具节点（拖放与双击工具箱共用）。</summary>
        public FlowNode AddNodeAtClientPoint(FlowNodeType type, Point clientPoint)
        {
            if (_flow == null)
            {
                return null;
            }

            PointF world = ToWorld(clientPoint);
            FlowNode node = _flow.AddNode(type,
                (int)Math.Round(world.X - NodeWidth / 2.0),
                (int)Math.Round(world.Y - NodeHeight / 2.0));
            node.Enabled = true;
            SetSelection(node.Id);
            NotifyMessage(string.Format("已添加节点：{0}", node.Title));
            RaiseFlowChanged();
            return node;
        }

        private void DeleteSelected()
        {
            if (_flow == null || _selectedIds.Count == 0)
            {
                return;
            }

            List<string> ids = new List<string>(_selectedIds);
            foreach (string id in ids)
            {
                _flow.RemoveNode(id);
            }

            string message = ids.Count == 1
                ? "已删除节点：" + TitleOf(ids[0])
                : string.Format("已删除 {0} 个选中节点。", ids.Count);
            _selectedIds.Clear();
            _selectedId = null;
            _hasRoiRect = false;
            NotifyMessage(message);
            RaiseFlowChanged();
        }

        private void SetSelection(string nodeId)
        {
            List<string> ids = new List<string>();
            if (nodeId != null)
            {
                ids.Add(nodeId);
            }

            ApplySelection(ids, nodeId);
        }

        private string TitleOf(string nodeId)
        {
            FlowNode node = _flow == null ? null : _flow.Find(nodeId);
            return node == null ? nodeId : node.Title;
        }

        private void RaiseFlowChanged()
        {
            Invalidate();
            EventHandler handler = FlowChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void NotifyMessage(string message)
        {
            Action<string> handler = Notify;
            if (handler != null)
            {
                handler(message);
            }
        }

        #endregion

        #region 坐标换算

        private void UpdateTransform()
        {
            _scale = 1f;
            _offsetX = 16f;
            _offsetY = 16f;

            if (_flow == null || _flow.Nodes.Count == 0)
            {
                return;
            }

            int minX = int.MaxValue;
            int minY = int.MaxValue;
            int maxX = int.MinValue;
            int maxY = int.MinValue;
            foreach (FlowNode node in _flow.Nodes)
            {
                minX = Math.Min(minX, node.X);
                minY = Math.Min(minY, node.Y);
                maxX = Math.Max(maxX, node.X + NodeWidth);
                maxY = Math.Max(maxY, node.Y + NodeHeight);
            }

            float contentWidth = Math.Max(1, maxX - minX);
            float contentHeight = Math.Max(1, maxY - minY);
            float fit = Math.Min((ClientSize.Width - 32f) / contentWidth, (ClientSize.Height - 32f) / contentHeight);
            fit = Math.Max(0.35f, Math.Min(1.2f, fit));
            _scale = fit * _userZoom;
            _offsetX = (ClientSize.Width - contentWidth * _scale) / 2f - minX * _scale;
            _offsetY = (ClientSize.Height - contentHeight * _scale) / 2f - minY * _scale;
        }

        private PointF ToWorld(Point client)
        {
            return new PointF((client.X - _offsetX) / _scale, (client.Y - _offsetY) / _scale);
        }

        private RectangleF NodeRect(FlowNode node)
        {
            return new RectangleF(node.X, node.Y, NodeWidth, NodeHeight);
        }

        private RectangleF ToScreen(RectangleF world)
        {
            return new RectangleF(_offsetX + world.X * _scale, _offsetY + world.Y * _scale,
                world.Width * _scale, world.Height * _scale);
        }

        private PointF ToScreen(PointF world)
        {
            return new PointF(_offsetX + world.X * _scale, _offsetY + world.Y * _scale);
        }

        private FlowNode FindNodeAt(PointF world)
        {
            if (_flow == null)
            {
                return null;
            }

            for (int i = _flow.Nodes.Count - 1; i >= 0; i--)
            {
                if (NodeRect(_flow.Nodes[i]).Contains(world))
                {
                    return _flow.Nodes[i];
                }
            }

            return null;
        }

        /// <summary>输出端口命中：节点底部中点，屏幕 16 像素热区（缩放无关，更容易点中）。</summary>
        private bool IsOutputPort(FlowNode node, PointF world)
        {
            double radius = PortHitScreenRadius / Math.Max(0.2f, _scale);
            return Distance(OutputPort(node), world) <= radius;
        }

        /// <summary>节点底部热区命中：整条底边按下都能开始拉线。</summary>
        private bool IsBottomHotZone(FlowNode node, PointF world)
        {
            RectangleF rect = NodeRect(node);
            return world.X >= rect.Left && world.X <= rect.Right &&
                   world.Y <= rect.Bottom && world.Y >= rect.Bottom - OutputHotZoneHeight;
        }

        /// <summary>松手位置吸附：节点外部但靠近顶部输入端口的，也算连到该节点。</summary>
        private FlowNode FindNodeNearInput(PointF world)
        {
            if (_flow == null)
            {
                return null;
            }

            double tolerance = 26.0 / Math.Max(0.2f, _scale);
            foreach (FlowNode node in _flow.Nodes)
            {
                if (Distance(InputPort(node), world) <= tolerance)
                {
                    return node;
                }
            }

            return null;
        }

        private static double Distance(PointF a, PointF b)
        {
            double dx = a.X - b.X;
            double dy = a.Y - b.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        #endregion

        #region 绘制

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (SolidBrush background = new SolidBrush(BackColor))
            {
                g.FillRectangle(background, ClientRectangle);
            }

            DrawGrid(g);
            UpdateTransform();

            if (_flow == null)
            {
                DrawCenterText(g, "未打开工程：请先在“工程列表”中新建或打开工程");
                return;
            }

            if (_flow.Nodes.Count == 0)
            {
                DrawCenterText(g, "从左侧工具箱把功能节点拖到画布，再从节点底部圆点向下拖到下一个节点建立连线；鼠标中键单击选一个工具、拖动框选一片（Ctrl 累加）");
                return;
            }

            DrawLinks(g);

            // 框选区域底色画在节点下方，避免把节点颜色冲淡
            DrawSelectionRoiFill(g);

            foreach (FlowNode node in _flow.Nodes)
            {
                DrawNode(g, node);
            }

            // 框选区域虚线边框与提示画在节点上方，拖动中跟手显示
            DrawSelectionRoiBorder(g);

            if (_connectFromId != null)
            {
                DrawPendingLink(g);
            }

            DrawFooter(g);
        }

        /// <summary>
        /// 框选区域的半透明底色（画在节点下方）。
        /// </summary>
        private void DrawSelectionRoiFill(Graphics g)
        {
            Rectangle rect;
            bool live;
            if (!TryGetSelectionRoiClientRect(out rect, out live))
            {
                return;
            }

            using (SolidBrush fill = new SolidBrush(live
                ? Color.FromArgb(26, 30, 120, 210)
                : Color.FromArgb(20, 230, 140, 40)))
            {
                g.FillRectangle(fill, rect);
            }
        }

        /// <summary>
        /// 框选区域的虚线边框与计数提示（画在节点上方）：
        /// 中键拖动时跟手显示（蓝色虚线），松手后保留（橙色虚线），
        /// 便于确认“这一片工具都被选中了”。
        /// </summary>
        private void DrawSelectionRoiBorder(Graphics g)
        {
            Rectangle rect;
            bool live;
            if (!TryGetSelectionRoiClientRect(out rect, out live))
            {
                return;
            }

            Color lineColor = live ? Color.FromArgb(30, 120, 210) : Color.FromArgb(220, 120, 30);
            using (Pen pen = new Pen(lineColor, 1.8f) { DashStyle = DashStyle.Dash })
            {
                g.DrawRectangle(pen, rect);
            }

            string tip = live
                ? string.Format("框选 {0} × {1} ｜ 单击选一个 · 拖动选一片（Ctrl 累加）", rect.Width, rect.Height)
                : string.Format("框选区域 · 已选 {0} 个工具（右键可整理 / 对齐 / 删除）", _selectedIds.Count);
            using (SolidBrush caption = new SolidBrush(live ? lineColor : Color.FromArgb(180, 90, 20)))
            using (Font captionFont = new Font("Microsoft YaHei UI", 8.5f))
            {
                float textY = Math.Max(2, rect.Y - 18);
                g.DrawString(tip, captionFont, caption, rect.X + 2, textY);
            }
        }

        /// <summary>取当前框选矩形（客户区坐标）；返回 false 表示没有框选区域。</summary>
        private bool TryGetSelectionRoiClientRect(out Rectangle rect, out bool live)
        {
            rect = Rectangle.Empty;
            live = _roiSelecting;

            if (_roiSelecting)
            {
                rect = Rectangle.FromLTRB(
                    Math.Min(_roiStartClient.X, _roiCurrentClient.X),
                    Math.Min(_roiStartClient.Y, _roiCurrentClient.Y),
                    Math.Max(_roiStartClient.X, _roiCurrentClient.X),
                    Math.Max(_roiStartClient.Y, _roiCurrentClient.Y));
                return rect.Width > 1 && rect.Height > 1;
            }

            if (!_hasRoiRect)
            {
                return false;
            }

            PointF tl = ToScreen(new PointF(_roiRectWorld.Left, _roiRectWorld.Top));
            PointF br = ToScreen(new PointF(_roiRectWorld.Right, _roiRectWorld.Bottom));
            rect = Rectangle.Round(RectangleF.FromLTRB(
                Math.Min(tl.X, br.X), Math.Min(tl.Y, br.Y), Math.Max(tl.X, br.X), Math.Max(tl.Y, br.Y)));
            return rect.Width > 1 && rect.Height > 1;
        }

        private void DrawGrid(Graphics g)
        {
            using (Pen pen = new Pen(Color.FromArgb(232, 235, 240)))
            {
                for (int x = 0; x < ClientSize.Width; x += 22)
                {
                    g.DrawLine(pen, x, 0, x, ClientSize.Height);
                }

                for (int y = 0; y < ClientSize.Height; y += 22)
                {
                    g.DrawLine(pen, 0, y, ClientSize.Width, y);
                }
            }
        }

        private void DrawCenterText(Graphics g, string text)
        {
            using (SolidBrush brush = new SolidBrush(Color.Gray))
            using (StringFormat format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(text, Font, brush, new RectangleF(20, 20, ClientSize.Width - 40, ClientSize.Height - 40), format);
            }
        }

        private void DrawFooter(Graphics g)
        {
            string info = string.Format("节点 {0} 个 · 连线 {1} 条 · 缩放 {2:P0} · 已选 {3} 个（中键/空白左键拖动框选 · 右键整理）",
                _flow.Nodes.Count, _flow.Links.Count, _scale, _selectedIds.Count);
            using (SolidBrush brush = new SolidBrush(Color.DimGray))
            using (Font footerFont = new Font(Font.FontFamily, 8.5f))
            {
                g.DrawString(info, footerFont, brush, new PointF(10, ClientSize.Height - 20));
            }
        }

        /// <summary>
        /// 绘制连线：从上到下（起点在上一节点底部，终点在下一节点顶部），
        /// 控制点沿垂直方向展开，形成紧凑的 S 形，向下箭头表示执行顺序。
        /// </summary>
        private void DrawLinks(Graphics g)
        {
            foreach (FlowLink link in _flow.Links)
            {
                FlowNode from = _flow.Find(link.FromId);
                FlowNode to = _flow.Find(link.ToId);
                if (from == null || to == null)
                {
                    continue;
                }

                PointF start = ToScreen(OutputPort(from));
                PointF end = ToScreen(InputPort(to));

                using (Pen pen = new Pen(Color.FromArgb(120, 130, 145), 2f))
                using (SolidBrush joint = new SolidBrush(Color.FromArgb(120, 130, 145)))
                {
                    g.DrawBezier(pen, start, new PointF(start.X, start.Y + VerticalSpan(start, end)),
                        new PointF(end.X, end.Y - VerticalSpan(start, end)), end);
                    g.FillEllipse(joint, start.X - 2.5f, start.Y - 2.5f, 5f, 5f);
                    DrawArrowDown(g, pen, end);
                }
            }
        }

        /// <summary>贝塞尔垂直控制长度；目标在起点上方时取绝对值，保证曲线仍然顺滑。</summary>
        private float VerticalSpan(PointF start, PointF end)
        {
            return Math.Max(34f * _scale, Math.Abs(end.Y - start.Y) * 0.55f);
        }

        /// <summary>向下箭头（纵向流程的连接终点）。</summary>
        private static void DrawArrowDown(Graphics g, Pen pen, PointF tip)
        {
            float size = 9f;
            using (SolidBrush brush = new SolidBrush(pen.Color))
            {
                PointF[] points =
                {
                    tip,
                    new PointF(tip.X - size * 0.5f, tip.Y - size),
                    new PointF(tip.X + size * 0.5f, tip.Y - size)
                };
                g.FillPolygon(brush, points);
            }
        }

        private void DrawPendingLink(Graphics g)
        {
            FlowNode from = _flow.Find(_connectFromId);
            if (from == null)
            {
                return;
            }

            PointF start = ToScreen(OutputPort(from));
            using (Pen pen = new Pen(Color.OrangeRed, 2f) { DashStyle = DashStyle.Dash })
            {
                g.DrawBezier(pen, start, new PointF(start.X, start.Y + VerticalSpan(start, _dragPoint)),
                    new PointF(_dragPoint.X, _dragPoint.Y - VerticalSpan(start, _dragPoint)), _dragPoint);
            }

            g.FillEllipse(Brushes.OrangeRed, _dragPoint.X - 4, _dragPoint.Y - 4, 8, 8);

            // 候选目标高亮：拖动时提示“松手就连到这里”
            if (_hoverTargetId != null)
            {
                FlowNode target = _flow.Find(_hoverTargetId);
                if (target != null)
                {
                    RectangleF rect = ToScreen(NodeRect(target));
                    using (Pen halo = new Pen(Color.OrangeRed, 2f) { DashStyle = DashStyle.Dot })
                    using (SolidBrush fill = new SolidBrush(Color.FromArgb(30, 255, 90, 60)))
                    {
                        g.FillRectangle(fill, rect);
                        g.DrawRectangle(halo, rect.X, rect.Y, rect.Width, rect.Height);
                    }
                }
            }
        }

        private void DrawNode(Graphics g, FlowNode node)
        {
            RectangleF rect = ToScreen(NodeRect(node));
            Color theme = node.Enabled ? FlowCatalog.GetColor(node.Type) : Color.Gray;
            bool selected = IsSelected(node.Id);
            bool primary = node.Id == _selectedId;

            // 运行结果着色：成功 = 浅绿背景，失败 = 浅红背景（未运行时为白）
            Color bodyColor;
            Color borderColor;
            if (!node.Enabled)
            {
                bodyColor = Color.FromArgb(245, 245, 245);
                borderColor = Color.FromArgb(200, 205, 212);
            }
            else if (node.RunState == NodeRunState.Success)
            {
                bodyColor = Color.FromArgb(219, 243, 220);
                borderColor = Color.FromArgb(46, 150, 76);
            }
            else if (node.RunState == NodeRunState.Failed)
            {
                bodyColor = Color.FromArgb(253, 219, 219);
                borderColor = Color.FromArgb(200, 55, 55);
            }
            else
            {
                bodyColor = Color.White;
                borderColor = Color.FromArgb(200, 205, 212);
            }

            using (GraphicsPath path = RoundedRect(rect, 6f))
            {
                using (SolidBrush body = new SolidBrush(bodyColor))
                {
                    g.FillPath(body, path);
                }

                g.SetClip(path);
                using (SolidBrush header = new SolidBrush(theme))
                {
                    g.FillRectangle(header, rect.X, rect.Y, rect.Width, HeaderHeight * _scale);
                }

                g.ResetClip();

                float thickness = primary ? 2.6f : (selected ? 2.0f : (node.RunState == NodeRunState.None ? 1.2f : 1.8f));
                using (Pen border = new Pen(selected ? Color.OrangeRed : borderColor, thickness))
                {
                    g.DrawPath(border, path);
                }
            }

            // 多选角标：右上角显示选中标记，方便看清“框到了哪些”
            if (selected && primary == false)
            {
                float badge = Math.Max(8f, 10f * _scale);
                using (SolidBrush mark = new SolidBrush(Color.OrangeRed))
                {
                    g.FillEllipse(mark, rect.Right - badge - 4, rect.Bottom - badge - 4, badge, badge);
                }
            }

            float headerFont = Math.Max(6.5f, 8.5f * _scale);
            using (Font headerText = new Font("Consolas", headerFont, FontStyle.Bold))
            using (SolidBrush headerBrush = new SolidBrush(Color.White))
            {
                g.DrawString(FlowCatalog.GetShortCode(node.Type), headerText, headerBrush,
                    new PointF(rect.X + 7, rect.Y + (HeaderHeight * _scale - headerFont * 1.35f) / 2f));
            }

            // 表头右侧状态点：绿 = 成功，红 = 失败
            if (node.Enabled && node.RunState != NodeRunState.None)
            {
                float r = Math.Max(3f, 4f * _scale);
                using (SolidBrush dot = new SolidBrush(node.RunState == NodeRunState.Success
                    ? Color.FromArgb(120, 235, 140)
                    : Color.FromArgb(255, 140, 130)))
                {
                    g.FillEllipse(dot, rect.Right - r * 2 - 5, rect.Y + (HeaderHeight * _scale - r * 2) / 2f, r * 2, r * 2);
                }
            }

            float titleFont = Math.Max(7f, 9.5f * _scale);
            using (Font title = new Font("Microsoft YaHei UI", titleFont, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(node.Enabled ? Color.FromArgb(45, 48, 55) : Color.Gray))
            {
                g.DrawString(node.Title, title, textBrush, new PointF(rect.X + 8, rect.Y + HeaderHeight * _scale + 3));
            }

            float subFont = Math.Max(6f, 7.5f * _scale);
            string desc;
            Color subColor;
            if (!node.Enabled)
            {
                desc = "已停用（双击启用）";
                subColor = Color.Gray;
            }
            else if (node.RunState == NodeRunState.Success)
            {
                desc = string.Format("运行成功 · {0} ms", node.ElapsedMs);
                subColor = Color.FromArgb(28, 120, 60);
            }
            else if (node.RunState == NodeRunState.Failed)
            {
                desc = "运行失败 · 点击查看原因";
                subColor = Color.FromArgb(190, 40, 40);
            }
            else
            {
                desc = node.Type == FlowNodeType.ImageSource ? "流程起点 · 待运行" : "拖底部圆点向下连线";
                subColor = Color.Gray;
            }

            // 说明文字紧贴标题下方，把节点底部整条留给输出端口（纵向连线起点）
            float subTop = rect.Y + HeaderHeight * _scale + 3 + titleFont * 1.45f;
            using (Font sub = new Font("Microsoft YaHei UI", subFont))
            using (SolidBrush subBrush = new SolidBrush(subColor))
            using (StringFormat clip = new StringFormat
            {
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            })
            {
                g.DrawString(desc, sub, subBrush,
                    new RectangleF(rect.X + 8, subTop, rect.Width - 16, subFont * 1.9f), clip);
            }

            // 端口：顶部输入 / 底部输出（流程从上到下流动）
            PointF input = ToScreen(InputPort(node));
            PointF output = ToScreen(OutputPort(node));
            if (node.Type != FlowNodeType.ImageSource)
            {
                DrawPort(g, input, theme);
            }

            // 输出端口在连线工具模式下放大并高亮，提示“从这里开始连”
            DrawPort(g, output, _connectMode ? Color.OrangeRed : theme);

            // 待连起点：节点外圈加橙色荧光框
            if (node.Id == _connectFromId)
            {
                RectangleF halo = ToScreen(NodeRect(node));
                using (Pen pen = new Pen(Color.OrangeRed, 2.4f) { DashStyle = DashStyle.Dash })
                {
                    g.DrawRectangle(pen, halo.X - 3, halo.Y - 3, halo.Width + 6, halo.Height + 6);
                }
            }
        }

        private void DrawPort(Graphics g, PointF center, Color theme)
        {
            float r = Math.Max(4.5f, PortRadius * 1.3f * _scale);
            using (SolidBrush fill = new SolidBrush(Color.White))
            using (Pen pen = new Pen(theme, 1.6f))
            {
                g.FillEllipse(fill, center.X - r, center.Y - r, r * 2, r * 2);
                g.DrawEllipse(pen, center.X - r, center.Y - r, r * 2, r * 2);
            }
        }

        private static GraphicsPath RoundedRect(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        #endregion
    }
}
