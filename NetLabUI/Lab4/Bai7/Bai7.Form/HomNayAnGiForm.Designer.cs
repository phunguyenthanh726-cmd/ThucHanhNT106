using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NetLabUI.Lab4.Bai7
{
    partial class HomNayAnGiForm
    {
        private IContainer components = null;

        private TableLayoutPanel tlpRoot = null!;
        private Panel pnlAccent = null!;
        private Panel pnlHeader = null!;
        private TableLayoutPanel tlpHeader = null!;
        private Panel pnlBrandBlock = null!;
        private Label lblBrandTitle = null!;
        private Label lblBrandSubtitle = null!;
        private FlowLayoutPanel flpHeaderActions = null!;
        private Button btnRandomDish = null!;
        private Button btnAddDish = null!;
        private Button btnRefresh = null!;
        private Panel pnlHeaderSep = null!;

        private Panel pnlBody = null!;
        private TabControl tabDishes = null!;
        private TabPage tpAllDishes = null!;
        private FlowLayoutPanel flpAllDishes = null!;
        private TabPage tpMyDishes = null!;
        private FlowLayoutPanel flpMyDishes = null!;

        private Panel pnlFooterSep = null!;
        private Panel pnlFooter = null!;
        private TableLayoutPanel tlpFooter = null!;
        private FlowLayoutPanel flpAuthBar = null!;
        private Label lblAuthStatus = null!;
        private Button btnOpenLogin = null!;
        private Button btnOpenSignUp = null!;
        private Button btnViewProfile = null!;
        private Button btnLogout = null!;
        private FlowLayoutPanel flpPagination = null!;
        private Button btnPrevPage = null!;
        private Label lblPage = null!;
        private ComboBox cboPage = null!;
        private Button btnNextPage = null!;
        private Label lblPageSize = null!;
        private ComboBox cboPageSize = null!;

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
            pnlHeader = new Panel();
            tlpHeader = new TableLayoutPanel();
            pnlBrandBlock = new Panel();
            lblBrandSubtitle = new Label();
            lblBrandTitle = new Label();
            flpHeaderActions = new FlowLayoutPanel();
            btnRandomDish = new Button();
            btnAddDish = new Button();
            btnRefresh = new Button();
            pnlHeaderSep = new Panel();
            pnlBody = new Panel();
            tabDishes = new TabControl();
            tpAllDishes = new TabPage();
            flpAllDishes = new FlowLayoutPanel();
            tpMyDishes = new TabPage();
            flpMyDishes = new FlowLayoutPanel();
            pnlFooterSep = new Panel();
            pnlFooter = new Panel();
            tlpFooter = new TableLayoutPanel();
            flpAuthBar = new FlowLayoutPanel();
            lblAuthStatus = new Label();
            btnOpenLogin = new Button();
            btnOpenSignUp = new Button();
            btnViewProfile = new Button();
            btnLogout = new Button();
            flpPagination = new FlowLayoutPanel();
            btnPrevPage = new Button();
            lblPage = new Label();
            cboPage = new ComboBox();
            btnNextPage = new Button();
            lblPageSize = new Label();
            cboPageSize = new ComboBox();
            tlpRoot.SuspendLayout();
            pnlHeader.SuspendLayout();
            tlpHeader.SuspendLayout();
            pnlBrandBlock.SuspendLayout();
            flpHeaderActions.SuspendLayout();
            pnlBody.SuspendLayout();
            tabDishes.SuspendLayout();
            tpAllDishes.SuspendLayout();
            tpMyDishes.SuspendLayout();
            pnlFooter.SuspendLayout();
            tlpFooter.SuspendLayout();
            flpAuthBar.SuspendLayout();
            flpPagination.SuspendLayout();
            SuspendLayout();
            // 
            // tlpRoot
            // 
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(pnlAccent, 0, 0);
            tlpRoot.Controls.Add(pnlHeader, 0, 1);
            tlpRoot.Controls.Add(pnlHeaderSep, 0, 2);
            tlpRoot.Controls.Add(pnlBody, 0, 3);
            tlpRoot.Controls.Add(pnlFooterSep, 0, 4);
            tlpRoot.Controls.Add(pnlFooter, 0, 5);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 6;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 4F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            tlpRoot.Size = new Size(980, 700);
            tlpRoot.TabIndex = 0;
            // 
            // pnlAccent
            // 
            pnlAccent.BackColor = Color.FromArgb(234, 88, 12);
            pnlAccent.Dock = DockStyle.Fill;
            pnlAccent.Location = new Point(0, 0);
            pnlAccent.Margin = new Padding(0);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(980, 4);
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
            pnlHeader.Padding = new Padding(16, 10, 16, 10);
            pnlHeader.Size = new Size(980, 68);
            pnlHeader.TabIndex = 1;
            // 
            // tlpHeader
            // 
            tlpHeader.ColumnCount = 2;
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle());
            tlpHeader.Controls.Add(pnlBrandBlock, 0, 0);
            tlpHeader.Controls.Add(flpHeaderActions, 1, 0);
            tlpHeader.Dock = DockStyle.Fill;
            tlpHeader.Location = new Point(16, 10);
            tlpHeader.Margin = new Padding(0);
            tlpHeader.Name = "tlpHeader";
            tlpHeader.RowCount = 1;
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpHeader.Size = new Size(948, 48);
            tlpHeader.TabIndex = 0;
            // 
            // pnlBrandBlock
            // 
            pnlBrandBlock.Controls.Add(lblBrandSubtitle);
            pnlBrandBlock.Controls.Add(lblBrandTitle);
            pnlBrandBlock.Dock = DockStyle.Fill;
            pnlBrandBlock.Location = new Point(0, 0);
            pnlBrandBlock.Margin = new Padding(0);
            pnlBrandBlock.Name = "pnlBrandBlock";
            pnlBrandBlock.Size = new Size(574, 48);
            pnlBrandBlock.TabIndex = 0;
            // 
            // lblBrandSubtitle
            // 
            lblBrandSubtitle.AutoSize = true;
            lblBrandSubtitle.Font = new Font("Segoe UI", 8.75F);
            lblBrandSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblBrandSubtitle.Location = new Point(2, 28);
            lblBrandSubtitle.Name = "lblBrandSubtitle";
            lblBrandSubtitle.Size = new Size(423, 20);
            lblBrandSubtitle.TabIndex = 0;
            lblBrandSubtitle.Text = "NT106 Lab 4 · REST API CRUD & JWT Authentication (HttpClient)";
            // 
            // lblBrandTitle
            // 
            lblBrandTitle.AutoSize = true;
            lblBrandTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblBrandTitle.ForeColor = Color.FromArgb(220, 38, 38);
            lblBrandTitle.Location = new Point(0, 0);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(224, 35);
            lblBrandTitle.TabIndex = 1;
            lblBrandTitle.Text = "HÔM NAY ĂN GÌ?";
            // 
            // flpHeaderActions
            // 
            flpHeaderActions.Anchor = AnchorStyles.Right;
            flpHeaderActions.AutoSize = true;
            flpHeaderActions.Controls.Add(btnRandomDish);
            flpHeaderActions.Controls.Add(btnAddDish);
            flpHeaderActions.Controls.Add(btnRefresh);
            flpHeaderActions.Location = new Point(586, 6);
            flpHeaderActions.Margin = new Padding(12, 0, 0, 0);
            flpHeaderActions.Name = "flpHeaderActions";
            flpHeaderActions.Size = new Size(362, 36);
            flpHeaderActions.TabIndex = 1;
            flpHeaderActions.WrapContents = false;
            // 
            // btnRandomDish
            // 
            btnRandomDish.BackColor = Color.FromArgb(234, 88, 12);
            btnRandomDish.Cursor = Cursors.Hand;
            btnRandomDish.FlatAppearance.BorderSize = 0;
            btnRandomDish.FlatAppearance.MouseDownBackColor = Color.FromArgb(154, 52, 18);
            btnRandomDish.FlatAppearance.MouseOverBackColor = Color.FromArgb(194, 65, 12);
            btnRandomDish.FlatStyle = FlatStyle.Flat;
            btnRandomDish.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnRandomDish.ForeColor = Color.White;
            btnRandomDish.Location = new Point(0, 0);
            btnRandomDish.Margin = new Padding(0, 0, 8, 0);
            btnRandomDish.Name = "btnRandomDish";
            btnRandomDish.Size = new Size(128, 36);
            btnRandomDish.TabIndex = 0;
            btnRandomDish.Text = "Ăn gì giờ?";
            btnRandomDish.UseVisualStyleBackColor = false;
            btnRandomDish.Click += btnRandomDish_Click;
            // 
            // btnAddDish
            // 
            btnAddDish.BackColor = Color.FromArgb(5, 150, 105);
            btnAddDish.Cursor = Cursors.Hand;
            btnAddDish.FlatAppearance.BorderSize = 0;
            btnAddDish.FlatAppearance.MouseDownBackColor = Color.FromArgb(6, 95, 70);
            btnAddDish.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 120, 87);
            btnAddDish.FlatStyle = FlatStyle.Flat;
            btnAddDish.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnAddDish.ForeColor = Color.White;
            btnAddDish.Location = new Point(136, 0);
            btnAddDish.Margin = new Padding(0, 0, 8, 0);
            btnAddDish.Name = "btnAddDish";
            btnAddDish.Size = new Size(134, 36);
            btnAddDish.TabIndex = 1;
            btnAddDish.Text = "+ Thêm món ăn";
            btnAddDish.UseVisualStyleBackColor = false;
            btnAddDish.Click += btnAddDish_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(248, 250, 252);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefresh.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(51, 65, 85);
            btnRefresh.Location = new Point(278, 0);
            btnRefresh.Margin = new Padding(0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(84, 36);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Tải lại";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // pnlHeaderSep
            // 
            pnlHeaderSep.BackColor = Color.FromArgb(226, 232, 240);
            pnlHeaderSep.Dock = DockStyle.Fill;
            pnlHeaderSep.Location = new Point(0, 72);
            pnlHeaderSep.Margin = new Padding(0);
            pnlHeaderSep.Name = "pnlHeaderSep";
            pnlHeaderSep.Size = new Size(980, 1);
            pnlHeaderSep.TabIndex = 2;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(241, 245, 249);
            pnlBody.Controls.Add(tabDishes);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 73);
            pnlBody.Margin = new Padding(0);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(14, 12, 14, 12);
            pnlBody.Size = new Size(980, 572);
            pnlBody.TabIndex = 3;
            // 
            // tabDishes
            // 
            tabDishes.Controls.Add(tpAllDishes);
            tabDishes.Controls.Add(tpMyDishes);
            tabDishes.Dock = DockStyle.Fill;
            tabDishes.Font = new Font("Segoe UI Semibold", 9.5F);
            tabDishes.ItemSize = new Size(164, 30);
            tabDishes.Location = new Point(14, 12);
            tabDishes.Name = "tabDishes";
            tabDishes.Padding = new Point(16, 6);
            tabDishes.SelectedIndex = 0;
            tabDishes.Size = new Size(952, 548);
            tabDishes.TabIndex = 3;
            tabDishes.SelectedIndexChanged += tabDishes_SelectedIndexChanged;
            // 
            // tpAllDishes
            // 
            tpAllDishes.BackColor = Color.FromArgb(248, 250, 252);
            tpAllDishes.Controls.Add(flpAllDishes);
            tpAllDishes.Location = new Point(4, 34);
            tpAllDishes.Name = "tpAllDishes";
            tpAllDishes.Size = new Size(944, 510);
            tpAllDishes.TabIndex = 0;
            tpAllDishes.Text = "Tất cả cộng đồng";
            // 
            // flpAllDishes
            // 
            flpAllDishes.AutoScroll = true;
            flpAllDishes.BackColor = Color.FromArgb(248, 250, 252);
            flpAllDishes.Dock = DockStyle.Fill;
            flpAllDishes.FlowDirection = FlowDirection.TopDown;
            flpAllDishes.Location = new Point(0, 0);
            flpAllDishes.Name = "flpAllDishes";
            flpAllDishes.Padding = new Padding(12);
            flpAllDishes.Size = new Size(944, 510);
            flpAllDishes.TabIndex = 0;
            flpAllDishes.WrapContents = false;
            // 
            // tpMyDishes
            // 
            tpMyDishes.BackColor = Color.FromArgb(248, 250, 252);
            tpMyDishes.Controls.Add(flpMyDishes);
            tpMyDishes.Location = new Point(4, 34);
            tpMyDishes.Name = "tpMyDishes";
            tpMyDishes.Size = new Size(944, 510);
            tpMyDishes.TabIndex = 1;
            tpMyDishes.Text = "Tôi đóng góp";
            // 
            // flpMyDishes
            // 
            flpMyDishes.AutoScroll = true;
            flpMyDishes.BackColor = Color.FromArgb(248, 250, 252);
            flpMyDishes.Dock = DockStyle.Fill;
            flpMyDishes.FlowDirection = FlowDirection.TopDown;
            flpMyDishes.Location = new Point(0, 0);
            flpMyDishes.Name = "flpMyDishes";
            flpMyDishes.Padding = new Padding(12);
            flpMyDishes.Size = new Size(944, 510);
            flpMyDishes.TabIndex = 0;
            flpMyDishes.WrapContents = false;
            // 
            // pnlFooterSep
            // 
            pnlFooterSep.BackColor = Color.FromArgb(226, 232, 240);
            pnlFooterSep.Dock = DockStyle.Fill;
            pnlFooterSep.Location = new Point(0, 645);
            pnlFooterSep.Margin = new Padding(0);
            pnlFooterSep.Name = "pnlFooterSep";
            pnlFooterSep.Size = new Size(980, 1);
            pnlFooterSep.TabIndex = 4;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(tlpFooter);
            pnlFooter.Dock = DockStyle.Fill;
            pnlFooter.Location = new Point(0, 646);
            pnlFooter.Margin = new Padding(0);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(14, 0, 14, 0);
            pnlFooter.Size = new Size(980, 54);
            pnlFooter.TabIndex = 5;
            // 
            // tlpFooter
            // 
            tlpFooter.ColumnCount = 2;
            tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFooter.ColumnStyles.Add(new ColumnStyle());
            tlpFooter.Controls.Add(flpAuthBar, 0, 0);
            tlpFooter.Controls.Add(flpPagination, 1, 0);
            tlpFooter.Dock = DockStyle.Fill;
            tlpFooter.Location = new Point(14, 0);
            tlpFooter.Margin = new Padding(0);
            tlpFooter.Name = "tlpFooter";
            tlpFooter.RowCount = 1;
            tlpFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpFooter.Size = new Size(952, 54);
            tlpFooter.TabIndex = 0;
            // 
            // flpAuthBar
            // 
            flpAuthBar.Anchor = AnchorStyles.Left;
            flpAuthBar.AutoSize = true;
            flpAuthBar.Controls.Add(lblAuthStatus);
            flpAuthBar.Controls.Add(btnOpenLogin);
            flpAuthBar.Controls.Add(btnOpenSignUp);
            flpAuthBar.Controls.Add(btnViewProfile);
            flpAuthBar.Controls.Add(btnLogout);
            flpAuthBar.Location = new Point(0, 11);
            flpAuthBar.Margin = new Padding(0);
            flpAuthBar.Name = "flpAuthBar";
            flpAuthBar.Size = new Size(526, 32);
            flpAuthBar.TabIndex = 0;
            flpAuthBar.WrapContents = false;
            // 
            // lblAuthStatus
            // 
            lblAuthStatus.AutoSize = true;
            lblAuthStatus.BackColor = Color.FromArgb(255, 228, 230);
            lblAuthStatus.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblAuthStatus.ForeColor = Color.FromArgb(190, 18, 60);
            lblAuthStatus.Location = new Point(0, 1);
            lblAuthStatus.Margin = new Padding(0, 1, 10, 0);
            lblAuthStatus.Name = "lblAuthStatus";
            lblAuthStatus.Size = new Size(135, 20);
            lblAuthStatus.TabIndex = 0;
            lblAuthStatus.Text = "● Chưa đăng nhập";
            lblAuthStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnOpenLogin
            // 
            btnOpenLogin.AutoSize = true;
            btnOpenLogin.BackColor = Color.FromArgb(79, 70, 229);
            btnOpenLogin.Cursor = Cursors.Hand;
            btnOpenLogin.FlatAppearance.BorderSize = 0;
            btnOpenLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 48, 163);
            btnOpenLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 56, 202);
            btnOpenLogin.FlatStyle = FlatStyle.Flat;
            btnOpenLogin.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnOpenLogin.ForeColor = Color.White;
            btnOpenLogin.Location = new Point(145, 0);
            btnOpenLogin.Margin = new Padding(0, 0, 6, 0);
            btnOpenLogin.Name = "btnOpenLogin";
            btnOpenLogin.Size = new Size(95, 30);
            btnOpenLogin.TabIndex = 4;
            btnOpenLogin.Text = "Đăng nhập";
            btnOpenLogin.UseVisualStyleBackColor = false;
            btnOpenLogin.Click += btnOpenLogin_Click;
            // 
            // btnOpenSignUp
            // 
            btnOpenSignUp.AutoSize = true;
            btnOpenSignUp.BackColor = Color.FromArgb(248, 250, 252);
            btnOpenSignUp.Cursor = Cursors.Hand;
            btnOpenSignUp.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnOpenSignUp.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnOpenSignUp.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnOpenSignUp.FlatStyle = FlatStyle.Flat;
            btnOpenSignUp.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnOpenSignUp.ForeColor = Color.FromArgb(51, 65, 85);
            btnOpenSignUp.Location = new Point(246, 0);
            btnOpenSignUp.Margin = new Padding(0, 0, 6, 0);
            btnOpenSignUp.Name = "btnOpenSignUp";
            btnOpenSignUp.Size = new Size(80, 32);
            btnOpenSignUp.TabIndex = 5;
            btnOpenSignUp.Text = "Đăng ký";
            btnOpenSignUp.UseVisualStyleBackColor = false;
            btnOpenSignUp.Click += btnOpenSignUp_Click;
            // 
            // btnViewProfile
            // 
            btnViewProfile.AutoSize = true;
            btnViewProfile.BackColor = Color.FromArgb(248, 250, 252);
            btnViewProfile.Cursor = Cursors.Hand;
            btnViewProfile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnViewProfile.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnViewProfile.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnViewProfile.FlatStyle = FlatStyle.Flat;
            btnViewProfile.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnViewProfile.ForeColor = Color.FromArgb(51, 65, 85);
            btnViewProfile.Location = new Point(332, 0);
            btnViewProfile.Margin = new Padding(0, 0, 6, 0);
            btnViewProfile.Name = "btnViewProfile";
            btnViewProfile.Size = new Size(98, 32);
            btnViewProfile.TabIndex = 6;
            btnViewProfile.Text = "Hồ sơ";
            btnViewProfile.UseVisualStyleBackColor = false;
            btnViewProfile.Click += btnViewProfile_Click;
            // 
            // btnLogout
            // 
            btnLogout.AutoSize = true;
            btnLogout.BackColor = Color.FromArgb(225, 29, 72);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseDownBackColor = Color.FromArgb(159, 18, 57);
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(190, 18, 60);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(436, 0);
            btnLogout.Margin = new Padding(0);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(90, 30);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // flpPagination
            // 
            flpPagination.Anchor = AnchorStyles.Right;
            flpPagination.AutoSize = true;
            flpPagination.Controls.Add(btnPrevPage);
            flpPagination.Controls.Add(lblPage);
            flpPagination.Controls.Add(cboPage);
            flpPagination.Controls.Add(btnNextPage);
            flpPagination.Controls.Add(lblPageSize);
            flpPagination.Controls.Add(cboPageSize);
            flpPagination.Location = new Point(669, 13);
            flpPagination.Margin = new Padding(12, 0, 0, 0);
            flpPagination.Name = "flpPagination";
            flpPagination.Size = new Size(283, 28);
            flpPagination.TabIndex = 1;
            flpPagination.WrapContents = false;
            // 
            // btnPrevPage
            // 
            btnPrevPage.BackColor = Color.FromArgb(248, 250, 252);
            btnPrevPage.Cursor = Cursors.Hand;
            btnPrevPage.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnPrevPage.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnPrevPage.FlatStyle = FlatStyle.Flat;
            btnPrevPage.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnPrevPage.ForeColor = Color.FromArgb(51, 65, 85);
            btnPrevPage.Location = new Point(0, 0);
            btnPrevPage.Margin = new Padding(0, 0, 6, 0);
            btnPrevPage.Name = "btnPrevPage";
            btnPrevPage.Size = new Size(30, 28);
            btnPrevPage.TabIndex = 8;
            btnPrevPage.Text = "◀";
            btnPrevPage.UseVisualStyleBackColor = false;
            btnPrevPage.Click += btnPrevPage_Click;
            // 
            // lblPage
            // 
            lblPage.AutoSize = true;
            lblPage.Font = new Font("Segoe UI Semibold", 8.75F);
            lblPage.ForeColor = Color.FromArgb(71, 85, 105);
            lblPage.Location = new Point(36, 6);
            lblPage.Margin = new Padding(0, 6, 6, 0);
            lblPage.Name = "lblPage";
            lblPage.Size = new Size(43, 20);
            lblPage.TabIndex = 9;
            lblPage.Text = "Page";
            // 
            // cboPage
            // 
            cboPage.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPage.Font = new Font("Consolas", 9F);
            cboPage.FormattingEnabled = true;
            cboPage.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" });
            cboPage.Location = new Point(85, 2);
            cboPage.Margin = new Padding(0, 2, 6, 0);
            cboPage.Name = "cboPage";
            cboPage.Size = new Size(52, 26);
            cboPage.TabIndex = 9;
            cboPage.SelectedIndexChanged += cboPage_SelectedIndexChanged;
            cboPage.SelectionChangeCommitted += cboPage_SelectionChangeCommitted;
            // 
            // btnNextPage
            // 
            btnNextPage.BackColor = Color.FromArgb(248, 250, 252);
            btnNextPage.Cursor = Cursors.Hand;
            btnNextPage.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnNextPage.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnNextPage.FlatStyle = FlatStyle.Flat;
            btnNextPage.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnNextPage.ForeColor = Color.FromArgb(51, 65, 85);
            btnNextPage.Location = new Point(143, 0);
            btnNextPage.Margin = new Padding(0, 0, 12, 0);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Size = new Size(30, 28);
            btnNextPage.TabIndex = 10;
            btnNextPage.Text = "▶";
            btnNextPage.UseVisualStyleBackColor = false;
            btnNextPage.Click += btnNextPage_Click;
            // 
            // lblPageSize
            // 
            lblPageSize.AutoSize = true;
            lblPageSize.Font = new Font("Segoe UI Semibold", 8.75F);
            lblPageSize.ForeColor = Color.FromArgb(71, 85, 105);
            lblPageSize.Location = new Point(185, 6);
            lblPageSize.Margin = new Padding(0, 6, 6, 0);
            lblPageSize.Name = "lblPageSize";
            lblPageSize.Size = new Size(36, 20);
            lblPageSize.TabIndex = 11;
            lblPageSize.Text = "Size";
            // 
            // cboPageSize
            // 
            cboPageSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPageSize.Font = new Font("Consolas", 9F);
            cboPageSize.FormattingEnabled = true;
            cboPageSize.Items.AddRange(new object[] { "5", "10", "20" });
            cboPageSize.Location = new Point(227, 2);
            cboPageSize.Margin = new Padding(0, 2, 0, 0);
            cboPageSize.Name = "cboPageSize";
            cboPageSize.Size = new Size(56, 26);
            cboPageSize.TabIndex = 11;
            cboPageSize.SelectedIndexChanged += cboPageSize_SelectedIndexChanged;
            // 
            // HomNayAnGiForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(980, 700);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(840, 580);
            Name = "HomNayAnGiForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lab 4 · Bài 7 — Hôm Nay Ăn Gì?";
            tlpRoot.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            pnlBrandBlock.ResumeLayout(false);
            pnlBrandBlock.PerformLayout();
            flpHeaderActions.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            tabDishes.ResumeLayout(false);
            tpAllDishes.ResumeLayout(false);
            tpMyDishes.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            tlpFooter.ResumeLayout(false);
            tlpFooter.PerformLayout();
            flpAuthBar.ResumeLayout(false);
            flpAuthBar.PerformLayout();
            flpPagination.ResumeLayout(false);
            flpPagination.PerformLayout();
            ResumeLayout(false);
        }
    }
}
