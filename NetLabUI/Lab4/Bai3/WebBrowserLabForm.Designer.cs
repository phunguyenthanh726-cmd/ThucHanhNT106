using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

namespace NetLabUI.Lab4.Bai3
{
    partial class WebBrowserLabForm
    {
        private IContainer components = null;

        private TableLayoutPanel tlpRoot = null!;
        private Panel pnlAccent = null!;
        private Panel pnlNavBar = null!;
        private TableLayoutPanel tlpNavBar = null!;
        private Button btnBack = null!;
        private Button btnForward = null!;
        private Button btnReload = null!;
        private Panel pnlUrlBorder = null!;
        private TextBox txtUrl = null!;
        private Button btnLoad = null!;
        private Panel pnlNavSep = null!;

        private Panel pnlToolbar = null!;
        private TableLayoutPanel tlpToolbar = null!;
        private FlowLayoutPanel flpTools = null!;
        private Label lblToolsTag = null!;
        private Button btnViewSource = null!;
        private Button btnDownloadHtml = null!;
        private Button btnDownloadResources = null!;
        private TableLayoutPanel tlpSaveFolder = null!;
        private Label lblSaveFolder = null!;
        private Panel pnlSaveFolderBorder = null!;
        private TextBox txtSaveFolder = null!;
        private Button btnBrowseFolder = null!;
        private Panel pnlToolbarSep = null!;

        private Panel pnlBrowserContainer = null!;
        private Panel pnlBrowserBorder = null!;
        private Panel pnlBrowserHost = null!;
        private WebView2 webView = null!;

        private Panel pnlFooter = null!;
        private TableLayoutPanel tlpFooter = null!;
        private Panel pnlFooterTopSep = null!;
        private TableLayoutPanel tlpFooterContent = null!;
        private Label lblStatus = null!;
        private FlowLayoutPanel flpFooterRight = null!;
        private Label lblResourceStats = null!;
        private ProgressBar pbProgress = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tlpRoot = new TableLayoutPanel();
            pnlAccent = new Panel();
            pnlNavBar = new Panel();
            tlpNavBar = new TableLayoutPanel();
            btnBack = new Button();
            btnForward = new Button();
            btnReload = new Button();
            pnlUrlBorder = new Panel();
            txtUrl = new TextBox();
            btnLoad = new Button();
            pnlNavSep = new Panel();
            pnlToolbar = new Panel();
            tlpToolbar = new TableLayoutPanel();
            flpTools = new FlowLayoutPanel();
            lblToolsTag = new Label();
            btnViewSource = new Button();
            btnDownloadHtml = new Button();
            btnDownloadResources = new Button();
            tlpSaveFolder = new TableLayoutPanel();
            lblSaveFolder = new Label();
            pnlSaveFolderBorder = new Panel();
            txtSaveFolder = new TextBox();
            btnBrowseFolder = new Button();
            pnlToolbarSep = new Panel();
            pnlBrowserContainer = new Panel();
            pnlBrowserBorder = new Panel();
            pnlBrowserHost = new Panel();
            webView = new WebView2();
            pnlFooter = new Panel();
            tlpFooter = new TableLayoutPanel();
            pnlFooterTopSep = new Panel();
            tlpFooterContent = new TableLayoutPanel();
            lblStatus = new Label();
            flpFooterRight = new FlowLayoutPanel();
            lblResourceStats = new Label();
            pbProgress = new ProgressBar();
            tlpRoot.SuspendLayout();
            pnlNavBar.SuspendLayout();
            tlpNavBar.SuspendLayout();
            pnlUrlBorder.SuspendLayout();
            pnlToolbar.SuspendLayout();
            tlpToolbar.SuspendLayout();
            flpTools.SuspendLayout();
            tlpSaveFolder.SuspendLayout();
            pnlSaveFolderBorder.SuspendLayout();
            pnlBrowserContainer.SuspendLayout();
            pnlBrowserBorder.SuspendLayout();
            pnlBrowserHost.SuspendLayout();
            ((ISupportInitialize)webView).BeginInit();
            pnlFooter.SuspendLayout();
            tlpFooter.SuspendLayout();
            tlpFooterContent.SuspendLayout();
            flpFooterRight.SuspendLayout();
            SuspendLayout();
            // 
            // tlpRoot
            // 
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(pnlAccent, 0, 0);
            tlpRoot.Controls.Add(pnlNavBar, 0, 1);
            tlpRoot.Controls.Add(pnlNavSep, 0, 2);
            tlpRoot.Controls.Add(pnlToolbar, 0, 3);
            tlpRoot.Controls.Add(pnlToolbarSep, 0, 4);
            tlpRoot.Controls.Add(pnlBrowserContainer, 0, 5);
            tlpRoot.Controls.Add(pnlFooter, 0, 6);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 7;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 4F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpRoot.Size = new Size(1120, 740);
            tlpRoot.TabIndex = 0;
            // 
            // pnlAccent
            // 
            pnlAccent.BackColor = Color.FromArgb(37, 99, 235);
            pnlAccent.Dock = DockStyle.Fill;
            pnlAccent.Location = new Point(0, 0);
            pnlAccent.Margin = new Padding(0);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(1120, 4);
            pnlAccent.TabIndex = 0;
            // 
            // pnlNavBar
            // 
            pnlNavBar.BackColor = Color.White;
            pnlNavBar.Controls.Add(tlpNavBar);
            pnlNavBar.Dock = DockStyle.Fill;
            pnlNavBar.Location = new Point(0, 4);
            pnlNavBar.Margin = new Padding(0);
            pnlNavBar.Name = "pnlNavBar";
            pnlNavBar.Padding = new Padding(12, 10, 12, 10);
            pnlNavBar.Size = new Size(1120, 58);
            pnlNavBar.TabIndex = 1;
            // 
            // tlpNavBar
            // 
            tlpNavBar.ColumnCount = 5;
            tlpNavBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            tlpNavBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            tlpNavBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            tlpNavBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpNavBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
            tlpNavBar.Controls.Add(btnBack, 0, 0);
            tlpNavBar.Controls.Add(btnForward, 1, 0);
            tlpNavBar.Controls.Add(btnReload, 2, 0);
            tlpNavBar.Controls.Add(pnlUrlBorder, 3, 0);
            tlpNavBar.Controls.Add(btnLoad, 4, 0);
            tlpNavBar.Dock = DockStyle.Fill;
            tlpNavBar.Location = new Point(12, 10);
            tlpNavBar.Margin = new Padding(0);
            tlpNavBar.Name = "tlpNavBar";
            tlpNavBar.RowCount = 1;
            tlpNavBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpNavBar.Size = new Size(1096, 38);
            tlpNavBar.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(248, 250, 252);
            btnBack.Cursor = Cursors.Hand;
            btnBack.Dock = DockStyle.Fill;
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBack.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(51, 65, 85);
            btnBack.Location = new Point(0, 1);
            btnBack.Margin = new Padding(0, 1, 4, 1);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(36, 36);
            btnBack.TabIndex = 0;
            btnBack.Text = "◀";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnForward
            // 
            btnForward.BackColor = Color.FromArgb(248, 250, 252);
            btnForward.Cursor = Cursors.Hand;
            btnForward.Dock = DockStyle.Fill;
            btnForward.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnForward.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnForward.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnForward.FlatStyle = FlatStyle.Flat;
            btnForward.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnForward.ForeColor = Color.FromArgb(51, 65, 85);
            btnForward.Location = new Point(40, 1);
            btnForward.Margin = new Padding(0, 1, 4, 1);
            btnForward.Name = "btnForward";
            btnForward.Size = new Size(36, 36);
            btnForward.TabIndex = 1;
            btnForward.Text = "▶";
            btnForward.UseVisualStyleBackColor = false;
            btnForward.Click += btnForward_Click;
            // 
            // btnReload
            // 
            btnReload.BackColor = Color.FromArgb(248, 250, 252);
            btnReload.Cursor = Cursors.Hand;
            btnReload.Dock = DockStyle.Fill;
            btnReload.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnReload.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnReload.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnReload.FlatStyle = FlatStyle.Flat;
            btnReload.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReload.ForeColor = Color.FromArgb(51, 65, 85);
            btnReload.Location = new Point(80, 1);
            btnReload.Margin = new Padding(0, 1, 8, 1);
            btnReload.Name = "btnReload";
            btnReload.Size = new Size(36, 36);
            btnReload.TabIndex = 2;
            btnReload.Text = "↻";
            btnReload.UseVisualStyleBackColor = false;
            btnReload.Click += btnReload_Click;
            // 
            // pnlUrlBorder
            // 
            pnlUrlBorder.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlUrlBorder.BackColor = Color.FromArgb(248, 250, 252);
            pnlUrlBorder.BorderStyle = BorderStyle.FixedSingle;
            pnlUrlBorder.Controls.Add(txtUrl);
            pnlUrlBorder.Location = new Point(124, 2);
            pnlUrlBorder.Margin = new Padding(0, 0, 10, 0);
            pnlUrlBorder.Name = "pnlUrlBorder";
            pnlUrlBorder.Padding = new Padding(10, 6, 10, 5);
            pnlUrlBorder.Size = new Size(866, 34);
            pnlUrlBorder.TabIndex = 3;
            // 
            // txtUrl
            // 
            txtUrl.BackColor = Color.FromArgb(248, 250, 252);
            txtUrl.BorderStyle = BorderStyle.None;
            txtUrl.Dock = DockStyle.Fill;
            txtUrl.Font = new Font("Consolas", 10F);
            txtUrl.ForeColor = Color.FromArgb(15, 23, 42);
            txtUrl.Location = new Point(10, 6);
            txtUrl.Name = "txtUrl";
            txtUrl.PlaceholderText = "Nhập địa chỉ website (vd: https://uit.edu.vn/)...";
            txtUrl.Size = new Size(844, 20);
            txtUrl.TabIndex = 3;
            txtUrl.Text = "https://uit.edu.vn/";
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.FromArgb(37, 99, 235);
            btnLoad.Cursor = Cursors.Hand;
            btnLoad.Dock = DockStyle.Fill;
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnLoad.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnLoad.ForeColor = Color.White;
            btnLoad.Location = new Point(1000, 1);
            btnLoad.Margin = new Padding(0, 1, 0, 1);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(96, 36);
            btnLoad.TabIndex = 4;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // pnlNavSep
            // 
            pnlNavSep.BackColor = Color.FromArgb(226, 232, 240);
            pnlNavSep.Dock = DockStyle.Fill;
            pnlNavSep.Location = new Point(0, 62);
            pnlNavSep.Margin = new Padding(0);
            pnlNavSep.Name = "pnlNavSep";
            pnlNavSep.Size = new Size(1120, 1);
            pnlNavSep.TabIndex = 2;
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.FromArgb(248, 250, 252);
            pnlToolbar.Controls.Add(tlpToolbar);
            pnlToolbar.Dock = DockStyle.Fill;
            pnlToolbar.Location = new Point(0, 63);
            pnlToolbar.Margin = new Padding(0);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(12, 8, 12, 8);
            pnlToolbar.Size = new Size(1120, 50);
            pnlToolbar.TabIndex = 3;
            // 
            // tlpToolbar
            // 
            tlpToolbar.ColumnCount = 2;
            tlpToolbar.ColumnStyles.Add(new ColumnStyle());
            tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpToolbar.Controls.Add(flpTools, 0, 0);
            tlpToolbar.Controls.Add(tlpSaveFolder, 1, 0);
            tlpToolbar.Dock = DockStyle.Fill;
            tlpToolbar.Location = new Point(12, 8);
            tlpToolbar.Margin = new Padding(0);
            tlpToolbar.Name = "tlpToolbar";
            tlpToolbar.RowCount = 1;
            tlpToolbar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpToolbar.Size = new Size(1096, 34);
            tlpToolbar.TabIndex = 0;
            // 
            // flpTools
            // 
            flpTools.Anchor = AnchorStyles.Left;
            flpTools.AutoSize = true;
            flpTools.Controls.Add(lblToolsTag);
            flpTools.Controls.Add(btnViewSource);
            flpTools.Controls.Add(btnDownloadHtml);
            flpTools.Controls.Add(btnDownloadResources);
            flpTools.Location = new Point(0, 1);
            flpTools.Margin = new Padding(0, 0, 16, 0);
            flpTools.Name = "flpTools";
            flpTools.Size = new Size(541, 32);
            flpTools.TabIndex = 0;
            flpTools.WrapContents = false;
            // 
            // lblToolsTag
            // 
            lblToolsTag.AutoSize = true;
            lblToolsTag.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold);
            lblToolsTag.ForeColor = Color.FromArgb(100, 116, 139);
            lblToolsTag.Location = new Point(0, 8);
            lblToolsTag.Margin = new Padding(0, 8, 10, 0);
            lblToolsTag.Name = "lblToolsTag";
            lblToolsTag.Size = new Size(109, 17);
            lblToolsTag.TabIndex = 0;
            lblToolsTag.Text = "LAB 4 TOOLS";
            // 
            // btnViewSource
            // 
            btnViewSource.BackColor = Color.FromArgb(79, 70, 229);
            btnViewSource.Cursor = Cursors.Hand;
            btnViewSource.FlatAppearance.BorderSize = 0;
            btnViewSource.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 48, 163);
            btnViewSource.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 56, 202);
            btnViewSource.FlatStyle = FlatStyle.Flat;
            btnViewSource.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
            btnViewSource.ForeColor = Color.White;
            btnViewSource.Location = new Point(119, 0);
            btnViewSource.Margin = new Padding(0, 0, 8, 0);
            btnViewSource.Name = "btnViewSource";
            btnViewSource.Size = new Size(112, 32);
            btnViewSource.TabIndex = 5;
            btnViewSource.Text = "View Source";
            btnViewSource.UseVisualStyleBackColor = false;
            btnViewSource.Click += btnViewSource_Click;
            // 
            // btnDownloadHtml
            // 
            btnDownloadHtml.AutoSize = true;
            btnDownloadHtml.BackColor = Color.FromArgb(13, 148, 136);
            btnDownloadHtml.Cursor = Cursors.Hand;
            btnDownloadHtml.FlatAppearance.BorderSize = 0;
            btnDownloadHtml.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 94, 89);
            btnDownloadHtml.FlatAppearance.MouseOverBackColor = Color.FromArgb(15, 118, 110);
            btnDownloadHtml.FlatStyle = FlatStyle.Flat;
            btnDownloadHtml.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
            btnDownloadHtml.ForeColor = Color.White;
            btnDownloadHtml.Location = new Point(239, 0);
            btnDownloadHtml.Margin = new Padding(0, 0, 8, 0);
            btnDownloadHtml.Name = "btnDownloadHtml";
            btnDownloadHtml.Size = new Size(133, 32);
            btnDownloadHtml.TabIndex = 6;
            btnDownloadHtml.Text = "Download HTML";
            btnDownloadHtml.UseVisualStyleBackColor = false;
            btnDownloadHtml.Click += btnDownloadHtml_Click;
            // 
            // btnDownloadResources
            // 
            btnDownloadResources.AutoSize = true;
            btnDownloadResources.BackColor = Color.FromArgb(5, 150, 105);
            btnDownloadResources.Cursor = Cursors.Hand;
            btnDownloadResources.FlatAppearance.BorderSize = 0;
            btnDownloadResources.FlatAppearance.MouseDownBackColor = Color.FromArgb(6, 95, 70);
            btnDownloadResources.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 120, 87);
            btnDownloadResources.FlatStyle = FlatStyle.Flat;
            btnDownloadResources.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
            btnDownloadResources.ForeColor = Color.White;
            btnDownloadResources.Location = new Point(380, 0);
            btnDownloadResources.Margin = new Padding(0);
            btnDownloadResources.Name = "btnDownloadResources";
            btnDownloadResources.Size = new Size(161, 32);
            btnDownloadResources.TabIndex = 7;
            btnDownloadResources.Text = "Download Resources";
            btnDownloadResources.UseVisualStyleBackColor = false;
            btnDownloadResources.Click += btnDownloadResources_Click;
            // 
            // tlpSaveFolder
            // 
            tlpSaveFolder.ColumnCount = 3;
            tlpSaveFolder.ColumnStyles.Add(new ColumnStyle());
            tlpSaveFolder.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSaveFolder.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            tlpSaveFolder.Controls.Add(lblSaveFolder, 0, 0);
            tlpSaveFolder.Controls.Add(pnlSaveFolderBorder, 1, 0);
            tlpSaveFolder.Controls.Add(btnBrowseFolder, 2, 0);
            tlpSaveFolder.Dock = DockStyle.Fill;
            tlpSaveFolder.Location = new Point(557, 0);
            tlpSaveFolder.Margin = new Padding(0);
            tlpSaveFolder.Name = "tlpSaveFolder";
            tlpSaveFolder.RowCount = 1;
            tlpSaveFolder.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSaveFolder.Size = new Size(539, 34);
            tlpSaveFolder.TabIndex = 1;
            // 
            // lblSaveFolder
            // 
            lblSaveFolder.Anchor = AnchorStyles.Left;
            lblSaveFolder.AutoSize = true;
            lblSaveFolder.Font = new Font("Segoe UI Semibold", 8.75F);
            lblSaveFolder.ForeColor = Color.FromArgb(71, 85, 105);
            lblSaveFolder.Location = new Point(0, 7);
            lblSaveFolder.Margin = new Padding(0, 0, 8, 0);
            lblSaveFolder.Name = "lblSaveFolder";
            lblSaveFolder.Size = new Size(59, 20);
            lblSaveFolder.TabIndex = 0;
            lblSaveFolder.Text = "Lưu tại:";
            // 
            // pnlSaveFolderBorder
            // 
            pnlSaveFolderBorder.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlSaveFolderBorder.BackColor = Color.White;
            pnlSaveFolderBorder.BorderStyle = BorderStyle.FixedSingle;
            pnlSaveFolderBorder.Controls.Add(txtSaveFolder);
            pnlSaveFolderBorder.Location = new Point(67, 2);
            pnlSaveFolderBorder.Margin = new Padding(0, 0, 6, 0);
            pnlSaveFolderBorder.Name = "pnlSaveFolderBorder";
            pnlSaveFolderBorder.Padding = new Padding(7, 4, 7, 3);
            pnlSaveFolderBorder.Size = new Size(426, 30);
            pnlSaveFolderBorder.TabIndex = 1;
            // 
            // txtSaveFolder
            // 
            txtSaveFolder.BackColor = Color.White;
            txtSaveFolder.BorderStyle = BorderStyle.None;
            txtSaveFolder.Dock = DockStyle.Fill;
            txtSaveFolder.Font = new Font("Consolas", 9F);
            txtSaveFolder.ForeColor = Color.FromArgb(30, 41, 59);
            txtSaveFolder.Location = new Point(7, 4);
            txtSaveFolder.Name = "txtSaveFolder";
            txtSaveFolder.PlaceholderText = "Thư mục lưu HTML / ảnh...";
            txtSaveFolder.ReadOnly = true;
            txtSaveFolder.Size = new Size(410, 18);
            txtSaveFolder.TabIndex = 8;
            // 
            // btnBrowseFolder
            // 
            btnBrowseFolder.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnBrowseFolder.BackColor = Color.White;
            btnBrowseFolder.Cursor = Cursors.Hand;
            btnBrowseFolder.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBrowseFolder.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnBrowseFolder.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnBrowseFolder.FlatStyle = FlatStyle.Flat;
            btnBrowseFolder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBrowseFolder.ForeColor = Color.FromArgb(51, 65, 85);
            btnBrowseFolder.Location = new Point(499, 2);
            btnBrowseFolder.Margin = new Padding(0);
            btnBrowseFolder.Name = "btnBrowseFolder";
            btnBrowseFolder.Size = new Size(40, 30);
            btnBrowseFolder.TabIndex = 9;
            btnBrowseFolder.Text = "...";
            btnBrowseFolder.UseVisualStyleBackColor = false;
            btnBrowseFolder.Click += btnBrowseFolder_Click;
            // 
            // pnlToolbarSep
            // 
            pnlToolbarSep.BackColor = Color.FromArgb(226, 232, 240);
            pnlToolbarSep.Dock = DockStyle.Fill;
            pnlToolbarSep.Location = new Point(0, 113);
            pnlToolbarSep.Margin = new Padding(0);
            pnlToolbarSep.Name = "pnlToolbarSep";
            pnlToolbarSep.Size = new Size(1120, 1);
            pnlToolbarSep.TabIndex = 4;
            // 
            // pnlBrowserContainer
            // 
            pnlBrowserContainer.BackColor = Color.FromArgb(241, 245, 249);
            pnlBrowserContainer.Controls.Add(pnlBrowserBorder);
            pnlBrowserContainer.Dock = DockStyle.Fill;
            pnlBrowserContainer.Location = new Point(0, 114);
            pnlBrowserContainer.Margin = new Padding(0);
            pnlBrowserContainer.Name = "pnlBrowserContainer";
            pnlBrowserContainer.Padding = new Padding(12);
            pnlBrowserContainer.Size = new Size(1120, 590);
            pnlBrowserContainer.TabIndex = 5;
            // 
            // pnlBrowserBorder
            // 
            pnlBrowserBorder.BackColor = Color.FromArgb(203, 213, 225);
            pnlBrowserBorder.Controls.Add(pnlBrowserHost);
            pnlBrowserBorder.Dock = DockStyle.Fill;
            pnlBrowserBorder.Location = new Point(12, 12);
            pnlBrowserBorder.Name = "pnlBrowserBorder";
            pnlBrowserBorder.Padding = new Padding(1);
            pnlBrowserBorder.Size = new Size(1096, 566);
            pnlBrowserBorder.TabIndex = 0;
            // 
            // pnlBrowserHost
            // 
            pnlBrowserHost.BackColor = Color.White;
            pnlBrowserHost.Controls.Add(webView);
            pnlBrowserHost.Dock = DockStyle.Fill;
            pnlBrowserHost.Location = new Point(1, 1);
            pnlBrowserHost.Name = "pnlBrowserHost";
            pnlBrowserHost.Size = new Size(1094, 564);
            pnlBrowserHost.TabIndex = 0;
            // 
            // webView
            // 
            webView.AllowExternalDrop = true;
            webView.CreationProperties = null;
            webView.DefaultBackgroundColor = Color.White;
            webView.Dock = DockStyle.Fill;
            webView.Location = new Point(0, 0);
            webView.Name = "webView";
            webView.Size = new Size(1094, 564);
            webView.TabIndex = 10;
            webView.ZoomFactor = 1D;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(tlpFooter);
            pnlFooter.Dock = DockStyle.Fill;
            pnlFooter.Location = new Point(0, 704);
            pnlFooter.Margin = new Padding(0);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1120, 36);
            pnlFooter.TabIndex = 6;
            // 
            // tlpFooter
            // 
            tlpFooter.ColumnCount = 1;
            tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFooter.Controls.Add(pnlFooterTopSep, 0, 0);
            tlpFooter.Controls.Add(tlpFooterContent, 0, 1);
            tlpFooter.Dock = DockStyle.Fill;
            tlpFooter.Location = new Point(0, 0);
            tlpFooter.Margin = new Padding(0);
            tlpFooter.Name = "tlpFooter";
            tlpFooter.RowCount = 2;
            tlpFooter.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tlpFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpFooter.Size = new Size(1120, 36);
            tlpFooter.TabIndex = 0;
            // 
            // pnlFooterTopSep
            // 
            pnlFooterTopSep.BackColor = Color.FromArgb(226, 232, 240);
            pnlFooterTopSep.Dock = DockStyle.Fill;
            pnlFooterTopSep.Location = new Point(0, 0);
            pnlFooterTopSep.Margin = new Padding(0);
            pnlFooterTopSep.Name = "pnlFooterTopSep";
            pnlFooterTopSep.Size = new Size(1120, 1);
            pnlFooterTopSep.TabIndex = 0;
            // 
            // tlpFooterContent
            // 
            tlpFooterContent.ColumnCount = 2;
            tlpFooterContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFooterContent.ColumnStyles.Add(new ColumnStyle());
            tlpFooterContent.Controls.Add(lblStatus, 0, 0);
            tlpFooterContent.Controls.Add(flpFooterRight, 1, 0);
            tlpFooterContent.Dock = DockStyle.Fill;
            tlpFooterContent.Location = new Point(0, 1);
            tlpFooterContent.Margin = new Padding(0);
            tlpFooterContent.Name = "tlpFooterContent";
            tlpFooterContent.Padding = new Padding(12, 0, 12, 0);
            tlpFooterContent.RowCount = 1;
            tlpFooterContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpFooterContent.Size = new Size(1120, 35);
            tlpFooterContent.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Franklin Gothic Book", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblStatus.Location = new Point(15, 7);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(373, 20);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Sẵn sàng — Nhập URL và nhấn Load để duyệt web";
            // 
            // flpFooterRight
            // 
            flpFooterRight.Anchor = AnchorStyles.Right;
            flpFooterRight.AutoSize = true;
            flpFooterRight.Controls.Add(lblResourceStats);
            flpFooterRight.Controls.Add(pbProgress);
            flpFooterRight.Location = new Point(804, 7);
            flpFooterRight.Margin = new Padding(12, 0, 0, 0);
            flpFooterRight.Name = "flpFooterRight";
            flpFooterRight.Size = new Size(304, 20);
            flpFooterRight.TabIndex = 1;
            flpFooterRight.WrapContents = false;
            // 
            // lblResourceStats
            // 
            lblResourceStats.AutoSize = true;
            lblResourceStats.Font = new Font("Consolas", 8.5F);
            lblResourceStats.ForeColor = Color.FromArgb(100, 116, 139);
            lblResourceStats.Location = new Point(0, 2);
            lblResourceStats.Margin = new Padding(0, 2, 12, 0);
            lblResourceStats.Name = "lblResourceStats";
            lblResourceStats.Size = new Size(112, 18);
            lblResourceStats.TabIndex = 0;
            lblResourceStats.Text = "Tài nguyên: 0";
            // 
            // pbProgress
            // 
            pbProgress.Location = new Point(124, 1);
            pbProgress.Margin = new Padding(0, 1, 0, 0);
            pbProgress.Name = "pbProgress";
            pbProgress.Size = new Size(180, 16);
            pbProgress.TabIndex = 11;
            // 
            // WebBrowserLabForm
            // 
            AcceptButton = btnLoad;
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1120, 740);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(900, 600);
            Name = "WebBrowserLabForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lab 4 · Bài 3 — Mini Web Browser & Downloader";
            tlpRoot.ResumeLayout(false);
            pnlNavBar.ResumeLayout(false);
            tlpNavBar.ResumeLayout(false);
            pnlUrlBorder.ResumeLayout(false);
            pnlUrlBorder.PerformLayout();
            pnlToolbar.ResumeLayout(false);
            tlpToolbar.ResumeLayout(false);
            tlpToolbar.PerformLayout();
            flpTools.ResumeLayout(false);
            flpTools.PerformLayout();
            tlpSaveFolder.ResumeLayout(false);
            tlpSaveFolder.PerformLayout();
            pnlSaveFolderBorder.ResumeLayout(false);
            pnlSaveFolderBorder.PerformLayout();
            pnlBrowserContainer.ResumeLayout(false);
            pnlBrowserBorder.ResumeLayout(false);
            pnlBrowserHost.ResumeLayout(false);
            ((ISupportInitialize)webView).EndInit();
            pnlFooter.ResumeLayout(false);
            tlpFooter.ResumeLayout(false);
            tlpFooterContent.ResumeLayout(false);
            tlpFooterContent.PerformLayout();
            flpFooterRight.ResumeLayout(false);
            flpFooterRight.PerformLayout();
            ResumeLayout(false);
        }
    }
}
