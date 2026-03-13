using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ScalableWinFormsDummy
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new DemoForm());
        }
    }

    public class DemoForm : Form
    {
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblStatus;

        private readonly List<ControlFontInfo> titleControls = new List<ControlFontInfo>();
        private readonly List<ControlFontInfo> normalControls = new List<ControlFontInfo>();
        private readonly List<ControlFontInfo> smallControls = new List<ControlFontInfo>();
        private readonly List<ControlFontInfo> cardValueControls = new List<ControlFontInfo>();

        public DemoForm()
        {
            Text = "Scalable WinForms Demo";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(820, 580);
            Size = new Size(1100, 750);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            BackColor = Color.FromArgb(245, 245, 245);
            AutoScaleMode = AutoScaleMode.Dpi;

            BuildUi();

            Resize += DemoForm_Resize;
            Shown += DemoForm_Shown;
        }

        private void BuildUi()
        {
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.FromArgb(245, 245, 245),
                Padding = new Padding(10)
            };

            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            Controls.Add(root);

            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            lblTitle = new Label
            {
                Text = "Scalable Interface Demo",
                Dock = DockStyle.Top,
                Height = 42,
                TextAlign = ContentAlignment.MiddleLeft
            };

            lblSubtitle = new Label
            {
                Text = "Resize the window and watch the layout and fonts adapt automatically.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.DimGray
            };

            headerPanel.Controls.Add(lblSubtitle);
            headerPanel.Controls.Add(lblTitle);
            root.Controls.Add(headerPanel, 0, 0);

            titleControls.Add(new ControlFontInfo(lblTitle, 22f, 14f, FontStyle.Bold));
            normalControls.Add(new ControlFontInfo(lblSubtitle, 11f, 8f, FontStyle.Regular));

            TableLayoutPanel mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 10, 0, 10)
            };

            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28f));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72f));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            root.Controls.Add(mainLayout, 0, 1);

            TableLayoutPanel sidebar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            for (int i = 0; i < 6; i++)
                sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666f));

            mainLayout.Controls.Add(sidebar, 0, 0);

            sidebar.Controls.Add(CreateMenuButton("Dashboard"), 0, 0);
            sidebar.Controls.Add(CreateMenuButton("Projects"), 0, 1);
            sidebar.Controls.Add(CreateMenuButton("Reports"), 0, 2);
            sidebar.Controls.Add(CreateMenuButton("Settings"), 0, 3);
            sidebar.Controls.Add(CreateMenuButton("Profile"), 0, 4);
            sidebar.Controls.Add(CreateMenuButton("Logout"), 0, 5);

            TableLayoutPanel contentLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(10, 0, 0, 0)
            };

            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 48f));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 52f));

            mainLayout.Controls.Add(contentLayout, 1, 0);

            TableLayoutPanel cardsLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2
            };

            cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            cardsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            cardsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            cardsLayout.Controls.Add(CreateInfoCard("Users", "1,248"), 0, 0);
            cardsLayout.Controls.Add(CreateInfoCard("Revenue", "Ä 18,420"), 1, 0);
            cardsLayout.Controls.Add(CreateInfoCard("Orders", "356"), 0, 1);
            cardsLayout.Controls.Add(CreateInfoCard("Errors", "2"), 1, 1);

            contentLayout.Controls.Add(cardsLayout, 0, 0);

            TableLayoutPanel actionGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                Margin = new Padding(0, 10, 0, 0),
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            for (int i = 0; i < 3; i++)
                actionGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));

            for (int i = 0; i < 2; i++)
                actionGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            actionGrid.Controls.Add(CreateActionButton("Create"), 0, 0);
            actionGrid.Controls.Add(CreateActionButton("Edit"), 1, 0);
            actionGrid.Controls.Add(CreateActionButton("Delete"), 2, 0);
            actionGrid.Controls.Add(CreateActionButton("Export"), 0, 1);
            actionGrid.Controls.Add(CreateActionButton("Import"), 1, 1);
            actionGrid.Controls.Add(CreateActionButton("Refresh"), 2, 1);

            contentLayout.Controls.Add(actionGrid, 0, 1);

            Panel statusPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10, 5, 10, 5)
            };

            lblStatus = new Label
            {
                Text = "Status: Ready",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.DimGray
            };

            statusPanel.Controls.Add(lblStatus);
            root.Controls.Add(statusPanel, 0, 2);

            smallControls.Add(new ControlFontInfo(lblStatus, 10f, 8f, FontStyle.Regular));
        }

        private Button CreateMenuButton(string text)
        {
            Button btn = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 0, 4),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => lblStatus.Text = "Status: " + text + " clicked";

            normalControls.Add(new ControlFontInfo(btn, 11f, 8f, FontStyle.Regular));
            return btn;
        }

        private Panel CreateInfoCard(string title, string value)
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 10, 10),
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            TableLayoutPanel inner = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };

            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 32f));
            inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Label lblCardTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.DimGray
            };

            Label lblCardValue = new Label
            {
                Text = value,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = false
            };

            inner.Controls.Add(lblCardTitle, 0, 0);
            inner.Controls.Add(lblCardValue, 0, 1);

            panel.Controls.Add(inner);

            normalControls.Add(new ControlFontInfo(lblCardTitle, 11f, 8f, FontStyle.Regular));
            cardValueControls.Add(new ControlFontInfo(lblCardValue, 22f, 10f, FontStyle.Bold));

            return panel;
        }

        private Button CreateActionButton(string text)
        {
            Button btn = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                Margin = new Padding(6),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => lblStatus.Text = "Status: " + text + " executed";

            normalControls.Add(new ControlFontInfo(btn, 12f, 8f, FontStyle.Bold));
            return btn;
        }

        private void DemoForm_Shown(object sender, EventArgs e)
        {
            ApplyResponsiveFonts();
        }

        private void DemoForm_Resize(object sender, EventArgs e)
        {
            ApplyResponsiveFonts();
        }

        private void ApplyResponsiveFonts()
        {
            float widthFactor = ClientSize.Width / 1100f;
            float heightFactor = ClientSize.Height / 750f;
            float globalFactor = Math.Min(widthFactor, heightFactor);
            globalFactor = Math.Max(0.70f, Math.Min(1.50f, globalFactor));

            ApplyFontsForGroup(titleControls, globalFactor);
            ApplyFontsForGroup(normalControls, globalFactor);
            ApplyFontsForGroup(smallControls, globalFactor);

            // Kartenwerte separat, weil sie schneller zu groﬂ werden
            ApplyFontsForGroup(cardValueControls, Math.Min(globalFactor, 1.20f));
        }

        private void ApplyFontsForGroup(List<ControlFontInfo> controls, float factor)
        {
            foreach (ControlFontInfo info in controls)
            {
                float targetSize = info.BaseSize * factor;
                float fittedSize = GetBestFittingFontSize(
                    info.Control,
                    info.Control.Text,
                    "Segoe UI",
                    info.Style,
                    targetSize,
                    info.MinSize);

                info.Control.Font = new Font("Segoe UI", fittedSize, info.Style);
            }
        }

        private float GetBestFittingFontSize(
            Control control,
            string text,
            string fontFamily,
            FontStyle style,
            float desiredSize,
            float minSize)
        {
            if (string.IsNullOrEmpty(text))
                return minSize;

            int width = Math.Max(10, control.ClientSize.Width - 6);
            int height = Math.Max(10, control.ClientSize.Height - 6);

            using (Graphics g = control.CreateGraphics())
            {
                for (float size = desiredSize; size >= minSize; size -= 0.5f)
                {
                    using (Font testFont = new Font(fontFamily, size, style))
                    {
                        Size proposed = new Size(width, int.MaxValue);
                        TextFormatFlags flags = TextFormatFlags.SingleLine;

                        Size measured = TextRenderer.MeasureText(g, text, testFont, proposed, flags);

                        if (measured.Width <= width && measured.Height <= height)
                            return size;
                    }
                }
            }

            return minSize;
        }

        private class ControlFontInfo
        {
            public Control Control { get; }
            public float BaseSize { get; }
            public float MinSize { get; }
            public FontStyle Style { get; }

            public ControlFontInfo(Control control, float baseSize, float minSize, FontStyle style)
            {
                Control = control;
                BaseSize = baseSize;
                MinSize = minSize;
                Style = style;
            }
        }
    }
}