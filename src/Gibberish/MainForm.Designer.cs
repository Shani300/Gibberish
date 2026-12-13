namespace Gibberish
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.bodyLayout = new System.Windows.Forms.TableLayoutPanel();
            this.selectionDescLabel = new System.Windows.Forms.Label();
            this.selectionKeyLabel = new System.Windows.Forms.Label();
            this.entireDescLabel = new System.Windows.Forms.Label();
            this.entireKeyLabel = new System.Windows.Forms.Label();
            this.middleDescLabel = new System.Windows.Forms.Label();
            this.middleKeyLabel = new System.Windows.Forms.Label();
            this.startupCheckBox = new System.Windows.Forms.CheckBox();
            this.middleClickCheckBox = new System.Windows.Forms.CheckBox();
            this.statusLabel = new System.Windows.Forms.Label();
            this.pauseButton = new System.Windows.Forms.Button();
            this.hintLabel = new System.Windows.Forms.Label();
            this.footerLabel = new System.Windows.Forms.Label();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.headerFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.notifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.trayMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.openMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pauseMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.trayMenuSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.exitMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bodyLayout.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.headerFlow.SuspendLayout();
            this.trayMenu.SuspendLayout();
            this.SuspendLayout();
            //
            // bodyLayout
            //
            this.bodyLayout.ColumnCount = 2;
            this.bodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.bodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.bodyLayout.Controls.Add(this.selectionDescLabel, 0, 0);
            this.bodyLayout.Controls.Add(this.selectionKeyLabel, 1, 0);
            this.bodyLayout.Controls.Add(this.entireDescLabel, 0, 1);
            this.bodyLayout.Controls.Add(this.entireKeyLabel, 1, 1);
            this.bodyLayout.Controls.Add(this.middleDescLabel, 0, 2);
            this.bodyLayout.Controls.Add(this.middleKeyLabel, 1, 2);
            this.bodyLayout.Controls.Add(this.startupCheckBox, 0, 3);
            this.bodyLayout.Controls.Add(this.middleClickCheckBox, 0, 4);
            this.bodyLayout.Controls.Add(this.statusLabel, 0, 5);
            this.bodyLayout.Controls.Add(this.pauseButton, 1, 5);
            this.bodyLayout.Controls.Add(this.hintLabel, 0, 6);
            this.bodyLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bodyLayout.Location = new System.Drawing.Point(0, 92);
            this.bodyLayout.Name = "bodyLayout";
            this.bodyLayout.Padding = new System.Windows.Forms.Padding(24, 16, 24, 8);
            this.bodyLayout.RowCount = 7;
            this.bodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.bodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.bodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.bodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.bodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.bodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.bodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.bodyLayout.Size = new System.Drawing.Size(560, 328);
            this.bodyLayout.TabIndex = 0;
            //
            // selectionDescLabel
            //
            this.selectionDescLabel.AutoSize = true;
            this.selectionDescLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.selectionDescLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.selectionDescLabel.Name = "selectionDescLabel";
            this.selectionDescLabel.Text = "המרת הטקסט המסומן";
            this.selectionDescLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // selectionKeyLabel
            //
            this.selectionKeyLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.selectionKeyLabel.AutoSize = true;
            this.selectionKeyLabel.BackColor = System.Drawing.Color.White;
            this.selectionKeyLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.selectionKeyLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.selectionKeyLabel.ForeColor = System.Drawing.Color.FromArgb(0, 95, 95);
            this.selectionKeyLabel.Margin = new System.Windows.Forms.Padding(6);
            this.selectionKeyLabel.Name = "selectionKeyLabel";
            this.selectionKeyLabel.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.selectionKeyLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.selectionKeyLabel.Text = "Ctrl + Shift + Z";
            this.selectionKeyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // entireDescLabel
            //
            this.entireDescLabel.AutoSize = true;
            this.entireDescLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.entireDescLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.entireDescLabel.Name = "entireDescLabel";
            this.entireDescLabel.Text = "המרת כל הטקסט בשדה הנוכחי";
            this.entireDescLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // entireKeyLabel
            //
            this.entireKeyLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.entireKeyLabel.AutoSize = true;
            this.entireKeyLabel.BackColor = System.Drawing.Color.White;
            this.entireKeyLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.entireKeyLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.entireKeyLabel.ForeColor = System.Drawing.Color.FromArgb(0, 95, 95);
            this.entireKeyLabel.Margin = new System.Windows.Forms.Padding(6);
            this.entireKeyLabel.Name = "entireKeyLabel";
            this.entireKeyLabel.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.entireKeyLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.entireKeyLabel.Text = "Ctrl + Shift + A";
            this.entireKeyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // middleDescLabel
            //
            this.middleDescLabel.AutoSize = true;
            this.middleDescLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.middleDescLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.middleDescLabel.Name = "middleDescLabel";
            this.middleDescLabel.Text = "או: המרת הטקסט המסומן בלחיצה על";
            this.middleDescLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // middleKeyLabel
            //
            this.middleKeyLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.middleKeyLabel.AutoSize = true;
            this.middleKeyLabel.BackColor = System.Drawing.Color.White;
            this.middleKeyLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.middleKeyLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.middleKeyLabel.ForeColor = System.Drawing.Color.FromArgb(0, 95, 95);
            this.middleKeyLabel.Margin = new System.Windows.Forms.Padding(6);
            this.middleKeyLabel.Name = "middleKeyLabel";
            this.middleKeyLabel.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.middleKeyLabel.Text = "הלחצן האמצעי בעכבר";
            this.middleKeyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // startupCheckBox
            //
            this.startupCheckBox.AutoSize = true;
            this.bodyLayout.SetColumnSpan(this.startupCheckBox, 2);
            this.startupCheckBox.Margin = new System.Windows.Forms.Padding(3, 14, 3, 4);
            this.startupCheckBox.Name = "startupCheckBox";
            this.startupCheckBox.Text = "הפעל את התוכנה אוטומטית עם עליית Windows";
            this.startupCheckBox.UseVisualStyleBackColor = true;
            this.startupCheckBox.CheckedChanged += new System.EventHandler(this.startupCheckBox_CheckedChanged);
            //
            // middleClickCheckBox
            //
            this.middleClickCheckBox.AutoSize = true;
            this.bodyLayout.SetColumnSpan(this.middleClickCheckBox, 2);
            this.middleClickCheckBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.middleClickCheckBox.Name = "middleClickCheckBox";
            this.middleClickCheckBox.Text = "אפשר המרה בלחיצה על הלחצן האמצעי (מבטל את פעולתו הרגילה)";
            this.middleClickCheckBox.UseVisualStyleBackColor = true;
            this.middleClickCheckBox.CheckedChanged += new System.EventHandler(this.middleClickCheckBox_CheckedChanged);
            //
            // statusLabel
            //
            this.statusLabel.AutoSize = true;
            this.statusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.statusLabel.ForeColor = System.Drawing.Color.SeaGreen;
            this.statusLabel.Margin = new System.Windows.Forms.Padding(3, 14, 3, 6);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Text = "● פעיל";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pauseButton
            //
            this.pauseButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pauseButton.AutoSize = true;
            this.pauseButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pauseButton.BackColor = System.Drawing.Color.Teal;
            this.pauseButton.FlatAppearance.BorderSize = 0;
            this.pauseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pauseButton.ForeColor = System.Drawing.Color.White;
            this.pauseButton.Margin = new System.Windows.Forms.Padding(6, 14, 6, 6);
            this.pauseButton.MinimumSize = new System.Drawing.Size(96, 34);
            this.pauseButton.Name = "pauseButton";
            this.pauseButton.Padding = new System.Windows.Forms.Padding(10, 2, 10, 2);
            this.pauseButton.Text = "השהה";
            this.pauseButton.UseVisualStyleBackColor = false;
            this.pauseButton.Click += new System.EventHandler(this.pauseButton_Click);
            //
            // hintLabel
            //
            this.hintLabel.AutoSize = true;
            this.bodyLayout.SetColumnSpan(this.hintLabel, 2);
            this.hintLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hintLabel.ForeColor = System.Drawing.Color.DimGray;
            this.hintLabel.Margin = new System.Windows.Forms.Padding(3, 14, 3, 3);
            this.hintLabel.MaximumSize = new System.Drawing.Size(500, 0);
            this.hintLabel.Name = "hintLabel";
            this.hintLabel.Text = "אפשר לסגור את החלון: התוכנה ממשיכה לפעול ברקע, והסמל שלה נמצא באזור ההודעות ליד השעון. לצאת ממנה - מתפריט הסמל.";
            this.hintLabel.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            //
            // footerLabel
            //
            this.footerLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footerLabel.ForeColor = System.Drawing.Color.Gray;
            this.footerLabel.Location = new System.Drawing.Point(0, 420);
            this.footerLabel.Name = "footerLabel";
            this.footerLabel.Size = new System.Drawing.Size(560, 40);
            this.footerLabel.TabIndex = 1;
            this.footerLabel.Text = "Gibberish";
            this.footerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // headerPanel
            //
            this.headerPanel.BackColor = System.Drawing.Color.Teal;
            this.headerPanel.Controls.Add(this.headerFlow);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(560, 92);
            this.headerPanel.TabIndex = 2;
            //
            // headerFlow
            //
            this.headerFlow.Controls.Add(this.titleLabel);
            this.headerFlow.Controls.Add(this.subtitleLabel);
            this.headerFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerFlow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.headerFlow.Name = "headerFlow";
            this.headerFlow.Padding = new System.Windows.Forms.Padding(24, 12, 24, 0);
            this.headerFlow.WrapContents = false;
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.titleLabel.Text = "Gibberish";
            //
            // subtitleLabel
            //
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(214, 238, 238);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Text = "תיקון טקסט שהוקלד בפריסת מקלדת שגויה (עברית ↔ אנגלית)";
            //
            // notifyIcon
            //
            this.notifyIcon.ContextMenuStrip = this.trayMenu;
            this.notifyIcon.Text = "Gibberish";
            this.notifyIcon.DoubleClick += new System.EventHandler(this.openMenuItem_Click);
            //
            // trayMenu
            //
            this.trayMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openMenuItem,
            this.pauseMenuItem,
            this.trayMenuSeparator,
            this.exitMenuItem});
            this.trayMenu.Name = "trayMenu";
            this.trayMenu.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            //
            // openMenuItem
            //
            this.openMenuItem.Name = "openMenuItem";
            this.openMenuItem.Text = "פתח את החלון";
            this.openMenuItem.Click += new System.EventHandler(this.openMenuItem_Click);
            //
            // pauseMenuItem
            //
            this.pauseMenuItem.Name = "pauseMenuItem";
            this.pauseMenuItem.Text = "השהה זמנית";
            this.pauseMenuItem.Click += new System.EventHandler(this.pauseButton_Click);
            //
            // trayMenuSeparator
            //
            this.trayMenuSeparator.Name = "trayMenuSeparator";
            //
            // exitMenuItem
            //
            this.exitMenuItem.Name = "exitMenuItem";
            this.exitMenuItem.Text = "יציאה";
            this.exitMenuItem.Click += new System.EventHandler(this.exitMenuItem_Click);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(247, 250, 250);
            this.ClientSize = new System.Drawing.Size(560, 460);
            this.Controls.Add(this.bodyLayout);
            this.Controls.Add(this.footerLabel);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gibberish";
            this.bodyLayout.ResumeLayout(false);
            this.bodyLayout.PerformLayout();
            this.headerFlow.ResumeLayout(false);
            this.headerFlow.PerformLayout();
            this.headerPanel.ResumeLayout(false);
            this.trayMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel bodyLayout;
        private System.Windows.Forms.Label selectionDescLabel;
        private System.Windows.Forms.Label selectionKeyLabel;
        private System.Windows.Forms.Label entireDescLabel;
        private System.Windows.Forms.Label entireKeyLabel;
        private System.Windows.Forms.Label middleDescLabel;
        private System.Windows.Forms.Label middleKeyLabel;
        private System.Windows.Forms.CheckBox startupCheckBox;
        private System.Windows.Forms.CheckBox middleClickCheckBox;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button pauseButton;
        private System.Windows.Forms.Label hintLabel;
        private System.Windows.Forms.Label footerLabel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.FlowLayoutPanel headerFlow;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.NotifyIcon notifyIcon;
        private System.Windows.Forms.ContextMenuStrip trayMenu;
        private System.Windows.Forms.ToolStripMenuItem openMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pauseMenuItem;
        private System.Windows.Forms.ToolStripSeparator trayMenuSeparator;
        private System.Windows.Forms.ToolStripMenuItem exitMenuItem;
    }
}
