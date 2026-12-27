using System;
using System.Drawing;
using System.Windows.Forms;

namespace VisionDemo1.Views
{
    /// <summary>
    /// 功能页面弹窗：顶部按钮点击后，把对应二级页面（工程列表 / 工程属性 / 图像处理 / 图表 / 记录 / 日志 / 算法参数）
    /// 以独立窗口弹出的“设计页面”，主工作台仍保留在后台，可随时关闭回到工作台。
    /// </summary>
    public class PageDialogForm : Form
    {
        private readonly string _pageKey;

        public PageDialogForm(string pageKey, string title, string hint, UserControl page)
        {
            _pageKey = pageKey;
            Page = page;

            Text = "功能页面 - " + title;
            Font = new Font("Microsoft YaHei UI", 9F);
            BackColor = Color.FromArgb(250, 251, 252);
            ClientSize = new Size(1080, 720);
            MinimumSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MinimizeBox = false;
            KeyPreview = true;

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Color.White,
                Padding = new Padding(12, 6, 12, 4)
            };

            Label lblHint = new Label
            {
                Dock = DockStyle.Top,
                Height = 20,
                ForeColor = Color.DimGray,
                Text = hint ?? string.Empty
            };

            Label lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = 26,
                Font = new Font("Microsoft YaHei UI", 11.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 44, 52),
                Text = title
            };

            Button btnClose = new Button
            {
                Dock = DockStyle.Right,
                Width = 84,
                Text = "关闭",
                FlatStyle = FlatStyle.System
            };
            btnClose.Click += (s, e) => Close();

            header.Controls.Add(lblHint);
            header.Controls.Add(lblTitle);
            header.Controls.Add(btnClose);

            Panel content = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(8)
            };

            if (page != null)
            {
                page.Dock = DockStyle.Fill;
                content.Controls.Add(page);
            }

            Controls.Add(content);
            Controls.Add(header);

            // 让弹窗宽度不小于页面最小宽度，避免三栏被压扁
            int minWidth = page == null ? 0 : page.MinimumSize.Width;
            if (minWidth > 0 && ClientSize.Width < minWidth + 40)
            {
                ClientSize = new Size(minWidth + 40, ClientSize.Height);
            }
        }

        /// <summary>弹窗内承载的页面（供测试截图）。</summary>
        public UserControl Page { get; private set; }

        public string PageKey
        {
            get { return _pageKey; }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }
    }
}
