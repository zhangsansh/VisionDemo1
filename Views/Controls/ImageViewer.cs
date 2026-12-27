using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace VisionDemo1.Views.Controls
{
    /// <summary>
    /// 图像显示控件（右侧图像区）：
    /// 左键拖动平移（开启“拖动”模式时）、滚轮缩放；
    /// 鼠标右键弹出菜单：适应窗口 / 实际像素 / 放大 / 缩小 / 拖动 / 显示像素 / 保存图片 / 编辑图片。
    /// 只做显示与像素级编辑，不依赖 OpenCV。
    /// </summary>
    public class ImageViewer : Control
    {
        private Bitmap _image;
        private Bitmap _ownedImage;
        private float _zoom = 1f;
        private bool _fitMode = true;
        private PointF _offset;
        private bool _panMode;
        private bool _showPixel = true;
        private bool _panning;
        private Point _panStart;
        private PointF _panOrigin;
        private ContextMenuStrip _menu;
        private ToolStripMenuItem _miSave;
        private ToolStripMenuItem _miEdit;

        public ImageViewer()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            BackColor = Color.FromArgb(38, 40, 44);
            TabStop = true;
            Font = new Font("Microsoft YaHei UI", 9F);
            BuildMenu();
        }

        /// <summary>像素信息（坐标 / 灰度 / RGB），由页面显示到标签。</summary>
        public event Action<string> PixelInfo;

        /// <summary>缩放比例变化（用于页脚文字）。</summary>
        public event Action<string> ZoomChanged;

        /// <summary>请求保存当前图像（页面用对话框选择路径）。</summary>
        public event Action<Bitmap> SaveRequested;

        public Bitmap Image
        {
            get { return _image; }
        }

        public bool HasImage
        {
            get { return _image != null; }
        }

        public void SetImage(Bitmap bitmap)
        {            if (_ownedImage != null)
            {
                _ownedImage.Dispose();
                _ownedImage = null;
            }

            _image = bitmap;
            _lastSource = bitmap;
            if (_fitMode)
            {
                FitToWindow();
            }
            else
            {
                Invalidate();
                RaiseZoom();
            }
        }

        /// <summary>
        /// 清空显示。只释放本控件自己生成的编辑副本，外部传入的原位图由调用方管理。
        /// </summary>
        public void ClearImage()
        {
            if (_ownedImage != null)
            {
                _ownedImage.Dispose();
                _ownedImage = null;
            }

            _image = null;
            _lastSource = null;
            Invalidate();
        }

        #region 视图操作

        /// <summary>适应窗口：整图完整可见并居中。</summary>
        public void FitToWindow()
        {
            _fitMode = true;
            if (_image == null || ClientSize.Width <= 0 || ClientSize.Height <= 0)
            {
                _zoom = 1f;
                Invalidate();
                RaiseZoom();
                return;
            }

            float sx = (ClientSize.Width - 16f) / _image.Width;
            float sy = (ClientSize.Height - 16f) / _image.Height;
            _zoom = Math.Max(0.05f, Math.Min(8f, Math.Min(sx, sy)));
            _offset = new PointF(
                (ClientSize.Width - _image.Width * _zoom) / 2f,
                (ClientSize.Height - _image.Height * _zoom) / 2f);
            Invalidate();
            RaiseZoom();
        }

        /// <summary>实际像素（1:1）并居中。</summary>
        public void ActualPixel()
        {
            if (_image == null)
            {                return;
            }

            _fitMode = false;
            _zoom = 1f;
            _offset = new PointF(
                (ClientSize.Width - _image.Width) / 2f,
                (ClientSize.Height - _image.Height) / 2f);
            Invalidate();
            RaiseZoom();
        }

        public void ZoomIn()
        {
            ZoomAt(1.25f, new Point(ClientSize.Width / 2, ClientSize.Height / 2));
        }

        public void ZoomOut()
        {
            ZoomAt(0.8f, new Point(ClientSize.Width / 2, ClientSize.Height / 2));
        }

        /// <summary>重置视图：退出拖动模式并回到“适应窗口”。</summary>
        public void ResetView()
        {
            _panMode = false;
            Cursor = Cursors.Default;
            FitToWindow();
            Report("视图已重置：适应窗口");
        }

        /// <summary>按像素平移图像（右键菜单“移动图像”里的上/下/左/右，不需要鼠标拖动）。</summary>
        public void PanBy(float dx, float dy)
        {
            if (_image == null)
            {
                return;
            }

            _fitMode = false;
            _offset = new PointF(_offset.X + dx, _offset.Y + dy);
            Invalidate();
            Report(string.Format("图像已移动 ({0:+#;-#;0}, {1:+#;-#;0}) px", dx, dy));
        }

        /// <summary>拖动（平移）模式是否开启。</summary>
        public bool PanMode
        {
            get { return _panMode; }
        }

        private void ZoomAt(float factor, Point anchor)
        {
            if (_image == null)
            {
                return;
            }

            _fitMode = false;
            float old = _zoom;
            _zoom = Math.Max(0.05f, Math.Min(12f, _zoom * factor));
            float ratio = _zoom / old;
            _offset = new PointF(
                anchor.X - (anchor.X - _offset.X) * ratio,
                anchor.Y - (anchor.Y - _offset.Y) * ratio);
            Invalidate();
            RaiseZoom();
        }

        private void RaiseZoom()
        {
            Action<string> handler = ZoomChanged;
            if (handler != null)
            {
                handler(string.Format("缩放 {0:P0}", _zoom));
            }
        }

        #endregion

        #region 右键菜单

        private void BuildMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Font = new Font("Microsoft YaHei UI", 9F);

            menu.Items.Add(MakeItem("适应窗口（双击图像同效）", (s, e) => FitToWindow()));
            menu.Items.Add(MakeItem("实际像素 1:1", (s, e) => ActualPixel()));
            menu.Items.Add(MakeItem("放大", (s, e) => ZoomIn()));
            menu.Items.Add(MakeItem("缩小", (s, e) => ZoomOut()));
            menu.Items.Add(MakeItem("重置视图", (s, e) => ResetView()));
            menu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem pan = new ToolStripMenuItem("拖动模式（左键按住平移）") { CheckOnClick = true };
            pan.CheckedChanged += (s, e) =>
            {
                _panMode = pan.Checked;
                Cursor = _panMode ? Cursors.Hand : Cursors.Default;
                Report("拖动模式：" + (_panMode ? "开（左键拖动平移图像）" : "关"));
            };
            menu.Items.Add(pan);

            // “移动”：用菜单项把图像往上/下/左/右挪，适合没有触控板或鼠标不便拖动时
            ToolStripMenuItem move = new ToolStripMenuItem("移动图像");
            move.DropDownItems.Add(MakeItem("向左移动", (s, e) => PanBy(-40, 0)));
            move.DropDownItems.Add(MakeItem("向右移动", (s, e) => PanBy(40, 0)));
            move.DropDownItems.Add(MakeItem("向上移动", (s, e) => PanBy(0, -40)));
            move.DropDownItems.Add(MakeItem("向下移动", (s, e) => PanBy(0, 40)));
            menu.Items.Add(move);

            ToolStripMenuItem pixel = new ToolStripMenuItem("显示像素信息（状态栏）") { CheckOnClick = true, Checked = true };
            pixel.CheckedChanged += (s, e) =>
            {
                _showPixel = pixel.Checked;
                if (!_showPixel)
                {
                    Report("像素信息已关闭");
                }
            };
            menu.Items.Add(pixel);

            menu.Items.Add(new ToolStripSeparator());

            _miSave = MakeItem("保存图片…", (s, e) => RaiseSave());
            menu.Items.Add(_miSave);

            _miEdit = new ToolStripMenuItem("编辑图片");
            _miEdit.DropDownItems.Add(MakeItem("转灰度", (s, e) => ApplyGrayscale()));
            _miEdit.DropDownItems.Add(MakeItem("反色", (s, e) => ApplyInvert()));
            _miEdit.DropDownItems.Add(MakeItem("旋转 90°", (s, e) => ApplyRotate()));
            _miEdit.DropDownItems.Add(MakeItem("水平镜像", (s, e) => ApplyFlip()));
            _miEdit.DropDownItems.Add(new ToolStripSeparator());
            _miEdit.DropDownItems.Add(MakeItem("还原显示", (s, e) => RestoreOriginal()));
            menu.Items.Add(_miEdit);

            // 没有图像时把“保存/编辑”置灰，但“适应窗口/像素/拖动/移动”等仍可点（对空图无副作用）
            menu.Opening += (s, e) =>
            {
                bool has = _image != null;
                _miSave.Enabled = has;
                _miEdit.Enabled = has;
            };

            _menu = menu;
        }

        private static ToolStripMenuItem MakeItem(string text, EventHandler onClick)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(text);
            if (onClick != null)
            {
                item.Click += onClick;
            }

            return item;
        }

        /// <summary>右键菜单项文字（供界面自测核对：两个图像窗口菜单应完全一致）。</summary>
        public string[] ContextMenuTexts
        {
            get
            {
                if (_menu == null)
                {
                    return new string[0];
                }

                System.Collections.Generic.List<string> texts = new System.Collections.Generic.List<string>();
                foreach (ToolStripItem item in _menu.Items)
                {
                    texts.Add(item.Text);
                }

                return texts.ToArray();
            }
        }

        /// <summary>在指定位置弹出右键菜单（右键单击由 OnMouseUp 调用；测试也可直接调用）。</summary>
        public void ShowContextMenu(Point location)
        {
            if (_menu == null)
            {
                return;
            }

            _menu.Show(this, location);
        }

        /// <summary>关闭右键菜单（测试用：弹出后立即收起，避免挡住后续操作）。</summary>
        public void CloseContextMenu()
        {
            if (_menu != null && _menu.Visible)
            {
                _menu.Close();
            }
        }

        /// <summary>右键菜单当前是否弹出（自动化测试用）。</summary>
        public bool IsContextMenuVisible
        {
            get { return _menu != null && _menu.Visible; }
        }

        private void Report(string text)
        {
            Action<string> handler = PixelInfo;
            if (handler != null)
            {
                handler(text);
            }
        }

        private void RaiseSave()
        {
            if (_image == null)
            {
                return;
            }

            Action<Bitmap> handler = SaveRequested;
            if (handler != null)
            {
                handler(_image);
            }
        }

        #endregion

        #region 图像编辑（像素级，不依赖 OpenCV）

        private void ReplaceWithEdited(Bitmap edited)
        {
            if (_ownedImage != null)
            {
                _ownedImage.Dispose();
            }

            _ownedImage = edited;
            _image = edited;
            Invalidate();
        }

        private void ApplyGrayscale()
        {
            if (_image == null)
            {
                return;
            }

            Bitmap copy = new Bitmap(_image.Width, _image.Height, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(copy))
            using (ImageAttributes attributes = new ImageAttributes())
            {
                attributes.SetColorMatrix(new ColorMatrix(new[]
                {
                    new[] { 0.299f, 0.299f, 0.299f, 0f, 0f },
                    new[] { 0.587f, 0.587f, 0.587f, 0f, 0f },
                    new[] { 0.114f, 0.114f, 0.114f, 0f, 0f },
                    new[] { 0f, 0f, 0f, 1f, 0f },
                    new[] { 0f, 0f, 0f, 0f, 1f }
                }));
                g.DrawImage(_image, new Rectangle(0, 0, _image.Width, _image.Height),
                    0, 0, _image.Width, _image.Height, GraphicsUnit.Pixel, attributes);
            }

            ReplaceWithEdited(copy);
        }

        private void ApplyInvert()
        {
            if (_image == null)
            {
                return;
            }

            Bitmap copy = new Bitmap(_image.Width, _image.Height, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(copy))
            using (ImageAttributes attributes = new ImageAttributes())
            {
                attributes.SetColorMatrix(new ColorMatrix(new[]
                {
                    new[] { -1f, 0f, 0f, 0f, 0f },
                    new[] { 0f, -1f, 0f, 0f, 0f },
                    new[] { 0f, 0f, -1f, 0f, 0f },
                    new[] { 0f, 0f, 0f, 1f, 0f },
                    new[] { 1f, 1f, 1f, 0f, 1f }
                }));
                g.DrawImage(_image, new Rectangle(0, 0, _image.Width, _image.Height),
                    0, 0, _image.Width, _image.Height, GraphicsUnit.Pixel, attributes);
            }

            ReplaceWithEdited(copy);
        }

        private void ApplyRotate()
        {
            if (_image == null)
            {
                return;
            }

            Bitmap copy = new Bitmap(_image);
            copy.RotateFlip(RotateFlipType.Rotate90FlipNone);
            ReplaceWithEdited(copy);
            FitToWindow();
        }

        private void ApplyFlip()
        {
            if (_image == null)
            {
                return;
            }

            Bitmap copy = new Bitmap(_image);
            copy.RotateFlip(RotateFlipType.RotateNoneFlipX);
            ReplaceWithEdited(copy);
        }

        /// <summary>丢弃编辑结果，回到调用方设置的原始显示图。</summary>
        private void RestoreOriginal()
        {
            if (_ownedImage == null)
            {
                return;
            }

            _ownedImage.Dispose();
            _ownedImage = null;
            if (_lastSource != null)
            {
                _image = _lastSource;
            }

            FitToWindow();
        }

        private Bitmap _lastSource;

        #endregion

        #region 绘制与鼠标

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.Clear(BackColor);

            if (_image == null)
            {
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(170, 175, 185)))
                using (StringFormat format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString("选择左侧工具并执行流程后，这里显示该节点的结果图。\r\n右键可适应窗口 / 显示像素 / 拖动或移动 / 编辑图片。",
                        Font, brush, ClientRectangle, format);
                }

                return;
            }

            RectangleF rect = new RectangleF(_offset.X, _offset.Y, _image.Width * _zoom, _image.Height * _zoom);
            g.InterpolationMode = _zoom >= 1f ? InterpolationMode.NearestNeighbor : InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(_image, rect);

            using (Pen pen = new Pen(Color.FromArgb(90, 95, 105)))
            {
                g.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();

            // 拖动模式只对左键生效；中键随时可拖；右键留给菜单，不会被当成拖动
            bool wantPan = e.Button == MouseButtons.Middle || (e.Button == MouseButtons.Left && _panMode);
            if (wantPan)
            {
                _panning = true;
                _panStart = e.Location;
                _panOrigin = _offset;
                Cursor = Cursors.SizeAll;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (_panning)
            {
                _offset = new PointF(_panOrigin.X + (e.X - _panStart.X), _panOrigin.Y + (e.Y - _panStart.Y));
                _fitMode = false;
                Invalidate();
                return;
            }

            if (!_showPixel || _image == null)
            {
                return;
            }

            int px = (int)Math.Floor((e.X - _offset.X) / _zoom);
            int py = (int)Math.Floor((e.Y - _offset.Y) / _zoom);
            Action<string> handler = PixelInfo;
            if (handler == null)
            {
                return;
            }

            if (px < 0 || py < 0 || px >= _image.Width || py >= _image.Height)
            {
                handler(string.Format("画布坐标 ({0}, {1}) ｜ 图像 {2}×{3}", e.X, e.Y, _image.Width, _image.Height));
                return;
            }

            Color c = _image.GetPixel(px, py);
            int gray = (int)(0.299 * c.R + 0.587 * c.G + 0.114 * c.B);
            handler(string.Format("像素 ({0}, {1}) ｜ RGB({2},{3},{4}) ｜ 灰度 {5}", px, py, c.R, c.G, c.B, gray));
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_panning)
            {
                _panning = false;
                Cursor = _panMode ? Cursors.Hand : Cursors.Default;
            }

            // 右键在图像窗口里弹菜单：适应窗口 / 像素 / 拖动 / 移动 / 编辑，
            // 左键点菜单项即执行（不依赖控件默认的 ContextMenuStrip 行为，保证两个图像窗口都能弹）
            if (e.Button == MouseButtons.Right)
            {
                ShowContextMenu(e.Location);
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            ZoomAt(e.Delta > 0 ? 1.15f : 0.87f, e.Location);
        }

        protected override void OnDoubleClick(EventArgs e)
        {
            base.OnDoubleClick(e);
            FitToWindow();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_fitMode)
            {
                FitToWindow();
            }
        }

        #endregion
    }
}
