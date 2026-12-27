using System;
using System.Drawing;
using System.Windows.Forms;

namespace VisionDemo1.Views
{
    /// <summary>退出选择：保存后退出 / 不保存直接退出 / 留在程序。</summary>
    public enum ExitChoice
    {
        /// <summary>点“保存”：先保存工程，成功后退出。</summary>
        SaveAndExit = 0,

        /// <summary>点“取消”：不保存，直接关闭程序。</summary>
        ExitWithoutSave = 1,

        /// <summary>关闭弹窗或按 Esc：不退出，继续留在程序。</summary>
        Stay = 2
    }

    /// <summary>
    /// 程序退出确认弹窗（自定义按钮文案）：
    /// “保存”= 保存当前工程后再关闭程序；“取消”= 不保存直接关闭程序；
    /// 右上角关闭按钮或 Esc = 留在程序，不退出。
    /// </summary>
    public class ExitConfirmForm : Form
    {
        public ExitConfirmForm()
        {
            Choice = ExitChoice.Stay;

            Text = "退出 VisionDemo1";
            Font = new Font("Microsoft YaHei UI", 9F);
            BackColor = Color.White;
            ClientSize = new Size(430, 196);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            KeyPreview = true;
            Padding = new Padding(1);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 46,
                BackColor = Color.FromArgb(243, 246, 250)
            };

            Label caption = new Label
            {
                Dock = DockStyle.Fill,
                Text = "  是否保存工程后再退出？",
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 44, 52)
            };
            header.Controls.Add(caption);

            Label message = new Label
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 12, 16, 6),
                Text = "当前工程有未保存的修改。\r\n\r\n" +
                       "· 点“保存”：保存当前工程后关闭程序\r\n" +
                       "· 点“取消”：不保存，直接关闭程序",
                ForeColor = Color.FromArgb(70, 74, 82)
            };

            FlowLayoutPanel buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 10, 14, 10),
                BackColor = Color.FromArgb(250, 251, 252)
            };

            Button cancel = new Button
            {
                Text = "取消",
                Width = 92,
                Height = 30,
                DialogResult = DialogResult.None
            };
            cancel.Click += (s, e) =>
            {
                Choice = ExitChoice.ExitWithoutSave;
                Close();
            };

            Button save = new Button
            {
                Text = "保存",
                Width = 92,
                Height = 30,
                DialogResult = DialogResult.None
            };
            save.Click += (s, e) =>
            {
                Choice = ExitChoice.SaveAndExit;
                Close();
            };

            // RightToLeft：先添加的按钮显示在最右侧，因此“保存”为默认主按钮
            buttons.Controls.Add(cancel);
            buttons.Controls.Add(save);

            Controls.Add(message);
            Controls.Add(buttons);
            Controls.Add(header);

            // 默认焦点在“保存”上，回车即保存退出
            AcceptButton = save;
            Shown += (s, e) => save.Focus();
        }

        /// <summary>用户的选择（默认留程序）。</summary>
        public ExitChoice Choice { get; private set; }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
            {
                Choice = ExitChoice.Stay;
                Close();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 点右上角关闭：视为“留在程序”，避免误退出
            if (e.CloseReason == CloseReason.UserClosing && !IsChoiceMade)
            {
                Choice = ExitChoice.Stay;
            }

            base.OnFormClosing(e);
        }

        private bool IsChoiceMade
        {
            get { return Choice != ExitChoice.Stay; }
        }
    }
}
