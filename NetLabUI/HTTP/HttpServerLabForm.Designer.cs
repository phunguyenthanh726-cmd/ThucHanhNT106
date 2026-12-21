using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NetLabUI.HTTP
{
    partial class HttpServerLabForm
    {
        private IContainer components = null;

        private TableLayoutPanel tlpRoot = null!;
        private Panel pnlAccent = null!;
        private Panel pnlHeader = null!;
        private TableLayoutPanel tlpHeader = null!;
        private Panel pnlTitleBlock = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Label lblServerStatus = null!;
        private Panel pnlHeaderSep = null!;

        private TableLayoutPanel tlpContent = null!;
        private Panel pnlControlBorder = null!;
        private Panel pnlControl = null!;
        private TableLayoutPanel tlpControl = null!;
        private Label lblPrefix = null!;
        private Panel pnlPrefixBorder = null!;
        private TextBox txtPrefix = null!;
        private Label lblAuth = null!;
        private ComboBox cboAuthScheme = null!;
        private Button btnStart = null!;
        private Button btnStop = null!;

        private SplitContainer splitMain = null!;

        // Panel1: Response Configuration Card
        private Panel pnlConfigBorder = null!;
        private TableLayoutPanel tlpConfigCard = null!;
        private Panel pnlConfigHeader = null!;
        private Label lblConfigTitle = null!;
        private Panel pnlConfigHeaderSep = null!;
        private TableLayoutPanel tlpConfig = null!;
        private Label lblRootFolder = null!;
        private TableLayoutPanel tlpRootRow = null!;
        private Panel pnlRootFolderBorder = null!;
        private TextBox txtRootFolder = null!;
        private Button btnBrowseFolder = null!;
        private TableLayoutPanel tlpStatusMimeLabels = null!;
        private Label lblRespStatus = null!;
        private Label lblRespContentType = null!;
        private TableLayoutPanel tlpStatusMimeInputs = null!;
        private ComboBox cboResponseStatus = null!;
        private ComboBox cboResponseContentType = null!;
        private Label lblSetCookie = null!;
        private Panel pnlSetCookieBorder = null!;
        private TextBox txtSetCookie = null!;
        private Label lblRespBody = null!;
        private Panel pnlTemplateWrap = null!;
        private RichTextBox rtbResponseTemplate = null!;

        // Panel2: Traffic & Inspector
        private SplitContainer splitTraffic = null!;

        private Panel pnlRequestsBorder = null!;
        private TableLayoutPanel tlpRequestsCard = null!;
        private Panel pnlReqListHeader = null!;
        private TableLayoutPanel tlpReqListHeader = null!;
        private Label lblTrafficTitle = null!;
        private FlowLayoutPanel flpReqListActions = null!;
        private Label lblRequestCount = null!;
        private Button btnClearLog = null!;
        private Panel pnlReqListSep = null!;
        private DataGridView dgvRequests = null!;
        private DataGridViewTextBoxColumn colReqId = null!;
        private DataGridViewTextBoxColumn colReqTime = null!;
        private DataGridViewTextBoxColumn colReqMethod = null!;
        private DataGridViewTextBoxColumn colReqUrl = null!;
        private DataGridViewTextBoxColumn colReqClient = null!;
        private DataGridViewTextBoxColumn colReqStatus = null!;

        private Panel pnlInspectBorder = null!;
        private Panel pnlInspect = null!;
        private TabControl tabInspector = null!;
        private TabPage tpReqHeaders = null!;
        private DataGridView dgvRequestHeaders = null!;
        private DataGridViewTextBoxColumn colReqHeaderName = null!;
        private DataGridViewTextBoxColumn colReqHeaderValue = null!;
        private TabPage tpReqPayload = null!;
        private Panel pnlReqPayloadWrap = null!;
        private RichTextBox rtbRequestPayload = null!;
        private TabPage tpServerLog = null!;
        private Panel pnlServerLogWrap = null!;
        private RichTextBox rtbServerLog = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle reqHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle reqAltRowStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle reqCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle colIdStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle colMethodStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle colStatusStyle = new DataGridViewCellStyle();

            DataGridViewCellStyle hdrHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle hdrAltRowStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle hdrCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle colHdrNameStyle = new DataGridViewCellStyle();

            this.tlpRoot = new TableLayoutPanel();
            this.pnlAccent = new Panel();
            this.pnlHeader = new Panel();
            this.tlpHeader = new TableLayoutPanel();
            this.pnlTitleBlock = new Panel();
            this.lblTitle = new Label();
            this.lblSubtitle = new Label();
            this.lblServerStatus = new Label();
            this.pnlHeaderSep = new Panel();

            this.tlpContent = new TableLayoutPanel();
            this.pnlControlBorder = new Panel();
            this.pnlControl = new Panel();
            this.tlpControl = new TableLayoutPanel();
            this.lblPrefix = new Label();
            this.pnlPrefixBorder = new Panel();
            this.txtPrefix = new TextBox();
            this.lblAuth = new Label();
            this.cboAuthScheme = new ComboBox();
            this.btnStart = new Button();
            this.btnStop = new Button();

            this.splitMain = new SplitContainer();

            this.pnlConfigBorder = new Panel();
            this.tlpConfigCard = new TableLayoutPanel();
            this.pnlConfigHeader = new Panel();
            this.lblConfigTitle = new Label();
            this.pnlConfigHeaderSep = new Panel();
            this.tlpConfig = new TableLayoutPanel();
            this.lblRootFolder = new Label();
            this.tlpRootRow = new TableLayoutPanel();
            this.pnlRootFolderBorder = new Panel();
            this.txtRootFolder = new TextBox();
            this.btnBrowseFolder = new Button();
            this.tlpStatusMimeLabels = new TableLayoutPanel();
            this.lblRespStatus = new Label();
            this.lblRespContentType = new Label();
            this.tlpStatusMimeInputs = new TableLayoutPanel();
            this.cboResponseStatus = new ComboBox();
            this.cboResponseContentType = new ComboBox();
            this.lblSetCookie = new Label();
            this.pnlSetCookieBorder = new Panel();
            this.txtSetCookie = new TextBox();
            this.lblRespBody = new Label();
            this.pnlTemplateWrap = new Panel();
            this.rtbResponseTemplate = new RichTextBox();

            this.splitTraffic = new SplitContainer();

            this.pnlRequestsBorder = new Panel();
            this.tlpRequestsCard = new TableLayoutPanel();
            this.pnlReqListHeader = new Panel();
            this.tlpReqListHeader = new TableLayoutPanel();
            this.lblTrafficTitle = new Label();
            this.flpReqListActions = new FlowLayoutPanel();
            this.lblRequestCount = new Label();
            this.btnClearLog = new Button();
            this.pnlReqListSep = new Panel();
            this.dgvRequests = new DataGridView();
            this.colReqId = new DataGridViewTextBoxColumn();
            this.colReqTime = new DataGridViewTextBoxColumn();
            this.colReqMethod = new DataGridViewTextBoxColumn();
            this.colReqUrl = new DataGridViewTextBoxColumn();
            this.colReqClient = new DataGridViewTextBoxColumn();
            this.colReqStatus = new DataGridViewTextBoxColumn();

            this.pnlInspectBorder = new Panel();
            this.pnlInspect = new Panel();
            this.tabInspector = new TabControl();
            this.tpReqHeaders = new TabPage();
            this.dgvRequestHeaders = new DataGridView();
            this.colReqHeaderName = new DataGridViewTextBoxColumn();
            this.colReqHeaderValue = new DataGridViewTextBoxColumn();
            this.tpReqPayload = new TabPage();
            this.pnlReqPayloadWrap = new Panel();
            this.rtbRequestPayload = new RichTextBox();
            this.tpServerLog = new TabPage();
            this.pnlServerLogWrap = new Panel();
            this.rtbServerLog = new RichTextBox();

            ((ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((ISupportInitialize)(this.splitTraffic)).BeginInit();
            this.splitTraffic.Panel1.SuspendLayout();
            this.splitTraffic.Panel2.SuspendLayout();
            this.splitTraffic.SuspendLayout();
            ((ISupportInitialize)(this.dgvRequests)).BeginInit();
            ((ISupportInitialize)(this.dgvRequestHeaders)).BeginInit();
            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.tlpHeader.SuspendLayout();
            this.pnlTitleBlock.SuspendLayout();
            this.tlpContent.SuspendLayout();
            this.pnlControlBorder.SuspendLayout();
            this.pnlControl.SuspendLayout();
            this.tlpControl.SuspendLayout();
            this.pnlPrefixBorder.SuspendLayout();
            this.pnlConfigBorder.SuspendLayout();
            this.tlpConfigCard.SuspendLayout();
            this.pnlConfigHeader.SuspendLayout();
            this.tlpConfig.SuspendLayout();
            this.tlpRootRow.SuspendLayout();
            this.pnlRootFolderBorder.SuspendLayout();
            this.tlpStatusMimeLabels.SuspendLayout();
            this.tlpStatusMimeInputs.SuspendLayout();
            this.pnlSetCookieBorder.SuspendLayout();
            this.pnlTemplateWrap.SuspendLayout();
            this.pnlRequestsBorder.SuspendLayout();
            this.tlpRequestsCard.SuspendLayout();
            this.pnlReqListHeader.SuspendLayout();
            this.tlpReqListHeader.SuspendLayout();
            this.flpReqListActions.SuspendLayout();
            this.pnlInspectBorder.SuspendLayout();
            this.pnlInspect.SuspendLayout();
            this.tabInspector.SuspendLayout();
            this.tpReqHeaders.SuspendLayout();
            this.tpReqPayload.SuspendLayout();
            this.pnlReqPayloadWrap.SuspendLayout();
            this.tpServerLog.SuspendLayout();
            this.pnlServerLogWrap.SuspendLayout();
            this.SuspendLayout();

            // tlpRoot
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpRoot.RowCount = 4;
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 4F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.pnlAccent, 0, 0);
            this.tlpRoot.Controls.Add(this.pnlHeader, 0, 1);
            this.tlpRoot.Controls.Add(this.pnlHeaderSep, 0, 2);
            this.tlpRoot.Controls.Add(this.tlpContent, 0, 3);
            this.tlpRoot.Dock = DockStyle.Fill;
            this.tlpRoot.Margin = new Padding(0);
            this.tlpRoot.Name = "tlpRoot";

            // pnlAccent
            this.pnlAccent.BackColor = Color.FromArgb(5, 150, 105);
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
            this.tlpHeader.Controls.Add(this.lblServerStatus, 1, 0);
            this.tlpHeader.Dock = DockStyle.Fill;
            this.tlpHeader.Margin = new Padding(0);
            this.tlpHeader.Name = "tlpHeader";

            // pnlTitleBlock
            this.pnlTitleBlock.Controls.Add(this.lblSubtitle);
            this.pnlTitleBlock.Controls.Add(this.lblTitle);
            this.pnlTitleBlock.Dock = DockStyle.Fill;
            this.pnlTitleBlock.Margin = new Padding(0);
            this.pnlTitleBlock.Name = "pnlTitleBlock";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new Point(0, 1);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Mini HTTP Web Server";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new Font("Segoe UI", 8.75F);
            this.lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblSubtitle.Location = new Point(1, 26);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Thực hành lắng nghe & phản hồi HTTP với System.Net.HttpListener (Chương 4)";

            // lblServerStatus
            this.lblServerStatus.Anchor = AnchorStyles.Right;
            this.lblServerStatus.BackColor = Color.FromArgb(255, 228, 230);
            this.lblServerStatus.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
            this.lblServerStatus.ForeColor = Color.FromArgb(190, 18, 60);
            this.lblServerStatus.Margin = new Padding(12, 0, 0, 0);
            this.lblServerStatus.Name = "lblServerStatus";
            this.lblServerStatus.Size = new Size(122, 28);
            this.lblServerStatus.Text = "● STOPPED";
            this.lblServerStatus.TextAlign = ContentAlignment.MiddleCenter;

            // pnlHeaderSep
            this.pnlHeaderSep.BackColor = Color.FromArgb(226, 232, 240);
            this.pnlHeaderSep.Dock = DockStyle.Fill;
            this.pnlHeaderSep.Margin = new Padding(0);
            this.pnlHeaderSep.Name = "pnlHeaderSep";

            // tlpContent
            this.tlpContent.BackColor = Color.FromArgb(241, 245, 249);
            this.tlpContent.ColumnCount = 1;
            this.tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpContent.RowCount = 2;
            this.tlpContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            this.tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpContent.Controls.Add(this.pnlControlBorder, 0, 0);
            this.tlpContent.Controls.Add(this.splitMain, 0, 1);
            this.tlpContent.Dock = DockStyle.Fill;
            this.tlpContent.Margin = new Padding(0);
            this.tlpContent.Name = "tlpContent";
            this.tlpContent.Padding = new Padding(14, 12, 14, 14);

            // pnlControlBorder
            this.pnlControlBorder.BackColor = Color.FromArgb(203, 213, 225);
            this.pnlControlBorder.Controls.Add(this.pnlControl);
            this.pnlControlBorder.Dock = DockStyle.Fill;
            this.pnlControlBorder.Margin = new Padding(0, 0, 0, 10);
            this.pnlControlBorder.Name = "pnlControlBorder";
            this.pnlControlBorder.Padding = new Padding(1);

            // pnlControl
            this.pnlControl.BackColor = Color.White;
            this.pnlControl.Controls.Add(this.tlpControl);
            this.pnlControl.Dock = DockStyle.Fill;
            this.pnlControl.Name = "pnlControl";
            this.pnlControl.Padding = new Padding(12, 8, 12, 8);

            // tlpControl
            this.tlpControl.ColumnCount = 6;
            this.tlpControl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tlpControl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpControl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tlpControl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 134F));
            this.tlpControl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 124F));
            this.tlpControl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
            this.tlpControl.RowCount = 1;
            this.tlpControl.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpControl.Controls.Add(this.lblPrefix, 0, 0);
            this.tlpControl.Controls.Add(this.pnlPrefixBorder, 1, 0);
            this.tlpControl.Controls.Add(this.lblAuth, 2, 0);
            this.tlpControl.Controls.Add(this.cboAuthScheme, 3, 0);
            this.tlpControl.Controls.Add(this.btnStart, 4, 0);
            this.tlpControl.Controls.Add(this.btnStop, 5, 0);
            this.tlpControl.Dock = DockStyle.Fill;
            this.tlpControl.Margin = new Padding(0);
            this.tlpControl.Name = "tlpControl";

            // lblPrefix
            this.lblPrefix.Anchor = AnchorStyles.Left;
            this.lblPrefix.AutoSize = true;
            this.lblPrefix.Font = new Font("Segoe UI Semibold", 9F);
            this.lblPrefix.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblPrefix.Margin = new Padding(0, 0, 8, 0);
            this.lblPrefix.Name = "lblPrefix";
            this.lblPrefix.Text = "Prefix URL:";

            // pnlPrefixBorder
            this.pnlPrefixBorder.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.pnlPrefixBorder.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlPrefixBorder.BorderStyle = BorderStyle.FixedSingle;
            this.pnlPrefixBorder.Controls.Add(this.txtPrefix);
            this.pnlPrefixBorder.Height = 32;
            this.pnlPrefixBorder.Margin = new Padding(0, 0, 14, 0);
            this.pnlPrefixBorder.Name = "pnlPrefixBorder";
            this.pnlPrefixBorder.Padding = new Padding(8, 5, 8, 4);

            // txtPrefix
            this.txtPrefix.BackColor = Color.FromArgb(248, 250, 252);
            this.txtPrefix.BorderStyle = BorderStyle.None;
            this.txtPrefix.Dock = DockStyle.Fill;
            this.txtPrefix.Font = new Font("Consolas", 10F);
            this.txtPrefix.ForeColor = Color.FromArgb(15, 23, 42);
            this.txtPrefix.Name = "txtPrefix";
            this.txtPrefix.PlaceholderText = "http://localhost:8080/";
            this.txtPrefix.TabIndex = 0;
            this.txtPrefix.Text = "http://localhost:8080/";

            // lblAuth
            this.lblAuth.Anchor = AnchorStyles.Left;
            this.lblAuth.AutoSize = true;
            this.lblAuth.Font = new Font("Segoe UI Semibold", 9F);
            this.lblAuth.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblAuth.Margin = new Padding(0, 0, 8, 0);
            this.lblAuth.Name = "lblAuth";
            this.lblAuth.Text = "Auth:";

            // cboAuthScheme
            this.cboAuthScheme.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.cboAuthScheme.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboAuthScheme.Font = new Font("Segoe UI", 9.5F);
            this.cboAuthScheme.ForeColor = Color.FromArgb(30, 41, 59);
            this.cboAuthScheme.FormattingEnabled = true;
            this.cboAuthScheme.Items.AddRange(new object[] {
                "Anonymous",
                "Basic",
                "Digest",
                "NTLM"
            });
            this.cboAuthScheme.Margin = new Padding(0, 0, 12, 0);
            this.cboAuthScheme.Name = "cboAuthScheme";
            this.cboAuthScheme.SelectedIndex = 0;
            this.cboAuthScheme.TabIndex = 1;

            // btnStart
            this.btnStart.BackColor = Color.FromArgb(5, 150, 105);
            this.btnStart.Cursor = Cursors.Hand;
            this.btnStart.Dock = DockStyle.Fill;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.FlatAppearance.MouseDownBackColor = Color.FromArgb(6, 95, 70);
            this.btnStart.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 120, 87);
            this.btnStart.FlatStyle = FlatStyle.Flat;
            this.btnStart.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            this.btnStart.ForeColor = Color.White;
            this.btnStart.Margin = new Padding(0, 1, 8, 1);
            this.btnStart.Name = "btnStart";
            this.btnStart.TabIndex = 2;
            this.btnStart.Text = "Start Server";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new EventHandler(this.btnStart_Click);

            // btnStop
            this.btnStop.BackColor = Color.FromArgb(225, 29, 72);
            this.btnStop.Cursor = Cursors.Hand;
            this.btnStop.Dock = DockStyle.Fill;
            this.btnStop.FlatAppearance.BorderSize = 0;
            this.btnStop.FlatAppearance.MouseDownBackColor = Color.FromArgb(159, 18, 57);
            this.btnStop.FlatAppearance.MouseOverBackColor = Color.FromArgb(190, 18, 60);
            this.btnStop.FlatStyle = FlatStyle.Flat;
            this.btnStop.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            this.btnStop.ForeColor = Color.White;
            this.btnStop.Margin = new Padding(0, 1, 0, 1);
            this.btnStop.Name = "btnStop";
            this.btnStop.TabIndex = 3;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new EventHandler(this.btnStop_Click);

            // splitMain
            this.splitMain.BackColor = Color.FromArgb(241, 245, 249);
            this.splitMain.Dock = DockStyle.Fill;
            this.splitMain.Margin = new Padding(0);
            this.splitMain.Name = "splitMain";
            this.splitMain.Orientation = Orientation.Vertical;
            this.splitMain.Size = new Size(1052, 560);
            this.splitMain.Panel1MinSize = 330;
            this.splitMain.Panel2MinSize = 420;
            this.splitMain.SplitterDistance = 400;
            this.splitMain.SplitterWidth = 8;
            this.splitMain.Panel1.Controls.Add(this.pnlConfigBorder);
            this.splitMain.Panel2.Controls.Add(this.splitTraffic);
            this.splitMain.TabIndex = 4;

            // pnlConfigBorder
            this.pnlConfigBorder.BackColor = Color.FromArgb(226, 232, 240);
            this.pnlConfigBorder.Controls.Add(this.tlpConfigCard);
            this.pnlConfigBorder.Dock = DockStyle.Fill;
            this.pnlConfigBorder.Name = "pnlConfigBorder";
            this.pnlConfigBorder.Padding = new Padding(1);

            // tlpConfigCard
            this.tlpConfigCard.BackColor = Color.White;
            this.tlpConfigCard.ColumnCount = 1;
            this.tlpConfigCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpConfigCard.RowCount = 3;
            this.tlpConfigCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            this.tlpConfigCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            this.tlpConfigCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpConfigCard.Controls.Add(this.pnlConfigHeader, 0, 0);
            this.tlpConfigCard.Controls.Add(this.pnlConfigHeaderSep, 0, 1);
            this.tlpConfigCard.Controls.Add(this.tlpConfig, 0, 2);
            this.tlpConfigCard.Dock = DockStyle.Fill;
            this.tlpConfigCard.Margin = new Padding(0);
            this.tlpConfigCard.Name = "tlpConfigCard";

            // pnlConfigHeader
            this.pnlConfigHeader.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlConfigHeader.Controls.Add(this.lblConfigTitle);
            this.pnlConfigHeader.Dock = DockStyle.Fill;
            this.pnlConfigHeader.Margin = new Padding(0);
            this.pnlConfigHeader.Name = "pnlConfigHeader";
            this.pnlConfigHeader.Padding = new Padding(12, 0, 12, 0);

            // lblConfigTitle
            this.lblConfigTitle.Dock = DockStyle.Fill;
            this.lblConfigTitle.Font = new Font("Segoe UI Bold", 8.25F, FontStyle.Bold);
            this.lblConfigTitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblConfigTitle.Name = "lblConfigTitle";
            this.lblConfigTitle.Text = "RESPONSE CONFIGURATION";
            this.lblConfigTitle.TextAlign = ContentAlignment.MiddleLeft;

            // pnlConfigHeaderSep
            this.pnlConfigHeaderSep.BackColor = Color.FromArgb(226, 232, 240);
            this.pnlConfigHeaderSep.Dock = DockStyle.Fill;
            this.pnlConfigHeaderSep.Margin = new Padding(0);
            this.pnlConfigHeaderSep.Name = "pnlConfigHeaderSep";

            // tlpConfig
            this.tlpConfig.ColumnCount = 1;
            this.tlpConfig.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpConfig.RowCount = 8;
            this.tlpConfig.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            this.tlpConfig.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            this.tlpConfig.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            this.tlpConfig.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            this.tlpConfig.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            this.tlpConfig.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            this.tlpConfig.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            this.tlpConfig.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpConfig.Controls.Add(this.lblRootFolder, 0, 0);
            this.tlpConfig.Controls.Add(this.tlpRootRow, 0, 1);
            this.tlpConfig.Controls.Add(this.tlpStatusMimeLabels, 0, 2);
            this.tlpConfig.Controls.Add(this.tlpStatusMimeInputs, 0, 3);
            this.tlpConfig.Controls.Add(this.lblSetCookie, 0, 4);
            this.tlpConfig.Controls.Add(this.pnlSetCookieBorder, 0, 5);
            this.tlpConfig.Controls.Add(this.lblRespBody, 0, 6);
            this.tlpConfig.Controls.Add(this.pnlTemplateWrap, 0, 7);
            this.tlpConfig.Dock = DockStyle.Fill;
            this.tlpConfig.Margin = new Padding(0);
            this.tlpConfig.Name = "tlpConfig";
            this.tlpConfig.Padding = new Padding(12);

            // lblRootFolder
            this.lblRootFolder.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblRootFolder.AutoSize = true;
            this.lblRootFolder.Font = new Font("Segoe UI Semibold", 8.75F);
            this.lblRootFolder.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblRootFolder.Margin = new Padding(0, 0, 0, 3);
            this.lblRootFolder.Name = "lblRootFolder";
            this.lblRootFolder.Text = "Thư mục Web Root (tùy chọn phục vụ file tĩnh):";

            // tlpRootRow
            this.tlpRootRow.ColumnCount = 2;
            this.tlpRootRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpRootRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
            this.tlpRootRow.RowCount = 1;
            this.tlpRootRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpRootRow.Controls.Add(this.pnlRootFolderBorder, 0, 0);
            this.tlpRootRow.Controls.Add(this.btnBrowseFolder, 1, 0);
            this.tlpRootRow.Dock = DockStyle.Fill;
            this.tlpRootRow.Margin = new Padding(0);
            this.tlpRootRow.Name = "tlpRootRow";

            // pnlRootFolderBorder
            this.pnlRootFolderBorder.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.pnlRootFolderBorder.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlRootFolderBorder.BorderStyle = BorderStyle.FixedSingle;
            this.pnlRootFolderBorder.Controls.Add(this.txtRootFolder);
            this.pnlRootFolderBorder.Height = 30;
            this.pnlRootFolderBorder.Margin = new Padding(0, 0, 8, 0);
            this.pnlRootFolderBorder.Name = "pnlRootFolderBorder";
            this.pnlRootFolderBorder.Padding = new Padding(7, 4, 7, 3);

            // txtRootFolder
            this.txtRootFolder.BackColor = Color.FromArgb(248, 250, 252);
            this.txtRootFolder.BorderStyle = BorderStyle.None;
            this.txtRootFolder.Dock = DockStyle.Fill;
            this.txtRootFolder.Font = new Font("Consolas", 9F);
            this.txtRootFolder.ForeColor = Color.FromArgb(15, 23, 42);
            this.txtRootFolder.Name = "txtRootFolder";
            this.txtRootFolder.PlaceholderText = "Chọn thư mục chứa index.html, CSS, ảnh...";
            this.txtRootFolder.TabIndex = 5;

            // btnBrowseFolder
            this.btnBrowseFolder.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.btnBrowseFolder.BackColor = Color.FromArgb(248, 250, 252);
            this.btnBrowseFolder.Cursor = Cursors.Hand;
            this.btnBrowseFolder.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            this.btnBrowseFolder.FlatAppearance.BorderSize = 1;
            this.btnBrowseFolder.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            this.btnBrowseFolder.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            this.btnBrowseFolder.FlatStyle = FlatStyle.Flat;
            this.btnBrowseFolder.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
            this.btnBrowseFolder.ForeColor = Color.FromArgb(51, 65, 85);
            this.btnBrowseFolder.Height = 30;
            this.btnBrowseFolder.Margin = new Padding(0);
            this.btnBrowseFolder.Name = "btnBrowseFolder";
            this.btnBrowseFolder.TabIndex = 6;
            this.btnBrowseFolder.Text = "Browse...";
            this.btnBrowseFolder.UseVisualStyleBackColor = false;
            this.btnBrowseFolder.Click += new EventHandler(this.btnBrowseFolder_Click);

            // tlpStatusMimeLabels
            this.tlpStatusMimeLabels.ColumnCount = 2;
            this.tlpStatusMimeLabels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            this.tlpStatusMimeLabels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            this.tlpStatusMimeLabels.RowCount = 1;
            this.tlpStatusMimeLabels.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpStatusMimeLabels.Controls.Add(this.lblRespStatus, 0, 0);
            this.tlpStatusMimeLabels.Controls.Add(this.lblRespContentType, 1, 0);
            this.tlpStatusMimeLabels.Dock = DockStyle.Fill;
            this.tlpStatusMimeLabels.Margin = new Padding(0);
            this.tlpStatusMimeLabels.Name = "tlpStatusMimeLabels";

            // lblRespStatus
            this.lblRespStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblRespStatus.AutoSize = true;
            this.lblRespStatus.Font = new Font("Segoe UI Semibold", 8.75F);
            this.lblRespStatus.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblRespStatus.Margin = new Padding(0, 0, 0, 2);
            this.lblRespStatus.Name = "lblRespStatus";
            this.lblRespStatus.Text = "Status Code:";

            // lblRespContentType
            this.lblRespContentType.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblRespContentType.AutoSize = true;
            this.lblRespContentType.Font = new Font("Segoe UI Semibold", 8.75F);
            this.lblRespContentType.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblRespContentType.Margin = new Padding(6, 0, 0, 2);
            this.lblRespContentType.Name = "lblRespContentType";
            this.lblRespContentType.Text = "Content-Type:";

            // tlpStatusMimeInputs
            this.tlpStatusMimeInputs.ColumnCount = 2;
            this.tlpStatusMimeInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            this.tlpStatusMimeInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            this.tlpStatusMimeInputs.RowCount = 1;
            this.tlpStatusMimeInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpStatusMimeInputs.Controls.Add(this.cboResponseStatus, 0, 0);
            this.tlpStatusMimeInputs.Controls.Add(this.cboResponseContentType, 1, 0);
            this.tlpStatusMimeInputs.Dock = DockStyle.Fill;
            this.tlpStatusMimeInputs.Margin = new Padding(0);
            this.tlpStatusMimeInputs.Name = "tlpStatusMimeInputs";

            // cboResponseStatus
            this.cboResponseStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.cboResponseStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboResponseStatus.Font = new Font("Consolas", 9F);
            this.cboResponseStatus.ForeColor = Color.FromArgb(30, 41, 59);
            this.cboResponseStatus.FormattingEnabled = true;
            this.cboResponseStatus.Items.AddRange(new object[] {
                "200 OK",
                "201 Created",
                "302 Found",
                "400 Bad Request",
                "401 Unauthorized",
                "404 Not Found",
                "500 Internal Server Error"
            });
            this.cboResponseStatus.Margin = new Padding(0, 0, 6, 0);
            this.cboResponseStatus.Name = "cboResponseStatus";
            this.cboResponseStatus.SelectedIndex = 0;
            this.cboResponseStatus.TabIndex = 7;

            // cboResponseContentType
            this.cboResponseContentType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.cboResponseContentType.Font = new Font("Consolas", 9F);
            this.cboResponseContentType.ForeColor = Color.FromArgb(30, 41, 59);
            this.cboResponseContentType.FormattingEnabled = true;
            this.cboResponseContentType.Items.AddRange(new object[] {
                "text/html; charset=utf-8",
                "application/json; charset=utf-8",
                "text/plain; charset=utf-8"
            });
            this.cboResponseContentType.Margin = new Padding(6, 0, 0, 0);
            this.cboResponseContentType.Name = "cboResponseContentType";
            this.cboResponseContentType.TabIndex = 8;
            this.cboResponseContentType.Text = "text/html; charset=utf-8";

            // lblSetCookie
            this.lblSetCookie.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblSetCookie.AutoSize = true;
            this.lblSetCookie.Font = new Font("Segoe UI Semibold", 8.75F);
            this.lblSetCookie.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblSetCookie.Margin = new Padding(0, 0, 0, 2);
            this.lblSetCookie.Name = "lblSetCookie";
            this.lblSetCookie.Text = "Set-Cookie Header (tùy chọn):";

            // pnlSetCookieBorder
            this.pnlSetCookieBorder.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.pnlSetCookieBorder.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlSetCookieBorder.BorderStyle = BorderStyle.FixedSingle;
            this.pnlSetCookieBorder.Controls.Add(this.txtSetCookie);
            this.pnlSetCookieBorder.Height = 30;
            this.pnlSetCookieBorder.Margin = new Padding(0);
            this.pnlSetCookieBorder.Name = "pnlSetCookieBorder";
            this.pnlSetCookieBorder.Padding = new Padding(7, 4, 7, 3);

            // txtSetCookie
            this.txtSetCookie.BackColor = Color.FromArgb(248, 250, 252);
            this.txtSetCookie.BorderStyle = BorderStyle.None;
            this.txtSetCookie.Dock = DockStyle.Fill;
            this.txtSetCookie.Font = new Font("Consolas", 9F);
            this.txtSetCookie.ForeColor = Color.FromArgb(15, 23, 42);
            this.txtSetCookie.Name = "txtSetCookie";
            this.txtSetCookie.PlaceholderText = "Ví dụ: session_id=NETLAB01; Path=/";
            this.txtSetCookie.TabIndex = 9;

            // lblRespBody
            this.lblRespBody.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblRespBody.AutoSize = true;
            this.lblRespBody.Font = new Font("Segoe UI Semibold", 8.75F);
            this.lblRespBody.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblRespBody.Margin = new Padding(0, 0, 0, 4);
            this.lblRespBody.Name = "lblRespBody";
            this.lblRespBody.Text = "Response Body Template (HTML / JSON / Text):";

            // pnlTemplateWrap
            this.pnlTemplateWrap.BackColor = Color.FromArgb(15, 23, 42);
            this.pnlTemplateWrap.Controls.Add(this.rtbResponseTemplate);
            this.pnlTemplateWrap.Dock = DockStyle.Fill;
            this.pnlTemplateWrap.Margin = new Padding(0);
            this.pnlTemplateWrap.Name = "pnlTemplateWrap";
            this.pnlTemplateWrap.Padding = new Padding(8);

            // rtbResponseTemplate
            this.rtbResponseTemplate.BackColor = Color.FromArgb(15, 23, 42);
            this.rtbResponseTemplate.BorderStyle = BorderStyle.None;
            this.rtbResponseTemplate.Dock = DockStyle.Fill;
            this.rtbResponseTemplate.Font = new Font("Consolas", 9.5F);
            this.rtbResponseTemplate.ForeColor = Color.FromArgb(226, 232, 240);
            this.rtbResponseTemplate.Name = "rtbResponseTemplate";
            this.rtbResponseTemplate.ScrollBars = RichTextBoxScrollBars.Both;
            this.rtbResponseTemplate.TabIndex = 10;
            this.rtbResponseTemplate.WordWrap = false;
            this.rtbResponseTemplate.Text =
                "<!DOCTYPE html>\n" +
                "<html lang=\"vi\">\n" +
                "<head>\n" +
                "  <meta charset=\"utf-8\" />\n" +
                "  <title>Mini HTTP Server</title>\n" +
                "</head>\n" +
                "<body>\n" +
                "  <h1>Xin chào từ HttpListener!</h1>\n" +
                "  <p>Đây là phản hồi mẫu từ Lab Chương 4.</p>\n" +
                "</body>\n" +
                "</html>";

            // splitTraffic
            this.splitTraffic.BackColor = Color.FromArgb(241, 245, 249);
            this.splitTraffic.Dock = DockStyle.Fill;
            this.splitTraffic.Name = "splitTraffic";
            this.splitTraffic.Orientation = Orientation.Horizontal;
            this.splitTraffic.Size = new Size(644, 560);
            this.splitTraffic.Panel1MinSize = 180;
            this.splitTraffic.Panel2MinSize = 180;
            this.splitTraffic.SplitterDistance = 276;
            this.splitTraffic.SplitterWidth = 8;
            this.splitTraffic.Panel1.Controls.Add(this.pnlRequestsBorder);
            this.splitTraffic.Panel2.Controls.Add(this.pnlInspectBorder);
            this.splitTraffic.TabIndex = 11;

            // pnlRequestsBorder
            this.pnlRequestsBorder.BackColor = Color.FromArgb(226, 232, 240);
            this.pnlRequestsBorder.Controls.Add(this.tlpRequestsCard);
            this.pnlRequestsBorder.Dock = DockStyle.Fill;
            this.pnlRequestsBorder.Name = "pnlRequestsBorder";
            this.pnlRequestsBorder.Padding = new Padding(1);

            // tlpRequestsCard
            this.tlpRequestsCard.BackColor = Color.White;
            this.tlpRequestsCard.ColumnCount = 1;
            this.tlpRequestsCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpRequestsCard.RowCount = 3;
            this.tlpRequestsCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            this.tlpRequestsCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            this.tlpRequestsCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpRequestsCard.Controls.Add(this.pnlReqListHeader, 0, 0);
            this.tlpRequestsCard.Controls.Add(this.pnlReqListSep, 0, 1);
            this.tlpRequestsCard.Controls.Add(this.dgvRequests, 0, 2);
            this.tlpRequestsCard.Dock = DockStyle.Fill;
            this.tlpRequestsCard.Margin = new Padding(0);
            this.tlpRequestsCard.Name = "tlpRequestsCard";

            // pnlReqListHeader
            this.pnlReqListHeader.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlReqListHeader.Controls.Add(this.tlpReqListHeader);
            this.pnlReqListHeader.Dock = DockStyle.Fill;
            this.pnlReqListHeader.Margin = new Padding(0);
            this.pnlReqListHeader.Name = "pnlReqListHeader";
            this.pnlReqListHeader.Padding = new Padding(12, 0, 10, 0);

            // tlpReqListHeader
            this.tlpReqListHeader.ColumnCount = 2;
            this.tlpReqListHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpReqListHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tlpReqListHeader.RowCount = 1;
            this.tlpReqListHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpReqListHeader.Controls.Add(this.lblTrafficTitle, 0, 0);
            this.tlpReqListHeader.Controls.Add(this.flpReqListActions, 1, 0);
            this.tlpReqListHeader.Dock = DockStyle.Fill;
            this.tlpReqListHeader.Margin = new Padding(0);
            this.tlpReqListHeader.Name = "tlpReqListHeader";

            // lblTrafficTitle
            this.lblTrafficTitle.Dock = DockStyle.Fill;
            this.lblTrafficTitle.Font = new Font("Segoe UI Bold", 8.25F, FontStyle.Bold);
            this.lblTrafficTitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblTrafficTitle.Name = "lblTrafficTitle";
            this.lblTrafficTitle.Text = "INCOMING HTTP REQUESTS";
            this.lblTrafficTitle.TextAlign = ContentAlignment.MiddleLeft;

            // flpReqListActions
            this.flpReqListActions.Anchor = AnchorStyles.Right;
            this.flpReqListActions.AutoSize = true;
            this.flpReqListActions.Controls.Add(this.lblRequestCount);
            this.flpReqListActions.Controls.Add(this.btnClearLog);
            this.flpReqListActions.FlowDirection = FlowDirection.LeftToRight;
            this.flpReqListActions.Margin = new Padding(0);
            this.flpReqListActions.Name = "flpReqListActions";
            this.flpReqListActions.WrapContents = false;

            // lblRequestCount
            this.lblRequestCount.BackColor = Color.FromArgb(226, 232, 240);
            this.lblRequestCount.Font = new Font("Consolas", 8.25F, FontStyle.Bold);
            this.lblRequestCount.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblRequestCount.Margin = new Padding(0, 2, 10, 0);
            this.lblRequestCount.Name = "lblRequestCount";
            this.lblRequestCount.Size = new Size(92, 22);
            this.lblRequestCount.Text = "0 requests";
            this.lblRequestCount.TextAlign = ContentAlignment.MiddleCenter;

            // btnClearLog
            this.btnClearLog.BackColor = Color.White;
            this.btnClearLog.Cursor = Cursors.Hand;
            this.btnClearLog.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            this.btnClearLog.FlatAppearance.BorderSize = 1;
            this.btnClearLog.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            this.btnClearLog.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            this.btnClearLog.FlatStyle = FlatStyle.Flat;
            this.btnClearLog.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
            this.btnClearLog.ForeColor = Color.FromArgb(51, 65, 85);
            this.btnClearLog.Margin = new Padding(0);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new Size(68, 26);
            this.btnClearLog.TabIndex = 12;
            this.btnClearLog.Text = "Clear";
            this.btnClearLog.UseVisualStyleBackColor = false;
            this.btnClearLog.Click += new EventHandler(this.btnClearLog_Click);

            // pnlReqListSep
            this.pnlReqListSep.BackColor = Color.FromArgb(226, 232, 240);
            this.pnlReqListSep.Dock = DockStyle.Fill;
            this.pnlReqListSep.Margin = new Padding(0);
            this.pnlReqListSep.Name = "pnlReqListSep";

            // dgvRequests
            this.dgvRequests.AllowUserToAddRows = false;
            this.dgvRequests.AllowUserToDeleteRows = false;
            this.dgvRequests.AllowUserToResizeRows = false;
            reqAltRowStyle.BackColor = Color.FromArgb(248, 250, 252);
            this.dgvRequests.AlternatingRowsDefaultCellStyle = reqAltRowStyle;
            this.dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRequests.BackgroundColor = Color.White;
            this.dgvRequests.BorderStyle = BorderStyle.None;
            this.dgvRequests.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRequests.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            reqHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            reqHeaderStyle.BackColor = Color.FromArgb(248, 250, 252);
            reqHeaderStyle.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
            reqHeaderStyle.ForeColor = Color.FromArgb(71, 85, 105);
            reqHeaderStyle.Padding = new Padding(8, 0, 8, 0);
            reqHeaderStyle.SelectionBackColor = Color.FromArgb(248, 250, 252);
            reqHeaderStyle.SelectionForeColor = Color.FromArgb(71, 85, 105);
            reqHeaderStyle.WrapMode = DataGridViewTriState.True;
            this.dgvRequests.ColumnHeadersDefaultCellStyle = reqHeaderStyle;
            this.dgvRequests.ColumnHeadersHeight = 34;
            this.dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRequests.Columns.AddRange(new DataGridViewColumn[] {
                this.colReqId,
                this.colReqTime,
                this.colReqMethod,
                this.colReqUrl,
                this.colReqClient,
                this.colReqStatus
            });
            reqCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            reqCellStyle.BackColor = Color.White;
            reqCellStyle.Font = new Font("Consolas", 8.75F);
            reqCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            reqCellStyle.Padding = new Padding(8, 0, 8, 0);
            reqCellStyle.SelectionBackColor = Color.FromArgb(209, 250, 229);
            reqCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            this.dgvRequests.DefaultCellStyle = reqCellStyle;
            this.dgvRequests.Dock = DockStyle.Fill;
            this.dgvRequests.EnableHeadersVisualStyles = false;
            this.dgvRequests.GridColor = Color.FromArgb(241, 245, 249);
            this.dgvRequests.Margin = new Padding(0);
            this.dgvRequests.Name = "dgvRequests";
            this.dgvRequests.ReadOnly = true;
            this.dgvRequests.RowHeadersVisible = false;
            this.dgvRequests.RowTemplate.Height = 30;
            this.dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvRequests.TabIndex = 13;
            this.dgvRequests.SelectionChanged += new EventHandler(this.dgvRequests_SelectionChanged);

            // colReqId
            colIdStyle.ForeColor = Color.FromArgb(100, 116, 139);
            this.colReqId.DefaultCellStyle = colIdStyle;
            this.colReqId.FillWeight = 8F;
            this.colReqId.HeaderText = "#";
            this.colReqId.Name = "colReqId";
            this.colReqId.ReadOnly = true;

            // colReqTime
            this.colReqTime.FillWeight = 16F;
            this.colReqTime.HeaderText = "Time";
            this.colReqTime.Name = "colReqTime";
            this.colReqTime.ReadOnly = true;

            // colReqMethod
            colMethodStyle.Font = new Font("Consolas", 8.75F, FontStyle.Bold);
            colMethodStyle.ForeColor = Color.FromArgb(79, 70, 229);
            this.colReqMethod.DefaultCellStyle = colMethodStyle;
            this.colReqMethod.FillWeight = 14F;
            this.colReqMethod.HeaderText = "Method";
            this.colReqMethod.Name = "colReqMethod";
            this.colReqMethod.ReadOnly = true;

            // colReqUrl
            this.colReqUrl.FillWeight = 34F;
            this.colReqUrl.HeaderText = "URL / Path";
            this.colReqUrl.Name = "colReqUrl";
            this.colReqUrl.ReadOnly = true;

            // colReqClient
            this.colReqClient.FillWeight = 16F;
            this.colReqClient.HeaderText = "Client IP";
            this.colReqClient.Name = "colReqClient";
            this.colReqClient.ReadOnly = true;

            // colReqStatus
            colStatusStyle.Font = new Font("Consolas", 8.75F, FontStyle.Bold);
            colStatusStyle.ForeColor = Color.FromArgb(5, 150, 105);
            this.colReqStatus.DefaultCellStyle = colStatusStyle;
            this.colReqStatus.FillWeight = 12F;
            this.colReqStatus.HeaderText = "Status";
            this.colReqStatus.Name = "colReqStatus";
            this.colReqStatus.ReadOnly = true;

            // pnlInspectBorder
            this.pnlInspectBorder.BackColor = Color.FromArgb(226, 232, 240);
            this.pnlInspectBorder.Controls.Add(this.pnlInspect);
            this.pnlInspectBorder.Dock = DockStyle.Fill;
            this.pnlInspectBorder.Name = "pnlInspectBorder";
            this.pnlInspectBorder.Padding = new Padding(1);

            // pnlInspect
            this.pnlInspect.BackColor = Color.White;
            this.pnlInspect.Controls.Add(this.tabInspector);
            this.pnlInspect.Dock = DockStyle.Fill;
            this.pnlInspect.Name = "pnlInspect";

            // tabInspector
            this.tabInspector.Controls.Add(this.tpReqHeaders);
            this.tabInspector.Controls.Add(this.tpReqPayload);
            this.tabInspector.Controls.Add(this.tpServerLog);
            this.tabInspector.Dock = DockStyle.Fill;
            this.tabInspector.Font = new Font("Segoe UI Semibold", 9F);
            this.tabInspector.ItemSize = new Size(146, 28);
            this.tabInspector.Name = "tabInspector";
            this.tabInspector.Padding = new Point(14, 5);
            this.tabInspector.SelectedIndex = 0;
            this.tabInspector.TabIndex = 14;

            // tpReqHeaders
            this.tpReqHeaders.BackColor = Color.White;
            this.tpReqHeaders.Controls.Add(this.dgvRequestHeaders);
            this.tpReqHeaders.Name = "tpReqHeaders";
            this.tpReqHeaders.Padding = new Padding(8);
            this.tpReqHeaders.Text = "Request Headers";

            // dgvRequestHeaders
            this.dgvRequestHeaders.AllowUserToAddRows = false;
            this.dgvRequestHeaders.AllowUserToDeleteRows = false;
            this.dgvRequestHeaders.AllowUserToResizeRows = false;
            hdrAltRowStyle.BackColor = Color.FromArgb(248, 250, 252);
            this.dgvRequestHeaders.AlternatingRowsDefaultCellStyle = hdrAltRowStyle;
            this.dgvRequestHeaders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRequestHeaders.BackgroundColor = Color.White;
            this.dgvRequestHeaders.BorderStyle = BorderStyle.None;
            this.dgvRequestHeaders.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRequestHeaders.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            hdrHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            hdrHeaderStyle.BackColor = Color.FromArgb(248, 250, 252);
            hdrHeaderStyle.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
            hdrHeaderStyle.ForeColor = Color.FromArgb(71, 85, 105);
            hdrHeaderStyle.Padding = new Padding(8, 0, 8, 0);
            hdrHeaderStyle.SelectionBackColor = Color.FromArgb(248, 250, 252);
            hdrHeaderStyle.SelectionForeColor = Color.FromArgb(71, 85, 105);
            hdrHeaderStyle.WrapMode = DataGridViewTriState.True;
            this.dgvRequestHeaders.ColumnHeadersDefaultCellStyle = hdrHeaderStyle;
            this.dgvRequestHeaders.ColumnHeadersHeight = 34;
            this.dgvRequestHeaders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRequestHeaders.Columns.AddRange(new DataGridViewColumn[] {
                this.colReqHeaderName,
                this.colReqHeaderValue
            });
            hdrCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            hdrCellStyle.BackColor = Color.White;
            hdrCellStyle.Font = new Font("Consolas", 9F);
            hdrCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            hdrCellStyle.Padding = new Padding(8, 0, 8, 0);
            hdrCellStyle.SelectionBackColor = Color.FromArgb(209, 250, 229);
            hdrCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            this.dgvRequestHeaders.DefaultCellStyle = hdrCellStyle;
            this.dgvRequestHeaders.Dock = DockStyle.Fill;
            this.dgvRequestHeaders.EnableHeadersVisualStyles = false;
            this.dgvRequestHeaders.GridColor = Color.FromArgb(241, 245, 249);
            this.dgvRequestHeaders.Name = "dgvRequestHeaders";
            this.dgvRequestHeaders.ReadOnly = true;
            this.dgvRequestHeaders.RowHeadersVisible = false;
            this.dgvRequestHeaders.RowTemplate.Height = 30;
            this.dgvRequestHeaders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvRequestHeaders.TabIndex = 15;

            // colReqHeaderName
            colHdrNameStyle.Font = new Font("Consolas", 9F, FontStyle.Bold);
            colHdrNameStyle.ForeColor = Color.FromArgb(13, 148, 136);
            this.colReqHeaderName.DefaultCellStyle = colHdrNameStyle;
            this.colReqHeaderName.FillWeight = 38F;
            this.colReqHeaderName.HeaderText = "Header";
            this.colReqHeaderName.Name = "colReqHeaderName";
            this.colReqHeaderName.ReadOnly = true;

            // colReqHeaderValue
            this.colReqHeaderValue.FillWeight = 62F;
            this.colReqHeaderValue.HeaderText = "Value";
            this.colReqHeaderValue.Name = "colReqHeaderValue";
            this.colReqHeaderValue.ReadOnly = true;

            // tpReqPayload
            this.tpReqPayload.BackColor = Color.White;
            this.tpReqPayload.Controls.Add(this.pnlReqPayloadWrap);
            this.tpReqPayload.Name = "tpReqPayload";
            this.tpReqPayload.Padding = new Padding(8);
            this.tpReqPayload.Text = "Request Body / Query";

            // pnlReqPayloadWrap
            this.pnlReqPayloadWrap.BackColor = Color.FromArgb(15, 23, 42);
            this.pnlReqPayloadWrap.Controls.Add(this.rtbRequestPayload);
            this.pnlReqPayloadWrap.Dock = DockStyle.Fill;
            this.pnlReqPayloadWrap.Name = "pnlReqPayloadWrap";
            this.pnlReqPayloadWrap.Padding = new Padding(8);

            // rtbRequestPayload
            this.rtbRequestPayload.BackColor = Color.FromArgb(15, 23, 42);
            this.rtbRequestPayload.BorderStyle = BorderStyle.None;
            this.rtbRequestPayload.Dock = DockStyle.Fill;
            this.rtbRequestPayload.Font = new Font("Consolas", 9.5F);
            this.rtbRequestPayload.ForeColor = Color.FromArgb(226, 232, 240);
            this.rtbRequestPayload.Name = "rtbRequestPayload";
            this.rtbRequestPayload.ReadOnly = true;
            this.rtbRequestPayload.ScrollBars = RichTextBoxScrollBars.Both;
            this.rtbRequestPayload.TabIndex = 16;
            this.rtbRequestPayload.Text = "";
            this.rtbRequestPayload.WordWrap = false;

            // tpServerLog
            this.tpServerLog.BackColor = Color.White;
            this.tpServerLog.Controls.Add(this.pnlServerLogWrap);
            this.tpServerLog.Name = "tpServerLog";
            this.tpServerLog.Padding = new Padding(8);
            this.tpServerLog.Text = "Server Console Log";

            // pnlServerLogWrap
            this.pnlServerLogWrap.BackColor = Color.FromArgb(15, 23, 42);
            this.pnlServerLogWrap.Controls.Add(this.rtbServerLog);
            this.pnlServerLogWrap.Dock = DockStyle.Fill;
            this.pnlServerLogWrap.Name = "pnlServerLogWrap";
            this.pnlServerLogWrap.Padding = new Padding(8);

            // rtbServerLog
            this.rtbServerLog.BackColor = Color.FromArgb(15, 23, 42);
            this.rtbServerLog.BorderStyle = BorderStyle.None;
            this.rtbServerLog.Dock = DockStyle.Fill;
            this.rtbServerLog.Font = new Font("Consolas", 9.5F);
            this.rtbServerLog.ForeColor = Color.FromArgb(226, 232, 240);
            this.rtbServerLog.Name = "rtbServerLog";
            this.rtbServerLog.ReadOnly = true;
            this.rtbServerLog.ScrollBars = RichTextBoxScrollBars.Both;
            this.rtbServerLog.TabIndex = 17;
            this.rtbServerLog.Text = "";
            this.rtbServerLog.WordWrap = false;

            // HttpServerLabForm
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(1080, 720);
            this.Controls.Add(this.tlpRoot);
            this.Font = new Font("Segoe UI", 9.5F);
            this.MinimumSize = new Size(900, 580);
            this.Name = "HttpServerLabForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Bài 2 — Mini HTTP Web Server";

            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.splitTraffic.Panel1.ResumeLayout(false);
            this.splitTraffic.Panel2.ResumeLayout(false);
            ((ISupportInitialize)(this.splitTraffic)).EndInit();
            this.splitTraffic.ResumeLayout(false);
            ((ISupportInitialize)(this.dgvRequests)).EndInit();
            ((ISupportInitialize)(this.dgvRequestHeaders)).EndInit();
            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.tlpHeader.ResumeLayout(false);
            this.tlpHeader.PerformLayout();
            this.pnlTitleBlock.ResumeLayout(false);
            this.pnlTitleBlock.PerformLayout();
            this.tlpContent.ResumeLayout(false);
            this.pnlControlBorder.ResumeLayout(false);
            this.pnlControl.ResumeLayout(false);
            this.tlpControl.ResumeLayout(false);
            this.tlpControl.PerformLayout();
            this.pnlPrefixBorder.ResumeLayout(false);
            this.pnlPrefixBorder.PerformLayout();
            this.pnlConfigBorder.ResumeLayout(false);
            this.tlpConfigCard.ResumeLayout(false);
            this.pnlConfigHeader.ResumeLayout(false);
            this.tlpConfig.ResumeLayout(false);
            this.tlpConfig.PerformLayout();
            this.tlpRootRow.ResumeLayout(false);
            this.pnlRootFolderBorder.ResumeLayout(false);
            this.pnlRootFolderBorder.PerformLayout();
            this.tlpStatusMimeLabels.ResumeLayout(false);
            this.tlpStatusMimeLabels.PerformLayout();
            this.tlpStatusMimeInputs.ResumeLayout(false);
            this.pnlSetCookieBorder.ResumeLayout(false);
            this.pnlSetCookieBorder.PerformLayout();
            this.pnlTemplateWrap.ResumeLayout(false);
            this.pnlRequestsBorder.ResumeLayout(false);
            this.tlpRequestsCard.ResumeLayout(false);
            this.pnlReqListHeader.ResumeLayout(false);
            this.tlpReqListHeader.ResumeLayout(false);
            this.flpReqListActions.ResumeLayout(false);
            this.flpReqListActions.PerformLayout();
            this.pnlInspectBorder.ResumeLayout(false);
            this.pnlInspect.ResumeLayout(false);
            this.tabInspector.ResumeLayout(false);
            this.tpReqHeaders.ResumeLayout(false);
            this.tpReqPayload.ResumeLayout(false);
            this.pnlReqPayloadWrap.ResumeLayout(false);
            this.tpServerLog.ResumeLayout(false);
            this.pnlServerLogWrap.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
