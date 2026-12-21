using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NetLabUI.HTTP
{
    partial class HttpClientLabForm
    {
        private IContainer components = null;

        private TableLayoutPanel tlpRoot = null!;
        private Panel pnlAccent = null!;
        private Panel pnlHeader = null!;
        private TableLayoutPanel tlpHeader = null!;
        private Panel pnlTitleBlock = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Label lblApiBadge = null!;
        private Panel pnlHeaderSep = null!;

        private TableLayoutPanel tlpContent = null!;
        private Panel pnlRequestBarBorder = null!;
        private Panel pnlRequestBar = null!;
        private TableLayoutPanel tlpRequestBar = null!;
        private ComboBox cboMethod = null!;
        private Panel pnlUrlBorder = null!;
        private TextBox txtUrl = null!;
        private Button btnSend = null!;
        private Button btnDownloadFile = null!;
        private Button btnClear = null!;

        private SplitContainer splitMain = null!;

        // Request Config Card
        private Panel pnlReqConfigBorder = null!;
        private Panel pnlReqConfig = null!;
        private TabControl tabRequest = null!;

        private TabPage tpRequestBody = null!;
        private TableLayoutPanel tlpBodyPage = null!;
        private TableLayoutPanel tlpBodyTop = null!;
        private Label lblContentType = null!;
        private ComboBox cboContentType = null!;
        private Label lblBodyHint = null!;
        private Panel pnlBodyEditorWrap = null!;
        private RichTextBox rtbRequestBody = null!;

        private TabPage tpRequestHeaders = null!;
        private TableLayoutPanel tlpReqOptions = null!;
        private TableLayoutPanel tlpReqStdOptions = null!;
        private Label lblUserAgent = null!;
        private TextBox txtUserAgent = null!;
        private Label lblAccept = null!;
        private TextBox txtAccept = null!;
        private FlowLayoutPanel flpRedirectTimeout = null!;
        private CheckBox chkAutoRedirect = null!;
        private Label lblTimeout = null!;
        private NumericUpDown nudTimeout = null!;
        private TableLayoutPanel tlpReqCustomHeaders = null!;
        private Label lblCustomHeaders = null!;
        private Panel pnlCustomHeadersBorder = null!;
        private TextBox txtCustomHeaders = null!;

        private TabPage tpDownloadFile = null!;
        private TableLayoutPanel tlpDownload = null!;
        private Label lblSavePath = null!;
        private TableLayoutPanel tlpSaveRow = null!;
        private Panel pnlSavePathBorder = null!;
        private TextBox txtSavePath = null!;
        private Button btnBrowseSave = null!;
        private Label lblDownloadHint = null!;

        // Response Inspector Card
        private Panel pnlRespBorder = null!;
        private TableLayoutPanel tlpRespCard = null!;
        private Panel pnlRespMeta = null!;
        private FlowLayoutPanel flpRespMeta = null!;
        private Label lblRespSection = null!;
        private Label lblStatusBadge = null!;
        private Label lblServer = null!;
        private Label lblRespContentType = null!;
        private Label lblContentLength = null!;
        private Label lblElapsedTime = null!;
        private Panel pnlRespMetaSep = null!;

        private TabControl tabResponse = null!;
        private TabPage tpRespBody = null!;
        private Panel pnlRespBodyWrap = null!;
        private RichTextBox rtbResponseBody = null!;

        private TabPage tpRespHeaders = null!;
        private DataGridView dgvResponseHeaders = null!;
        private DataGridViewTextBoxColumn colHeaderIndex = null!;
        private DataGridViewTextBoxColumn colHeaderName = null!;
        private DataGridViewTextBoxColumn colHeaderValue = null!;

        private TabPage tpRespCookies = null!;
        private DataGridView dgvCookies = null!;
        private DataGridViewTextBoxColumn colCookieName = null!;
        private DataGridViewTextBoxColumn colCookieValue = null!;
        private DataGridViewTextBoxColumn colCookieDomain = null!;
        private DataGridViewTextBoxColumn colCookiePath = null!;
        private DataGridViewTextBoxColumn colCookieExpires = null!;

        private TabPage tpWebPreview = null!;
        public Panel pnlWebPreviewHost = null!;
        private Label lblWebPreviewPlaceholder = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            tlpRoot = new TableLayoutPanel();
            pnlAccent = new Panel();
            pnlHeader = new Panel();
            tlpHeader = new TableLayoutPanel();
            pnlTitleBlock = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            lblApiBadge = new Label();
            pnlHeaderSep = new Panel();
            tlpContent = new TableLayoutPanel();
            pnlRequestBarBorder = new Panel();
            pnlRequestBar = new Panel();
            tlpRequestBar = new TableLayoutPanel();
            cboMethod = new ComboBox();
            pnlUrlBorder = new Panel();
            txtUrl = new TextBox();
            btnSend = new Button();
            btnDownloadFile = new Button();
            btnClear = new Button();
            splitMain = new SplitContainer();
            pnlReqConfigBorder = new Panel();
            pnlReqConfig = new Panel();
            tabRequest = new TabControl();
            tpRequestBody = new TabPage();
            tlpBodyPage = new TableLayoutPanel();
            tlpBodyTop = new TableLayoutPanel();
            lblContentType = new Label();
            cboContentType = new ComboBox();
            lblBodyHint = new Label();
            pnlBodyEditorWrap = new Panel();
            rtbRequestBody = new RichTextBox();
            tpRequestHeaders = new TabPage();
            tlpReqOptions = new TableLayoutPanel();
            tlpReqStdOptions = new TableLayoutPanel();
            lblUserAgent = new Label();
            txtUserAgent = new TextBox();
            lblAccept = new Label();
            txtAccept = new TextBox();
            flpRedirectTimeout = new FlowLayoutPanel();
            chkAutoRedirect = new CheckBox();
            lblTimeout = new Label();
            nudTimeout = new NumericUpDown();
            tlpReqCustomHeaders = new TableLayoutPanel();
            lblCustomHeaders = new Label();
            pnlCustomHeadersBorder = new Panel();
            txtCustomHeaders = new TextBox();
            tpDownloadFile = new TabPage();
            tlpDownload = new TableLayoutPanel();
            lblSavePath = new Label();
            tlpSaveRow = new TableLayoutPanel();
            pnlSavePathBorder = new Panel();
            txtSavePath = new TextBox();
            btnBrowseSave = new Button();
            lblDownloadHint = new Label();
            pnlRespBorder = new Panel();
            tlpRespCard = new TableLayoutPanel();
            pnlRespMeta = new Panel();
            flpRespMeta = new FlowLayoutPanel();
            lblRespSection = new Label();
            lblStatusBadge = new Label();
            lblServer = new Label();
            lblRespContentType = new Label();
            lblContentLength = new Label();
            lblElapsedTime = new Label();
            pnlRespMetaSep = new Panel();
            tabResponse = new TabControl();
            tpRespBody = new TabPage();
            pnlRespBodyWrap = new Panel();
            rtbResponseBody = new RichTextBox();
            tpRespHeaders = new TabPage();
            dgvResponseHeaders = new DataGridView();
            colHeaderIndex = new DataGridViewTextBoxColumn();
            colHeaderName = new DataGridViewTextBoxColumn();
            colHeaderValue = new DataGridViewTextBoxColumn();
            tpRespCookies = new TabPage();
            dgvCookies = new DataGridView();
            colCookieName = new DataGridViewTextBoxColumn();
            colCookieValue = new DataGridViewTextBoxColumn();
            colCookieDomain = new DataGridViewTextBoxColumn();
            colCookiePath = new DataGridViewTextBoxColumn();
            colCookieExpires = new DataGridViewTextBoxColumn();
            tpWebPreview = new TabPage();
            pnlWebPreviewHost = new Panel();
            lblWebPreviewPlaceholder = new Label();
            tlpRoot.SuspendLayout();
            pnlHeader.SuspendLayout();
            tlpHeader.SuspendLayout();
            pnlTitleBlock.SuspendLayout();
            tlpContent.SuspendLayout();
            pnlRequestBarBorder.SuspendLayout();
            pnlRequestBar.SuspendLayout();
            tlpRequestBar.SuspendLayout();
            pnlUrlBorder.SuspendLayout();
            ((ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            pnlReqConfigBorder.SuspendLayout();
            pnlReqConfig.SuspendLayout();
            tabRequest.SuspendLayout();
            tpRequestBody.SuspendLayout();
            tlpBodyPage.SuspendLayout();
            tlpBodyTop.SuspendLayout();
            pnlBodyEditorWrap.SuspendLayout();
            tpRequestHeaders.SuspendLayout();
            tlpReqOptions.SuspendLayout();
            tlpReqStdOptions.SuspendLayout();
            flpRedirectTimeout.SuspendLayout();
            ((ISupportInitialize)nudTimeout).BeginInit();
            tlpReqCustomHeaders.SuspendLayout();
            pnlCustomHeadersBorder.SuspendLayout();
            tpDownloadFile.SuspendLayout();
            tlpDownload.SuspendLayout();
            tlpSaveRow.SuspendLayout();
            pnlSavePathBorder.SuspendLayout();
            pnlRespBorder.SuspendLayout();
            tlpRespCard.SuspendLayout();
            pnlRespMeta.SuspendLayout();
            flpRespMeta.SuspendLayout();
            tabResponse.SuspendLayout();
            tpRespBody.SuspendLayout();
            pnlRespBodyWrap.SuspendLayout();
            tpRespHeaders.SuspendLayout();
            ((ISupportInitialize)dgvResponseHeaders).BeginInit();
            tpRespCookies.SuspendLayout();
            ((ISupportInitialize)dgvCookies).BeginInit();
            tpWebPreview.SuspendLayout();
            pnlWebPreviewHost.SuspendLayout();
            SuspendLayout();
            // 
            // tlpRoot
            // 
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(pnlAccent, 0, 0);
            tlpRoot.Controls.Add(pnlHeader, 0, 1);
            tlpRoot.Controls.Add(pnlHeaderSep, 0, 2);
            tlpRoot.Controls.Add(tlpContent, 0, 3);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 4;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 4F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Size = new Size(1060, 720);
            tlpRoot.TabIndex = 0;
            // 
            // pnlAccent
            // 
            pnlAccent.BackColor = Color.FromArgb(79, 70, 229);
            pnlAccent.Dock = DockStyle.Fill;
            pnlAccent.Location = new Point(0, 0);
            pnlAccent.Margin = new Padding(0);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(1060, 4);
            pnlAccent.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(tlpHeader);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(0, 4);
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(16, 8, 16, 8);
            pnlHeader.Size = new Size(1060, 62);
            pnlHeader.TabIndex = 1;
            // 
            // tlpHeader
            // 
            tlpHeader.ColumnCount = 2;
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle());
            tlpHeader.Controls.Add(pnlTitleBlock, 0, 0);
            tlpHeader.Controls.Add(lblApiBadge, 1, 0);
            tlpHeader.Dock = DockStyle.Fill;
            tlpHeader.Location = new Point(16, 8);
            tlpHeader.Margin = new Padding(0);
            tlpHeader.Name = "tlpHeader";
            tlpHeader.RowCount = 1;
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpHeader.Size = new Size(1028, 46);
            tlpHeader.TabIndex = 0;
            // 
            // pnlTitleBlock
            // 
            pnlTitleBlock.Controls.Add(lblSubtitle);
            pnlTitleBlock.Controls.Add(lblTitle);
            pnlTitleBlock.Dock = DockStyle.Fill;
            pnlTitleBlock.Location = new Point(0, 0);
            pnlTitleBlock.Margin = new Padding(0);
            pnlTitleBlock.Name = "pnlTitleBlock";
            pnlTitleBlock.Size = new Size(761, 46);
            pnlTitleBlock.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 8.75F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(1, 26);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(524, 20);
            lblSubtitle.TabIndex = 0;
            lblSubtitle.Text = "Thực hành GET / POST, Headers, Cookies, Download File & WebView2 với HttpClient (Chương 4)";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(0, 1);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(252, 30);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "HTTP Web Client Studio";
            // 
            // lblApiBadge
            // 
            lblApiBadge.Anchor = AnchorStyles.Right;
            lblApiBadge.BackColor = Color.FromArgb(238, 242, 255);
            lblApiBadge.Font = new Font("Consolas", 9F, FontStyle.Bold);
            lblApiBadge.ForeColor = Color.FromArgb(79, 70, 229);
            lblApiBadge.Location = new Point(884, 9);
            lblApiBadge.Margin = new Padding(12, 0, 0, 0);
            lblApiBadge.Name = "lblApiBadge";
            lblApiBadge.Size = new Size(144, 28);
            lblApiBadge.TabIndex = 1;
            lblApiBadge.Text = "HttpClient · .NET 8";
            lblApiBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlHeaderSep
            // 
            pnlHeaderSep.BackColor = Color.FromArgb(226, 232, 240);
            pnlHeaderSep.Dock = DockStyle.Fill;
            pnlHeaderSep.Location = new Point(0, 66);
            pnlHeaderSep.Margin = new Padding(0);
            pnlHeaderSep.Name = "pnlHeaderSep";
            pnlHeaderSep.Size = new Size(1060, 1);
            pnlHeaderSep.TabIndex = 2;
            // 
            // tlpContent
            // 
            tlpContent.BackColor = Color.FromArgb(241, 245, 249);
            tlpContent.ColumnCount = 1;
            tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpContent.Controls.Add(pnlRequestBarBorder, 0, 0);
            tlpContent.Controls.Add(splitMain, 0, 1);
            tlpContent.Dock = DockStyle.Fill;
            tlpContent.Location = new Point(0, 67);
            tlpContent.Margin = new Padding(0);
            tlpContent.Name = "tlpContent";
            tlpContent.Padding = new Padding(14, 12, 14, 14);
            tlpContent.RowCount = 2;
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpContent.Size = new Size(1060, 653);
            tlpContent.TabIndex = 3;
            // 
            // pnlRequestBarBorder
            // 
            pnlRequestBarBorder.BackColor = Color.FromArgb(203, 213, 225);
            pnlRequestBarBorder.Controls.Add(pnlRequestBar);
            pnlRequestBarBorder.Dock = DockStyle.Fill;
            pnlRequestBarBorder.Location = new Point(14, 12);
            pnlRequestBarBorder.Margin = new Padding(0, 0, 0, 10);
            pnlRequestBarBorder.Name = "pnlRequestBarBorder";
            pnlRequestBarBorder.Padding = new Padding(1);
            pnlRequestBarBorder.Size = new Size(1032, 56);
            pnlRequestBarBorder.TabIndex = 0;
            // 
            // pnlRequestBar
            // 
            pnlRequestBar.BackColor = Color.White;
            pnlRequestBar.Controls.Add(tlpRequestBar);
            pnlRequestBar.Dock = DockStyle.Fill;
            pnlRequestBar.Location = new Point(1, 1);
            pnlRequestBar.Name = "pnlRequestBar";
            pnlRequestBar.Padding = new Padding(10, 8, 10, 8);
            pnlRequestBar.Size = new Size(1030, 54);
            pnlRequestBar.TabIndex = 0;
            // 
            // tlpRequestBar
            // 
            tlpRequestBar.ColumnCount = 5;
            tlpRequestBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            tlpRequestBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRequestBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpRequestBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 134F));
            tlpRequestBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82F));
            tlpRequestBar.Controls.Add(cboMethod, 0, 0);
            tlpRequestBar.Controls.Add(pnlUrlBorder, 1, 0);
            tlpRequestBar.Controls.Add(btnSend, 2, 0);
            tlpRequestBar.Controls.Add(btnDownloadFile, 3, 0);
            tlpRequestBar.Controls.Add(btnClear, 4, 0);
            tlpRequestBar.Dock = DockStyle.Fill;
            tlpRequestBar.Location = new Point(10, 8);
            tlpRequestBar.Margin = new Padding(0);
            tlpRequestBar.Name = "tlpRequestBar";
            tlpRequestBar.RowCount = 1;
            tlpRequestBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRequestBar.Size = new Size(1010, 38);
            tlpRequestBar.TabIndex = 0;
            // 
            // cboMethod
            // 
            cboMethod.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboMethod.BackColor = Color.FromArgb(248, 250, 252);
            cboMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMethod.Font = new Font("Consolas", 10F, FontStyle.Bold);
            cboMethod.ForeColor = Color.FromArgb(79, 70, 229);
            cboMethod.FormattingEnabled = true;
            cboMethod.Items.AddRange(new object[] { "GET", "POST", "HEAD", "PUT", "DELETE", "OPTIONS" });
            cboMethod.Location = new Point(0, 5);
            cboMethod.Margin = new Padding(0, 0, 8, 0);
            cboMethod.Name = "cboMethod";
            cboMethod.Size = new Size(104, 28);
            cboMethod.TabIndex = 1;
            // 
            // pnlUrlBorder
            // 
            pnlUrlBorder.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlUrlBorder.BackColor = Color.FromArgb(248, 250, 252);
            pnlUrlBorder.BorderStyle = BorderStyle.FixedSingle;
            pnlUrlBorder.Controls.Add(txtUrl);
            pnlUrlBorder.Location = new Point(112, 3);
            pnlUrlBorder.Margin = new Padding(0, 0, 10, 0);
            pnlUrlBorder.Name = "pnlUrlBorder";
            pnlUrlBorder.Padding = new Padding(8, 5, 8, 4);
            pnlUrlBorder.Size = new Size(542, 32);
            pnlUrlBorder.TabIndex = 2;
            // 
            // txtUrl
            // 
            txtUrl.BackColor = Color.FromArgb(248, 250, 252);
            txtUrl.BorderStyle = BorderStyle.None;
            txtUrl.Dock = DockStyle.Fill;
            txtUrl.Font = new Font("Consolas", 10F);
            txtUrl.ForeColor = Color.FromArgb(15, 23, 42);
            txtUrl.Location = new Point(8, 5);
            txtUrl.Name = "txtUrl";
            txtUrl.PlaceholderText = "Nhập URL (vd: https://uit.edu.vn hoặc http://localhost:8080/)";
            txtUrl.Size = new Size(524, 20);
            txtUrl.TabIndex = 2;
            txtUrl.Text = "http://uit.edu.vn";
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.FromArgb(79, 70, 229);
            btnSend.Cursor = Cursors.Hand;
            btnSend.Dock = DockStyle.Fill;
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 48, 163);
            btnSend.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 56, 202);
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(664, 1);
            btnSend.Margin = new Padding(0, 1, 8, 1);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(122, 36);
            btnSend.TabIndex = 3;
            btnSend.Text = "Send Request";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // btnDownloadFile
            // 
            btnDownloadFile.BackColor = Color.FromArgb(13, 148, 136);
            btnDownloadFile.Cursor = Cursors.Hand;
            btnDownloadFile.Dock = DockStyle.Fill;
            btnDownloadFile.FlatAppearance.BorderSize = 0;
            btnDownloadFile.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 94, 89);
            btnDownloadFile.FlatAppearance.MouseOverBackColor = Color.FromArgb(15, 118, 110);
            btnDownloadFile.FlatStyle = FlatStyle.Flat;
            btnDownloadFile.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            btnDownloadFile.ForeColor = Color.White;
            btnDownloadFile.Location = new Point(794, 1);
            btnDownloadFile.Margin = new Padding(0, 1, 8, 1);
            btnDownloadFile.Name = "btnDownloadFile";
            btnDownloadFile.Size = new Size(126, 36);
            btnDownloadFile.TabIndex = 4;
            btnDownloadFile.Text = "Download File";
            btnDownloadFile.UseVisualStyleBackColor = false;
            btnDownloadFile.Click += btnDownloadFile_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(248, 250, 252);
            btnClear.Cursor = Cursors.Hand;
            btnClear.Dock = DockStyle.Fill;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClear.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(51, 65, 85);
            btnClear.Location = new Point(928, 1);
            btnClear.Margin = new Padding(0, 1, 0, 1);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(82, 36);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // splitMain
            // 
            splitMain.BackColor = Color.FromArgb(241, 245, 249);
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(14, 78);
            splitMain.Margin = new Padding(0);
            splitMain.Name = "splitMain";
            splitMain.Orientation = Orientation.Horizontal;
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(pnlReqConfigBorder);
            splitMain.Panel1MinSize = 148;
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(pnlRespBorder);
            splitMain.Panel2MinSize = 240;
            splitMain.Size = new Size(1032, 561);
            splitMain.SplitterDistance = 190;
            splitMain.SplitterWidth = 8;
            splitMain.TabIndex = 6;
            // 
            // pnlReqConfigBorder
            // 
            pnlReqConfigBorder.BackColor = Color.FromArgb(226, 232, 240);
            pnlReqConfigBorder.Controls.Add(pnlReqConfig);
            pnlReqConfigBorder.Dock = DockStyle.Fill;
            pnlReqConfigBorder.Location = new Point(0, 0);
            pnlReqConfigBorder.Name = "pnlReqConfigBorder";
            pnlReqConfigBorder.Padding = new Padding(1);
            pnlReqConfigBorder.Size = new Size(1032, 190);
            pnlReqConfigBorder.TabIndex = 0;
            // 
            // pnlReqConfig
            // 
            pnlReqConfig.BackColor = Color.White;
            pnlReqConfig.Controls.Add(tabRequest);
            pnlReqConfig.Dock = DockStyle.Fill;
            pnlReqConfig.Location = new Point(1, 1);
            pnlReqConfig.Name = "pnlReqConfig";
            pnlReqConfig.Size = new Size(1030, 188);
            pnlReqConfig.TabIndex = 0;
            // 
            // tabRequest
            // 
            tabRequest.Controls.Add(tpRequestBody);
            tabRequest.Controls.Add(tpRequestHeaders);
            tabRequest.Controls.Add(tpDownloadFile);
            tabRequest.Dock = DockStyle.Fill;
            tabRequest.Font = new Font("Segoe UI Semibold", 9F);
            tabRequest.ItemSize = new Size(140, 28);
            tabRequest.Location = new Point(0, 0);
            tabRequest.Name = "tabRequest";
            tabRequest.Padding = new Point(14, 5);
            tabRequest.SelectedIndex = 0;
            tabRequest.Size = new Size(1030, 188);
            tabRequest.TabIndex = 7;
            // 
            // tpRequestBody
            // 
            tpRequestBody.BackColor = Color.White;
            tpRequestBody.Controls.Add(tlpBodyPage);
            tpRequestBody.Font = new Font("Segoe UI", 9.5F);
            tpRequestBody.Location = new Point(4, 32);
            tpRequestBody.Name = "tpRequestBody";
            tpRequestBody.Padding = new Padding(10);
            tpRequestBody.Size = new Size(1022, 152);
            tpRequestBody.TabIndex = 0;
            tpRequestBody.Text = "Body (POST / Upload)";
            // 
            // tlpBodyPage
            // 
            tlpBodyPage.ColumnCount = 1;
            tlpBodyPage.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBodyPage.Controls.Add(tlpBodyTop, 0, 0);
            tlpBodyPage.Controls.Add(pnlBodyEditorWrap, 0, 1);
            tlpBodyPage.Dock = DockStyle.Fill;
            tlpBodyPage.Location = new Point(10, 10);
            tlpBodyPage.Margin = new Padding(0);
            tlpBodyPage.Name = "tlpBodyPage";
            tlpBodyPage.RowCount = 2;
            tlpBodyPage.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpBodyPage.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBodyPage.Size = new Size(1002, 132);
            tlpBodyPage.TabIndex = 0;
            // 
            // tlpBodyTop
            // 
            tlpBodyTop.ColumnCount = 3;
            tlpBodyTop.ColumnStyles.Add(new ColumnStyle());
            tlpBodyTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 270F));
            tlpBodyTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBodyTop.Controls.Add(lblContentType, 0, 0);
            tlpBodyTop.Controls.Add(cboContentType, 1, 0);
            tlpBodyTop.Controls.Add(lblBodyHint, 2, 0);
            tlpBodyTop.Dock = DockStyle.Fill;
            tlpBodyTop.Location = new Point(0, 0);
            tlpBodyTop.Margin = new Padding(0, 0, 0, 6);
            tlpBodyTop.Name = "tlpBodyTop";
            tlpBodyTop.RowCount = 1;
            tlpBodyTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBodyTop.Size = new Size(1002, 30);
            tlpBodyTop.TabIndex = 0;
            // 
            // lblContentType
            // 
            lblContentType.Anchor = AnchorStyles.Left;
            lblContentType.AutoSize = true;
            lblContentType.Font = new Font("Segoe UI Semibold", 8.75F);
            lblContentType.ForeColor = Color.FromArgb(71, 85, 105);
            lblContentType.Location = new Point(0, 5);
            lblContentType.Margin = new Padding(0, 0, 8, 0);
            lblContentType.Name = "lblContentType";
            lblContentType.Size = new Size(104, 20);
            lblContentType.TabIndex = 0;
            lblContentType.Text = "Content-Type:";
            // 
            // cboContentType
            // 
            cboContentType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboContentType.Font = new Font("Consolas", 9F);
            cboContentType.ForeColor = Color.FromArgb(30, 41, 59);
            cboContentType.FormattingEnabled = true;
            cboContentType.Items.AddRange(new object[] { "application/x-www-form-urlencoded", "application/json", "text/plain; charset=utf-8" });
            cboContentType.Location = new Point(112, 2);
            cboContentType.Margin = new Padding(0, 0, 12, 0);
            cboContentType.Name = "cboContentType";
            cboContentType.Size = new Size(258, 26);
            cboContentType.TabIndex = 8;
            cboContentType.Text = "application/x-www-form-urlencoded";
            // 
            // lblBodyHint
            // 
            lblBodyHint.Anchor = AnchorStyles.Left;
            lblBodyHint.AutoSize = true;
            lblBodyHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblBodyHint.ForeColor = Color.FromArgb(148, 163, 184);
            lblBodyHint.Location = new Point(385, 5);
            lblBodyHint.Name = "lblBodyHint";
            lblBodyHint.Size = new Size(518, 20);
            lblBodyHint.TabIndex = 9;
            lblBodyHint.Text = "Dữ liệu gửi lên trong HTTP POST / Upload (vd: myField=some+text hoặc JSON)";
            // 
            // pnlBodyEditorWrap
            // 
            pnlBodyEditorWrap.BackColor = Color.FromArgb(15, 23, 42);
            pnlBodyEditorWrap.Controls.Add(rtbRequestBody);
            pnlBodyEditorWrap.Dock = DockStyle.Fill;
            pnlBodyEditorWrap.Location = new Point(0, 36);
            pnlBodyEditorWrap.Margin = new Padding(0);
            pnlBodyEditorWrap.Name = "pnlBodyEditorWrap";
            pnlBodyEditorWrap.Padding = new Padding(8);
            pnlBodyEditorWrap.Size = new Size(1002, 96);
            pnlBodyEditorWrap.TabIndex = 1;
            // 
            // rtbRequestBody
            // 
            rtbRequestBody.BackColor = Color.FromArgb(15, 23, 42);
            rtbRequestBody.BorderStyle = BorderStyle.None;
            rtbRequestBody.Dock = DockStyle.Fill;
            rtbRequestBody.Font = new Font("Consolas", 9.5F);
            rtbRequestBody.ForeColor = Color.FromArgb(226, 232, 240);
            rtbRequestBody.Location = new Point(8, 8);
            rtbRequestBody.Name = "rtbRequestBody";
            rtbRequestBody.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbRequestBody.Size = new Size(986, 80);
            rtbRequestBody.TabIndex = 9;
            rtbRequestBody.Text = "myField=some+text";
            // 
            // tpRequestHeaders
            // 
            tpRequestHeaders.BackColor = Color.White;
            tpRequestHeaders.Controls.Add(tlpReqOptions);
            tpRequestHeaders.Font = new Font("Segoe UI", 9.5F);
            tpRequestHeaders.Location = new Point(4, 32);
            tpRequestHeaders.Name = "tpRequestHeaders";
            tpRequestHeaders.Padding = new Padding(10);
            tpRequestHeaders.Size = new Size(1022, 152);
            tpRequestHeaders.TabIndex = 1;
            tpRequestHeaders.Text = "Headers & Options";
            // 
            // tlpReqOptions
            // 
            tlpReqOptions.ColumnCount = 2;
            tlpReqOptions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpReqOptions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpReqOptions.Controls.Add(tlpReqStdOptions, 0, 0);
            tlpReqOptions.Controls.Add(tlpReqCustomHeaders, 1, 0);
            tlpReqOptions.Dock = DockStyle.Fill;
            tlpReqOptions.Location = new Point(10, 10);
            tlpReqOptions.Margin = new Padding(0);
            tlpReqOptions.Name = "tlpReqOptions";
            tlpReqOptions.RowCount = 1;
            tlpReqOptions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpReqOptions.Size = new Size(1002, 132);
            tlpReqOptions.TabIndex = 0;
            // 
            // tlpReqStdOptions
            // 
            tlpReqStdOptions.ColumnCount = 2;
            tlpReqStdOptions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
            tlpReqStdOptions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpReqStdOptions.Controls.Add(lblUserAgent, 0, 0);
            tlpReqStdOptions.Controls.Add(txtUserAgent, 1, 0);
            tlpReqStdOptions.Controls.Add(lblAccept, 0, 1);
            tlpReqStdOptions.Controls.Add(txtAccept, 1, 1);
            tlpReqStdOptions.Controls.Add(flpRedirectTimeout, 1, 2);
            tlpReqStdOptions.Dock = DockStyle.Fill;
            tlpReqStdOptions.Location = new Point(0, 0);
            tlpReqStdOptions.Margin = new Padding(0, 0, 14, 0);
            tlpReqStdOptions.Name = "tlpReqStdOptions";
            tlpReqStdOptions.RowCount = 3;
            tlpReqStdOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpReqStdOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpReqStdOptions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpReqStdOptions.Size = new Size(487, 132);
            tlpReqStdOptions.TabIndex = 0;
            // 
            // lblUserAgent
            // 
            lblUserAgent.Anchor = AnchorStyles.Left;
            lblUserAgent.AutoSize = true;
            lblUserAgent.Font = new Font("Segoe UI Semibold", 8.75F);
            lblUserAgent.ForeColor = Color.FromArgb(71, 85, 105);
            lblUserAgent.Location = new Point(3, 0);
            lblUserAgent.Name = "lblUserAgent";
            lblUserAgent.Size = new Size(86, 36);
            lblUserAgent.TabIndex = 0;
            lblUserAgent.Text = "User-Agent:";
            // 
            // txtUserAgent
            // 
            txtUserAgent.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtUserAgent.Font = new Font("Consolas", 9F);
            txtUserAgent.ForeColor = Color.FromArgb(30, 41, 59);
            txtUserAgent.Location = new Point(95, 5);
            txtUserAgent.Name = "txtUserAgent";
            txtUserAgent.Size = new Size(389, 25);
            txtUserAgent.TabIndex = 10;
            txtUserAgent.Text = "NetLabUI/1.0 (WinForms HTTP Client)";
            // 
            // lblAccept
            // 
            lblAccept.Anchor = AnchorStyles.Left;
            lblAccept.AutoSize = true;
            lblAccept.Font = new Font("Segoe UI Semibold", 8.75F);
            lblAccept.ForeColor = Color.FromArgb(71, 85, 105);
            lblAccept.Location = new Point(3, 44);
            lblAccept.Name = "lblAccept";
            lblAccept.Size = new Size(59, 20);
            lblAccept.TabIndex = 11;
            lblAccept.Text = "Accept:";
            // 
            // txtAccept
            // 
            txtAccept.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtAccept.Font = new Font("Consolas", 9F);
            txtAccept.ForeColor = Color.FromArgb(30, 41, 59);
            txtAccept.Location = new Point(95, 41);
            txtAccept.Name = "txtAccept";
            txtAccept.Size = new Size(389, 25);
            txtAccept.TabIndex = 11;
            txtAccept.Text = "text/html,application/xhtml+xml,application/json,*/*";
            // 
            // flpRedirectTimeout
            // 
            flpRedirectTimeout.Controls.Add(chkAutoRedirect);
            flpRedirectTimeout.Controls.Add(lblTimeout);
            flpRedirectTimeout.Controls.Add(nudTimeout);
            flpRedirectTimeout.Dock = DockStyle.Fill;
            flpRedirectTimeout.Location = new Point(92, 78);
            flpRedirectTimeout.Margin = new Padding(0, 6, 0, 0);
            flpRedirectTimeout.Name = "flpRedirectTimeout";
            flpRedirectTimeout.Size = new Size(395, 54);
            flpRedirectTimeout.TabIndex = 12;
            // 
            // chkAutoRedirect
            // 
            chkAutoRedirect.AutoSize = true;
            chkAutoRedirect.Checked = true;
            chkAutoRedirect.CheckState = CheckState.Checked;
            chkAutoRedirect.Font = new Font("Segoe UI", 9F);
            chkAutoRedirect.ForeColor = Color.FromArgb(51, 65, 85);
            chkAutoRedirect.Location = new Point(0, 4);
            chkAutoRedirect.Margin = new Padding(0, 4, 20, 0);
            chkAutoRedirect.Name = "chkAutoRedirect";
            chkAutoRedirect.Size = new Size(192, 24);
            chkAutoRedirect.TabIndex = 12;
            chkAutoRedirect.Text = "AllowAutoRedirect (3xx)";
            chkAutoRedirect.UseVisualStyleBackColor = true;
            // 
            // lblTimeout
            // 
            lblTimeout.AutoSize = true;
            lblTimeout.Font = new Font("Segoe UI Semibold", 8.75F);
            lblTimeout.ForeColor = Color.FromArgb(71, 85, 105);
            lblTimeout.Location = new Point(212, 5);
            lblTimeout.Margin = new Padding(0, 5, 6, 0);
            lblTimeout.Name = "lblTimeout";
            lblTimeout.Size = new Size(89, 20);
            lblTimeout.TabIndex = 13;
            lblTimeout.Text = "Timeout (s):";
            // 
            // nudTimeout
            // 
            nudTimeout.Font = new Font("Consolas", 9F);
            nudTimeout.ForeColor = Color.FromArgb(30, 41, 59);
            nudTimeout.Location = new Point(307, 2);
            nudTimeout.Margin = new Padding(0, 2, 0, 0);
            nudTimeout.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudTimeout.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudTimeout.Name = "nudTimeout";
            nudTimeout.Size = new Size(64, 25);
            nudTimeout.TabIndex = 13;
            nudTimeout.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // tlpReqCustomHeaders
            // 
            tlpReqCustomHeaders.ColumnCount = 1;
            tlpReqCustomHeaders.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpReqCustomHeaders.Controls.Add(lblCustomHeaders, 0, 0);
            tlpReqCustomHeaders.Controls.Add(pnlCustomHeadersBorder, 0, 1);
            tlpReqCustomHeaders.Dock = DockStyle.Fill;
            tlpReqCustomHeaders.Location = new Point(501, 0);
            tlpReqCustomHeaders.Margin = new Padding(0);
            tlpReqCustomHeaders.Name = "tlpReqCustomHeaders";
            tlpReqCustomHeaders.RowCount = 2;
            tlpReqCustomHeaders.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpReqCustomHeaders.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpReqCustomHeaders.Size = new Size(501, 132);
            tlpReqCustomHeaders.TabIndex = 1;
            // 
            // lblCustomHeaders
            // 
            lblCustomHeaders.Anchor = AnchorStyles.Left;
            lblCustomHeaders.AutoSize = true;
            lblCustomHeaders.Font = new Font("Segoe UI Semibold", 8.75F);
            lblCustomHeaders.ForeColor = Color.FromArgb(71, 85, 105);
            lblCustomHeaders.Location = new Point(3, 2);
            lblCustomHeaders.Name = "lblCustomHeaders";
            lblCustomHeaders.Size = new Size(318, 20);
            lblCustomHeaders.TabIndex = 0;
            lblCustomHeaders.Text = "Custom Headers (mỗi dòng dạng Key: Value):";
            // 
            // pnlCustomHeadersBorder
            // 
            pnlCustomHeadersBorder.BackColor = Color.FromArgb(203, 213, 225);
            pnlCustomHeadersBorder.Controls.Add(txtCustomHeaders);
            pnlCustomHeadersBorder.Dock = DockStyle.Fill;
            pnlCustomHeadersBorder.Location = new Point(0, 24);
            pnlCustomHeadersBorder.Margin = new Padding(0);
            pnlCustomHeadersBorder.Name = "pnlCustomHeadersBorder";
            pnlCustomHeadersBorder.Padding = new Padding(1);
            pnlCustomHeadersBorder.Size = new Size(501, 108);
            pnlCustomHeadersBorder.TabIndex = 1;
            // 
            // txtCustomHeaders
            // 
            txtCustomHeaders.BackColor = Color.FromArgb(248, 250, 252);
            txtCustomHeaders.BorderStyle = BorderStyle.None;
            txtCustomHeaders.Dock = DockStyle.Fill;
            txtCustomHeaders.Font = new Font("Consolas", 9F);
            txtCustomHeaders.ForeColor = Color.FromArgb(30, 41, 59);
            txtCustomHeaders.Location = new Point(1, 1);
            txtCustomHeaders.Multiline = true;
            txtCustomHeaders.Name = "txtCustomHeaders";
            txtCustomHeaders.PlaceholderText = "Accept-Language: vi-VN,vi;q=0.9\r\nReferer: https://uit.edu.vn";
            txtCustomHeaders.ScrollBars = ScrollBars.Vertical;
            txtCustomHeaders.Size = new Size(499, 106);
            txtCustomHeaders.TabIndex = 14;
            // 
            // tpDownloadFile
            // 
            tpDownloadFile.BackColor = Color.White;
            tpDownloadFile.Controls.Add(tlpDownload);
            tpDownloadFile.Font = new Font("Segoe UI", 9.5F);
            tpDownloadFile.Location = new Point(4, 32);
            tpDownloadFile.Name = "tpDownloadFile";
            tpDownloadFile.Padding = new Padding(16, 14, 16, 14);
            tpDownloadFile.Size = new Size(1022, 152);
            tpDownloadFile.TabIndex = 2;
            tpDownloadFile.Text = "Download / Save File";
            // 
            // tlpDownload
            // 
            tlpDownload.ColumnCount = 1;
            tlpDownload.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDownload.Controls.Add(lblSavePath, 0, 0);
            tlpDownload.Controls.Add(tlpSaveRow, 0, 1);
            tlpDownload.Controls.Add(lblDownloadHint, 0, 2);
            tlpDownload.Dock = DockStyle.Fill;
            tlpDownload.Location = new Point(16, 14);
            tlpDownload.Margin = new Padding(0);
            tlpDownload.Name = "tlpDownload";
            tlpDownload.RowCount = 3;
            tlpDownload.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpDownload.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpDownload.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDownload.Size = new Size(990, 124);
            tlpDownload.TabIndex = 0;
            // 
            // lblSavePath
            // 
            lblSavePath.Anchor = AnchorStyles.Left;
            lblSavePath.AutoSize = true;
            lblSavePath.Font = new Font("Segoe UI Semibold", 9F);
            lblSavePath.ForeColor = Color.FromArgb(51, 65, 85);
            lblSavePath.Location = new Point(3, 3);
            lblSavePath.Name = "lblSavePath";
            lblSavePath.Size = new Size(372, 20);
            lblSavePath.TabIndex = 0;
            lblSavePath.Text = "Đường dẫn lưu file cục bộ (tải bằng HttpClient):";
            // 
            // tlpSaveRow
            // 
            tlpSaveRow.ColumnCount = 2;
            tlpSaveRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSaveRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            tlpSaveRow.Controls.Add(pnlSavePathBorder, 0, 0);
            tlpSaveRow.Controls.Add(btnBrowseSave, 1, 0);
            tlpSaveRow.Dock = DockStyle.Fill;
            tlpSaveRow.Location = new Point(0, 26);
            tlpSaveRow.Margin = new Padding(0);
            tlpSaveRow.Name = "tlpSaveRow";
            tlpSaveRow.RowCount = 1;
            tlpSaveRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSaveRow.Size = new Size(990, 40);
            tlpSaveRow.TabIndex = 1;
            // 
            // pnlSavePathBorder
            // 
            pnlSavePathBorder.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlSavePathBorder.BackColor = Color.FromArgb(248, 250, 252);
            pnlSavePathBorder.BorderStyle = BorderStyle.FixedSingle;
            pnlSavePathBorder.Controls.Add(txtSavePath);
            pnlSavePathBorder.Location = new Point(0, 4);
            pnlSavePathBorder.Margin = new Padding(0, 0, 10, 0);
            pnlSavePathBorder.Name = "pnlSavePathBorder";
            pnlSavePathBorder.Padding = new Padding(8, 5, 8, 4);
            pnlSavePathBorder.Size = new Size(868, 32);
            pnlSavePathBorder.TabIndex = 0;
            // 
            // txtSavePath
            // 
            txtSavePath.BackColor = Color.FromArgb(248, 250, 252);
            txtSavePath.BorderStyle = BorderStyle.None;
            txtSavePath.Dock = DockStyle.Fill;
            txtSavePath.Font = new Font("Consolas", 9.5F);
            txtSavePath.ForeColor = Color.FromArgb(15, 23, 42);
            txtSavePath.Location = new Point(8, 5);
            txtSavePath.Name = "txtSavePath";
            txtSavePath.PlaceholderText = "C:\\Temp\\uit.html";
            txtSavePath.Size = new Size(850, 19);
            txtSavePath.TabIndex = 15;
            txtSavePath.Text = "uit.html";
            // 
            // btnBrowseSave
            // 
            btnBrowseSave.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnBrowseSave.BackColor = Color.FromArgb(248, 250, 252);
            btnBrowseSave.Cursor = Cursors.Hand;
            btnBrowseSave.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBrowseSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnBrowseSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnBrowseSave.FlatStyle = FlatStyle.Flat;
            btnBrowseSave.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnBrowseSave.ForeColor = Color.FromArgb(51, 65, 85);
            btnBrowseSave.Location = new Point(878, 4);
            btnBrowseSave.Margin = new Padding(0);
            btnBrowseSave.Name = "btnBrowseSave";
            btnBrowseSave.Size = new Size(112, 32);
            btnBrowseSave.TabIndex = 16;
            btnBrowseSave.Text = "Browse...";
            btnBrowseSave.UseVisualStyleBackColor = false;
            btnBrowseSave.Click += btnBrowseSave_Click;
            // 
            // lblDownloadHint
            // 
            lblDownloadHint.AutoSize = true;
            lblDownloadHint.Font = new Font("Segoe UI", 8.75F, FontStyle.Italic);
            lblDownloadHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblDownloadHint.Location = new Point(0, 72);
            lblDownloadHint.Margin = new Padding(0, 6, 0, 0);
            lblDownloadHint.Name = "lblDownloadHint";
            lblDownloadHint.Size = new Size(547, 20);
            lblDownloadHint.TabIndex = 2;
            lblDownloadHint.Text = "Chọn vị trí lưu rồi nhấn nút 'Download File' phía trên để tải nội dung từ URL về máy.";
            // 
            // pnlRespBorder
            // 
            pnlRespBorder.BackColor = Color.FromArgb(226, 232, 240);
            pnlRespBorder.Controls.Add(tlpRespCard);
            pnlRespBorder.Dock = DockStyle.Fill;
            pnlRespBorder.Location = new Point(0, 0);
            pnlRespBorder.Name = "pnlRespBorder";
            pnlRespBorder.Padding = new Padding(1);
            pnlRespBorder.Size = new Size(1032, 363);
            pnlRespBorder.TabIndex = 0;
            // 
            // tlpRespCard
            // 
            tlpRespCard.BackColor = Color.White;
            tlpRespCard.ColumnCount = 1;
            tlpRespCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRespCard.Controls.Add(pnlRespMeta, 0, 0);
            tlpRespCard.Controls.Add(pnlRespMetaSep, 0, 1);
            tlpRespCard.Controls.Add(tabResponse, 0, 2);
            tlpRespCard.Dock = DockStyle.Fill;
            tlpRespCard.Location = new Point(1, 1);
            tlpRespCard.Margin = new Padding(0);
            tlpRespCard.Name = "tlpRespCard";
            tlpRespCard.RowCount = 3;
            tlpRespCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpRespCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tlpRespCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRespCard.Size = new Size(1030, 361);
            tlpRespCard.TabIndex = 0;
            // 
            // pnlRespMeta
            // 
            pnlRespMeta.BackColor = Color.FromArgb(248, 250, 252);
            pnlRespMeta.Controls.Add(flpRespMeta);
            pnlRespMeta.Dock = DockStyle.Fill;
            pnlRespMeta.Location = new Point(0, 0);
            pnlRespMeta.Margin = new Padding(0);
            pnlRespMeta.Name = "pnlRespMeta";
            pnlRespMeta.Padding = new Padding(12, 8, 12, 8);
            pnlRespMeta.Size = new Size(1030, 42);
            pnlRespMeta.TabIndex = 0;
            // 
            // flpRespMeta
            // 
            flpRespMeta.Controls.Add(lblRespSection);
            flpRespMeta.Controls.Add(lblStatusBadge);
            flpRespMeta.Controls.Add(lblServer);
            flpRespMeta.Controls.Add(lblRespContentType);
            flpRespMeta.Controls.Add(lblContentLength);
            flpRespMeta.Controls.Add(lblElapsedTime);
            flpRespMeta.Dock = DockStyle.Fill;
            flpRespMeta.Location = new Point(12, 8);
            flpRespMeta.Name = "flpRespMeta";
            flpRespMeta.Size = new Size(1006, 26);
            flpRespMeta.TabIndex = 0;
            flpRespMeta.WrapContents = false;
            // 
            // lblRespSection
            // 
            lblRespSection.AutoSize = true;
            lblRespSection.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            lblRespSection.ForeColor = Color.FromArgb(100, 116, 139);
            lblRespSection.Location = new Point(0, 5);
            lblRespSection.Margin = new Padding(0, 5, 12, 0);
            lblRespSection.Name = "lblRespSection";
            lblRespSection.Size = new Size(92, 17);
            lblRespSection.TabIndex = 0;
            lblRespSection.Text = "RESPONSE";
            // 
            // lblStatusBadge
            // 
            lblStatusBadge.BackColor = Color.FromArgb(226, 232, 240);
            lblStatusBadge.Font = new Font("Consolas", 9F, FontStyle.Bold);
            lblStatusBadge.ForeColor = Color.FromArgb(71, 85, 105);
            lblStatusBadge.Location = new Point(104, 0);
            lblStatusBadge.Margin = new Padding(0, 0, 18, 0);
            lblStatusBadge.Name = "lblStatusBadge";
            lblStatusBadge.Size = new Size(104, 24);
            lblStatusBadge.TabIndex = 1;
            lblStatusBadge.Text = "READY";
            lblStatusBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblServer
            // 
            lblServer.AutoSize = true;
            lblServer.Font = new Font("Segoe UI", 8.75F);
            lblServer.ForeColor = Color.FromArgb(71, 85, 105);
            lblServer.Location = new Point(226, 5);
            lblServer.Margin = new Padding(0, 5, 18, 0);
            lblServer.Name = "lblServer";
            lblServer.Size = new Size(72, 20);
            lblServer.TabIndex = 2;
            lblServer.Text = "Server: —";
            // 
            // lblRespContentType
            // 
            lblRespContentType.AutoSize = true;
            lblRespContentType.Font = new Font("Segoe UI", 8.75F);
            lblRespContentType.ForeColor = Color.FromArgb(71, 85, 105);
            lblRespContentType.Location = new Point(316, 5);
            lblRespContentType.Margin = new Padding(0, 5, 18, 0);
            lblRespContentType.Name = "lblRespContentType";
            lblRespContentType.Size = new Size(120, 20);
            lblRespContentType.TabIndex = 3;
            lblRespContentType.Text = "Content-Type: —";
            // 
            // lblContentLength
            // 
            lblContentLength.AutoSize = true;
            lblContentLength.Font = new Font("Segoe UI", 8.75F);
            lblContentLength.ForeColor = Color.FromArgb(71, 85, 105);
            lblContentLength.Location = new Point(454, 5);
            lblContentLength.Margin = new Padding(0, 5, 18, 0);
            lblContentLength.Name = "lblContentLength";
            lblContentLength.Size = new Size(58, 20);
            lblContentLength.TabIndex = 4;
            lblContentLength.Text = "Size: —";
            // 
            // lblElapsedTime
            // 
            lblElapsedTime.AutoSize = true;
            lblElapsedTime.Font = new Font("Segoe UI", 8.75F);
            lblElapsedTime.ForeColor = Color.FromArgb(71, 85, 105);
            lblElapsedTime.Location = new Point(530, 5);
            lblElapsedTime.Margin = new Padding(0, 5, 0, 0);
            lblElapsedTime.Name = "lblElapsedTime";
            lblElapsedTime.Size = new Size(87, 20);
            lblElapsedTime.TabIndex = 5;
            lblElapsedTime.Text = "Time: — ms";
            // 
            // pnlRespMetaSep
            // 
            pnlRespMetaSep.BackColor = Color.FromArgb(226, 232, 240);
            pnlRespMetaSep.Dock = DockStyle.Fill;
            pnlRespMetaSep.Location = new Point(0, 42);
            pnlRespMetaSep.Margin = new Padding(0);
            pnlRespMetaSep.Name = "pnlRespMetaSep";
            pnlRespMetaSep.Size = new Size(1030, 1);
            pnlRespMetaSep.TabIndex = 1;
            // 
            // tabResponse
            // 
            tabResponse.Controls.Add(tpRespBody);
            tabResponse.Controls.Add(tpRespHeaders);
            tabResponse.Controls.Add(tpRespCookies);
            tabResponse.Controls.Add(tpWebPreview);
            tabResponse.Dock = DockStyle.Fill;
            tabResponse.Font = new Font("Segoe UI Semibold", 9F);
            tabResponse.ItemSize = new Size(138, 28);
            tabResponse.Location = new Point(0, 43);
            tabResponse.Margin = new Padding(0);
            tabResponse.Name = "tabResponse";
            tabResponse.Padding = new Point(14, 5);
            tabResponse.SelectedIndex = 0;
            tabResponse.Size = new Size(1030, 318);
            tabResponse.TabIndex = 17;
            // 
            // tpRespBody
            // 
            tpRespBody.BackColor = Color.White;
            tpRespBody.Controls.Add(pnlRespBodyWrap);
            tpRespBody.Location = new Point(4, 32);
            tpRespBody.Name = "tpRespBody";
            tpRespBody.Padding = new Padding(8);
            tpRespBody.Size = new Size(1022, 282);
            tpRespBody.TabIndex = 0;
            tpRespBody.Text = "Raw HTML / Body";
            // 
            // pnlRespBodyWrap
            // 
            pnlRespBodyWrap.BackColor = Color.FromArgb(15, 23, 42);
            pnlRespBodyWrap.Controls.Add(rtbResponseBody);
            pnlRespBodyWrap.Dock = DockStyle.Fill;
            pnlRespBodyWrap.Location = new Point(8, 8);
            pnlRespBodyWrap.Name = "pnlRespBodyWrap";
            pnlRespBodyWrap.Padding = new Padding(8);
            pnlRespBodyWrap.Size = new Size(1006, 266);
            pnlRespBodyWrap.TabIndex = 0;
            // 
            // rtbResponseBody
            // 
            rtbResponseBody.BackColor = Color.FromArgb(15, 23, 42);
            rtbResponseBody.BorderStyle = BorderStyle.None;
            rtbResponseBody.Dock = DockStyle.Fill;
            rtbResponseBody.Font = new Font("Consolas", 9.5F);
            rtbResponseBody.ForeColor = Color.FromArgb(226, 232, 240);
            rtbResponseBody.Location = new Point(8, 8);
            rtbResponseBody.Name = "rtbResponseBody";
            rtbResponseBody.ReadOnly = true;
            rtbResponseBody.Size = new Size(990, 250);
            rtbResponseBody.TabIndex = 18;
            rtbResponseBody.Text = "";
            rtbResponseBody.WordWrap = false;
            // 
            // tpRespHeaders
            // 
            tpRespHeaders.BackColor = Color.White;
            tpRespHeaders.Controls.Add(dgvResponseHeaders);
            tpRespHeaders.Location = new Point(4, 32);
            tpRespHeaders.Name = "tpRespHeaders";
            tpRespHeaders.Padding = new Padding(8);
            tpRespHeaders.Size = new Size(1022, 282);
            tpRespHeaders.TabIndex = 1;
            tpRespHeaders.Text = "Response Headers";
            // 
            // dgvResponseHeaders
            // 
            dgvResponseHeaders.AllowUserToAddRows = false;
            dgvResponseHeaders.AllowUserToDeleteRows = false;
            dgvResponseHeaders.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvResponseHeaders.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvResponseHeaders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResponseHeaders.BackgroundColor = Color.White;
            dgvResponseHeaders.BorderStyle = BorderStyle.None;
            dgvResponseHeaders.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvResponseHeaders.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvResponseHeaders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvResponseHeaders.ColumnHeadersHeight = 34;
            dgvResponseHeaders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvResponseHeaders.Columns.AddRange(new DataGridViewColumn[] { colHeaderIndex, colHeaderName, colHeaderValue });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Consolas", 9F);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle5.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(224, 231, 255);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvResponseHeaders.DefaultCellStyle = dataGridViewCellStyle5;
            dgvResponseHeaders.Dock = DockStyle.Fill;
            dgvResponseHeaders.EnableHeadersVisualStyles = false;
            dgvResponseHeaders.GridColor = Color.FromArgb(241, 245, 249);
            dgvResponseHeaders.Location = new Point(8, 8);
            dgvResponseHeaders.Name = "dgvResponseHeaders";
            dgvResponseHeaders.ReadOnly = true;
            dgvResponseHeaders.RowHeadersVisible = false;
            dgvResponseHeaders.RowHeadersWidth = 51;
            dgvResponseHeaders.RowTemplate.Height = 30;
            dgvResponseHeaders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResponseHeaders.Size = new Size(1006, 266);
            dgvResponseHeaders.TabIndex = 19;
            // 
            // colHeaderIndex
            // 
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(100, 116, 139);
            colHeaderIndex.DefaultCellStyle = dataGridViewCellStyle3;
            colHeaderIndex.FillWeight = 10F;
            colHeaderIndex.HeaderText = "STT";
            colHeaderIndex.MinimumWidth = 6;
            colHeaderIndex.Name = "colHeaderIndex";
            colHeaderIndex.ReadOnly = true;
            // 
            // colHeaderName
            // 
            dataGridViewCellStyle4.Font = new Font("Consolas", 9F, FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(79, 70, 229);
            colHeaderName.DefaultCellStyle = dataGridViewCellStyle4;
            colHeaderName.FillWeight = 35F;
            colHeaderName.HeaderText = "Header";
            colHeaderName.MinimumWidth = 6;
            colHeaderName.Name = "colHeaderName";
            colHeaderName.ReadOnly = true;
            // 
            // colHeaderValue
            // 
            colHeaderValue.FillWeight = 55F;
            colHeaderValue.HeaderText = "Value";
            colHeaderValue.MinimumWidth = 6;
            colHeaderValue.Name = "colHeaderValue";
            colHeaderValue.ReadOnly = true;
            // 
            // tpRespCookies
            // 
            tpRespCookies.BackColor = Color.White;
            tpRespCookies.Controls.Add(dgvCookies);
            tpRespCookies.Location = new Point(4, 32);
            tpRespCookies.Name = "tpRespCookies";
            tpRespCookies.Padding = new Padding(8);
            tpRespCookies.Size = new Size(1022, 282);
            tpRespCookies.TabIndex = 2;
            tpRespCookies.Text = "Cookies";
            // 
            // dgvCookies
            // 
            dgvCookies.AllowUserToAddRows = false;
            dgvCookies.AllowUserToDeleteRows = false;
            dgvCookies.AllowUserToResizeRows = false;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(248, 250, 252);
            dgvCookies.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            dgvCookies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCookies.BackgroundColor = Color.White;
            dgvCookies.BorderStyle = BorderStyle.None;
            dgvCookies.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCookies.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle7.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle7.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dgvCookies.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvCookies.ColumnHeadersHeight = 34;
            dgvCookies.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCookies.Columns.AddRange(new DataGridViewColumn[] { colCookieName, colCookieValue, colCookieDomain, colCookiePath, colCookieExpires });
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.White;
            dataGridViewCellStyle9.Font = new Font("Consolas", 9F);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle9.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(224, 231, 255);
            dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dgvCookies.DefaultCellStyle = dataGridViewCellStyle9;
            dgvCookies.Dock = DockStyle.Fill;
            dgvCookies.EnableHeadersVisualStyles = false;
            dgvCookies.GridColor = Color.FromArgb(241, 245, 249);
            dgvCookies.Location = new Point(8, 8);
            dgvCookies.Name = "dgvCookies";
            dgvCookies.ReadOnly = true;
            dgvCookies.RowHeadersVisible = false;
            dgvCookies.RowHeadersWidth = 51;
            dgvCookies.RowTemplate.Height = 30;
            dgvCookies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCookies.Size = new Size(1006, 266);
            dgvCookies.TabIndex = 20;
            // 
            // colCookieName
            // 
            dataGridViewCellStyle8.Font = new Font("Consolas", 9F, FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(13, 148, 136);
            colCookieName.DefaultCellStyle = dataGridViewCellStyle8;
            colCookieName.FillWeight = 22F;
            colCookieName.HeaderText = "Name";
            colCookieName.MinimumWidth = 6;
            colCookieName.Name = "colCookieName";
            colCookieName.ReadOnly = true;
            // 
            // colCookieValue
            // 
            colCookieValue.FillWeight = 33F;
            colCookieValue.HeaderText = "Value";
            colCookieValue.MinimumWidth = 6;
            colCookieValue.Name = "colCookieValue";
            colCookieValue.ReadOnly = true;
            // 
            // colCookieDomain
            // 
            colCookieDomain.FillWeight = 20F;
            colCookieDomain.HeaderText = "Domain";
            colCookieDomain.MinimumWidth = 6;
            colCookieDomain.Name = "colCookieDomain";
            colCookieDomain.ReadOnly = true;
            // 
            // colCookiePath
            // 
            colCookiePath.FillWeight = 10F;
            colCookiePath.HeaderText = "Path";
            colCookiePath.MinimumWidth = 6;
            colCookiePath.Name = "colCookiePath";
            colCookiePath.ReadOnly = true;
            // 
            // colCookieExpires
            // 
            colCookieExpires.FillWeight = 15F;
            colCookieExpires.HeaderText = "Expires";
            colCookieExpires.MinimumWidth = 6;
            colCookieExpires.Name = "colCookieExpires";
            colCookieExpires.ReadOnly = true;
            // 
            // tpWebPreview
            // 
            tpWebPreview.BackColor = Color.White;
            tpWebPreview.Controls.Add(pnlWebPreviewHost);
            tpWebPreview.Location = new Point(4, 32);
            tpWebPreview.Name = "tpWebPreview";
            tpWebPreview.Padding = new Padding(4);
            tpWebPreview.Size = new Size(1022, 282);
            tpWebPreview.TabIndex = 3;
            tpWebPreview.Text = "Web Preview";
            // 
            // pnlWebPreviewHost
            // 
            pnlWebPreviewHost.BackColor = Color.White;
            pnlWebPreviewHost.Controls.Add(lblWebPreviewPlaceholder);
            pnlWebPreviewHost.Dock = DockStyle.Fill;
            pnlWebPreviewHost.Location = new Point(4, 4);
            pnlWebPreviewHost.Name = "pnlWebPreviewHost";
            pnlWebPreviewHost.Size = new Size(1014, 274);
            pnlWebPreviewHost.TabIndex = 21;
            // 
            // lblWebPreviewPlaceholder
            // 
            lblWebPreviewPlaceholder.Dock = DockStyle.Fill;
            lblWebPreviewPlaceholder.Font = new Font("Segoe UI", 10F);
            lblWebPreviewPlaceholder.ForeColor = Color.FromArgb(148, 163, 184);
            lblWebPreviewPlaceholder.Location = new Point(0, 0);
            lblWebPreviewPlaceholder.Name = "lblWebPreviewPlaceholder";
            lblWebPreviewPlaceholder.Size = new Size(1014, 274);
            lblWebPreviewPlaceholder.TabIndex = 0;
            lblWebPreviewPlaceholder.Text = "Vùng Web Preview (WebView2)\r\nSinh viên tự cài NuGet Microsoft.Web.WebView2 và gắn vào pnlWebPreviewHost";
            lblWebPreviewPlaceholder.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // HttpClientLabForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1060, 720);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(880, 580);
            Name = "HttpClientLabForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài 1 — HTTP Web Client Studio";
            tlpRoot.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            pnlTitleBlock.ResumeLayout(false);
            pnlTitleBlock.PerformLayout();
            tlpContent.ResumeLayout(false);
            pnlRequestBarBorder.ResumeLayout(false);
            pnlRequestBar.ResumeLayout(false);
            tlpRequestBar.ResumeLayout(false);
            pnlUrlBorder.ResumeLayout(false);
            pnlUrlBorder.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            pnlReqConfigBorder.ResumeLayout(false);
            pnlReqConfig.ResumeLayout(false);
            tabRequest.ResumeLayout(false);
            tpRequestBody.ResumeLayout(false);
            tlpBodyPage.ResumeLayout(false);
            tlpBodyTop.ResumeLayout(false);
            tlpBodyTop.PerformLayout();
            pnlBodyEditorWrap.ResumeLayout(false);
            tpRequestHeaders.ResumeLayout(false);
            tlpReqOptions.ResumeLayout(false);
            tlpReqStdOptions.ResumeLayout(false);
            tlpReqStdOptions.PerformLayout();
            flpRedirectTimeout.ResumeLayout(false);
            flpRedirectTimeout.PerformLayout();
            ((ISupportInitialize)nudTimeout).EndInit();
            tlpReqCustomHeaders.ResumeLayout(false);
            tlpReqCustomHeaders.PerformLayout();
            pnlCustomHeadersBorder.ResumeLayout(false);
            pnlCustomHeadersBorder.PerformLayout();
            tpDownloadFile.ResumeLayout(false);
            tlpDownload.ResumeLayout(false);
            tlpDownload.PerformLayout();
            tlpSaveRow.ResumeLayout(false);
            pnlSavePathBorder.ResumeLayout(false);
            pnlSavePathBorder.PerformLayout();
            pnlRespBorder.ResumeLayout(false);
            tlpRespCard.ResumeLayout(false);
            pnlRespMeta.ResumeLayout(false);
            flpRespMeta.ResumeLayout(false);
            flpRespMeta.PerformLayout();
            tabResponse.ResumeLayout(false);
            tpRespBody.ResumeLayout(false);
            pnlRespBodyWrap.ResumeLayout(false);
            tpRespHeaders.ResumeLayout(false);
            ((ISupportInitialize)dgvResponseHeaders).EndInit();
            tpRespCookies.ResumeLayout(false);
            ((ISupportInitialize)dgvCookies).EndInit();
            tpWebPreview.ResumeLayout(false);
            pnlWebPreviewHost.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
