using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NetLabUI.Lab4.Bai3
{
    partial class ViewSourceForm
    {
        private IContainer components = null;

        private TableLayoutPanel tlpRoot = null!;
        private Panel pnlAccent = null!;
        private Panel pnlHeader = null!;
        private TableLayoutPanel tlpHeader = null!;
        private Panel pnlTitleBlock = null!;
        private Label lblSourceTitle = null!;
        public Label lblSourceUrl = null!;
        private FlowLayoutPanel flpActions = null!;
        private Button btnCopySource = null!;
        private Button btnSaveSource = null!;
        private Panel pnlHeaderSep = null!;
        private Panel pnlSourceContainer = null!;
        private Panel pnlSourceWrap = null!;
        public RichTextBox rtbSource = null!;
        private Panel pnlFooter = null!;
        public Label lblSourceStats = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tlpRoot = new TableLayoutPanel();
            this.pnlAccent = new Panel();
            this.pnlHeader = new Panel();
            this.tlpHeader = new TableLayoutPanel();
            this.pnlTitleBlock = new Panel();
            this.lblSourceTitle = new Label();
            this.lblSourceUrl = new Label();
            this.flpActions = new FlowLayoutPanel();
            this.btnCopySource = new Button();
            this.btnSaveSource = new Button();
            this.pnlHeaderSep = new Panel();
            this.pnlSourceContainer = new Panel();
            this.pnlSourceWrap = new Panel();
            this.rtbSource = new RichTextBox();
            this.pnlFooter = new Panel();
            this.lblSourceStats = new Label();

            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.tlpHeader.SuspendLayout();
            this.pnlTitleBlock.SuspendLayout();
            this.flpActions.SuspendLayout();
            this.pnlSourceContainer.SuspendLayout();
            this.pnlSourceWrap.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            // tlpRoot
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpRoot.RowCount = 5;
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 4F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpRoot.Controls.Add(this.pnlAccent, 0, 0);
            this.tlpRoot.Controls.Add(this.pnlHeader, 0, 1);
            this.tlpRoot.Controls.Add(this.pnlHeaderSep, 0, 2);
            this.tlpRoot.Controls.Add(this.pnlSourceContainer, 0, 3);
            this.tlpRoot.Controls.Add(this.pnlFooter, 0, 4);
            this.tlpRoot.Dock = DockStyle.Fill;
            this.tlpRoot.Margin = new Padding(0);
            this.tlpRoot.Name = "tlpRoot";

            // pnlAccent
            this.pnlAccent.BackColor = Color.FromArgb(79, 70, 229);
            this.pnlAccent.Dock = DockStyle.Fill;
            this.pnlAccent.Margin = new Padding(0);
            this.pnlAccent.Name = "pnlAccent";

            // pnlHeader
            this.pnlHeader.BackColor = Color.White;
            this.pnlHeader.Controls.Add(this.tlpHeader);
            this.pnlHeader.Dock = DockStyle.Fill;
            this.pnlHeader.Margin = new Padding(0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new Padding(16, 8, 16, 8);

            // tlpHeader
            this.tlpHeader.ColumnCount = 2;
            this.tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tlpHeader.RowCount = 1;
            this.tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpHeader.Controls.Add(this.pnlTitleBlock, 0, 0);
            this.tlpHeader.Controls.Add(this.flpActions, 1, 0);
            this.tlpHeader.Dock = DockStyle.Fill;
            this.tlpHeader.Margin = new Padding(0);
            this.tlpHeader.Name = "tlpHeader";

            // pnlTitleBlock
            this.pnlTitleBlock.Controls.Add(this.lblSourceUrl);
            this.pnlTitleBlock.Controls.Add(this.lblSourceTitle);
            this.pnlTitleBlock.Dock = DockStyle.Fill;
            this.pnlTitleBlock.Margin = new Padding(0);
            this.pnlTitleBlock.Name = "pnlTitleBlock";

            // lblSourceTitle
            this.lblSourceTitle.AutoSize = true;
            this.lblSourceTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
            this.lblSourceTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblSourceTitle.Location = new Point(0, 1);
            this.lblSourceTitle.Name = "lblSourceTitle";
            this.lblSourceTitle.Text = "Mã nguồn HTML";

            // lblSourceUrl
            this.lblSourceUrl.AutoSize = true;
            this.lblSourceUrl.Font = new Font("Consolas", 8.75F);
            this.lblSourceUrl.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblSourceUrl.Location = new Point(1, 26);
            this.lblSourceUrl.Name = "lblSourceUrl";
            this.lblSourceUrl.Text = "URL: —";

            // flpActions
            this.flpActions.Anchor = AnchorStyles.Right;
            this.flpActions.AutoSize = true;
            this.flpActions.Controls.Add(this.btnCopySource);
            this.flpActions.Controls.Add(this.btnSaveSource);
            this.flpActions.FlowDirection = FlowDirection.LeftToRight;
            this.flpActions.Margin = new Padding(12, 0, 0, 0);
            this.flpActions.Name = "flpActions";
            this.flpActions.WrapContents = false;

            // btnCopySource
            this.btnCopySource.BackColor = Color.FromArgb(248, 250, 252);
            this.btnCopySource.Cursor = Cursors.Hand;
            this.btnCopySource.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            this.btnCopySource.FlatAppearance.BorderSize = 1;
            this.btnCopySource.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            this.btnCopySource.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            this.btnCopySource.FlatStyle = FlatStyle.Flat;
            this.btnCopySource.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
            this.btnCopySource.ForeColor = Color.FromArgb(51, 65, 85);
            this.btnCopySource.Margin = new Padding(0, 0, 8, 0);
            this.btnCopySource.Name = "btnCopySource";
            this.btnCopySource.Size = new Size(100, 32);
            this.btnCopySource.TabIndex = 0;
            this.btnCopySource.Text = "Copy HTML";
            this.btnCopySource.UseVisualStyleBackColor = false;
            this.btnCopySource.Click += new EventHandler(this.btnCopySource_Click);

            // btnSaveSource
            this.btnSaveSource.BackColor = Color.FromArgb(79, 70, 229);
            this.btnSaveSource.Cursor = Cursors.Hand;
            this.btnSaveSource.FlatAppearance.BorderSize = 0;
            this.btnSaveSource.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 48, 163);
            this.btnSaveSource.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 56, 202);
            this.btnSaveSource.FlatStyle = FlatStyle.Flat;
            this.btnSaveSource.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
            this.btnSaveSource.ForeColor = Color.White;
            this.btnSaveSource.Margin = new Padding(0);
            this.btnSaveSource.Name = "btnSaveSource";
            this.btnSaveSource.Size = new Size(104, 32);
            this.btnSaveSource.TabIndex = 1;
            this.btnSaveSource.Text = "Lưu .html...";
            this.btnSaveSource.UseVisualStyleBackColor = false;
            this.btnSaveSource.Click += new EventHandler(this.btnSaveSource_Click);

            // pnlHeaderSep
            this.pnlHeaderSep.BackColor = Color.FromArgb(226, 232, 240);
            this.pnlHeaderSep.Dock = DockStyle.Fill;
            this.pnlHeaderSep.Margin = new Padding(0);
            this.pnlHeaderSep.Name = "pnlHeaderSep";

            // pnlSourceContainer
            this.pnlSourceContainer.BackColor = Color.FromArgb(241, 245, 249);
            this.pnlSourceContainer.Controls.Add(this.pnlSourceWrap);
            this.pnlSourceContainer.Dock = DockStyle.Fill;
            this.pnlSourceContainer.Margin = new Padding(0);
            this.pnlSourceContainer.Name = "pnlSourceContainer";
            this.pnlSourceContainer.Padding = new Padding(12);

            // pnlSourceWrap
            this.pnlSourceWrap.BackColor = Color.FromArgb(15, 23, 42);
            this.pnlSourceWrap.Controls.Add(this.rtbSource);
            this.pnlSourceWrap.Dock = DockStyle.Fill;
            this.pnlSourceWrap.Name = "pnlSourceWrap";
            this.pnlSourceWrap.Padding = new Padding(10);

            // rtbSource
            this.rtbSource.BackColor = Color.FromArgb(15, 23, 42);
            this.rtbSource.BorderStyle = BorderStyle.None;
            this.rtbSource.Dock = DockStyle.Fill;
            this.rtbSource.Font = new Font("Consolas", 9.5F);
            this.rtbSource.ForeColor = Color.FromArgb(226, 232, 240);
            this.rtbSource.Name = "rtbSource";
            this.rtbSource.ReadOnly = true;
            this.rtbSource.ScrollBars = RichTextBoxScrollBars.Both;
            this.rtbSource.TabIndex = 2;
            this.rtbSource.Text = "";
            this.rtbSource.WordWrap = false;

            // pnlFooter
            this.pnlFooter.BackColor = Color.White;
            this.pnlFooter.Controls.Add(this.lblSourceStats);
            this.pnlFooter.Dock = DockStyle.Fill;
            this.pnlFooter.Margin = new Padding(0);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new Padding(16, 0, 16, 0);

            // lblSourceStats
            this.lblSourceStats.Dock = DockStyle.Fill;
            this.lblSourceStats.Font = new Font("Consolas", 8.5F);
            this.lblSourceStats.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblSourceStats.Name = "lblSourceStats";
            this.lblSourceStats.Text = "0 ký tự · 0 dòng";
            this.lblSourceStats.TextAlign = ContentAlignment.MiddleLeft;

            // ViewSourceForm
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(920, 620);
            this.Controls.Add(this.tlpRoot);
            this.Font = new Font("Segoe UI", 9.5F);
            this.MinimumSize = new Size(680, 440);
            this.Name = "ViewSourceForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "View HTML Source";

            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.tlpHeader.ResumeLayout(false);
            this.tlpHeader.PerformLayout();
            this.pnlTitleBlock.ResumeLayout(false);
            this.pnlTitleBlock.PerformLayout();
            this.flpActions.ResumeLayout(false);
            this.pnlSourceContainer.ResumeLayout(false);
            this.pnlSourceWrap.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
