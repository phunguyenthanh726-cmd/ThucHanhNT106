using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NetLabUI.Lab4.Bai7
{
    partial class SignUpForm
    {
        private IContainer components = null;

        private TableLayoutPanel tlpRoot = null!;
        private Panel pnlAccent = null!;
        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Panel pnlHeaderSep = null!;
        private Panel pnlBody = null!;
        private Panel pnlCardBorder = null!;
        private Panel pnlCard = null!;
        private TableLayoutPanel tlpForm = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private Label lblEmail = null!;
        private TextBox txtEmail = null!;
        private TableLayoutPanel tlpNameLabels = null!;
        private Label lblFirstName = null!;
        private Label lblLastName = null!;
        private TableLayoutPanel tlpNameInputs = null!;
        private TextBox txtFirstName = null!;
        private TextBox txtLastName = null!;
        private Label lblPhone = null!;
        private TextBox txtPhone = null!;
        private TableLayoutPanel tlpBirthLangLabels = null!;
        private Label lblBirthday = null!;
        private Label lblLanguage = null!;
        private TableLayoutPanel tlpBirthLangInputs = null!;
        private DateTimePicker dtpBirthday = null!;
        private ComboBox cboLanguage = null!;
        private Label lblSex = null!;
        private FlowLayoutPanel flpSex = null!;
        private RadioButton rbMale = null!;
        private RadioButton rbFemale = null!;
        private Panel pnlActions = null!;
        private TableLayoutPanel tlpActions = null!;
        private Button btnClear = null!;
        private Button btnSubmit = null!;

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
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlHeaderSep = new Panel();
            pnlBody = new Panel();
            pnlCardBorder = new Panel();
            pnlCard = new Panel();
            tlpForm = new TableLayoutPanel();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            tlpNameLabels = new TableLayoutPanel();
            lblFirstName = new Label();
            lblLastName = new Label();
            tlpNameInputs = new TableLayoutPanel();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            tlpBirthLangLabels = new TableLayoutPanel();
            lblBirthday = new Label();
            lblLanguage = new Label();
            tlpBirthLangInputs = new TableLayoutPanel();
            dtpBirthday = new DateTimePicker();
            cboLanguage = new ComboBox();
            lblSex = new Label();
            flpSex = new FlowLayoutPanel();
            rbMale = new RadioButton();
            rbFemale = new RadioButton();
            pnlActions = new Panel();
            tlpActions = new TableLayoutPanel();
            btnClear = new Button();
            btnSubmit = new Button();
            tlpRoot.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlCardBorder.SuspendLayout();
            pnlCard.SuspendLayout();
            tlpForm.SuspendLayout();
            tlpNameLabels.SuspendLayout();
            tlpNameInputs.SuspendLayout();
            tlpBirthLangLabels.SuspendLayout();
            tlpBirthLangInputs.SuspendLayout();
            flpSex.SuspendLayout();
            pnlActions.SuspendLayout();
            tlpActions.SuspendLayout();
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
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 4;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 4F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Size = new Size(500, 570);
            tlpRoot.TabIndex = 0;
            // 
            // pnlAccent
            // 
            pnlAccent.BackColor = Color.FromArgb(5, 150, 105);
            pnlAccent.Dock = DockStyle.Fill;
            pnlAccent.Location = new Point(0, 0);
            pnlAccent.Margin = new Padding(0);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(500, 4);
            pnlAccent.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(0, 4);
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(500, 62);
            pnlHeader.TabIndex = 1;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 8.75F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(19, 35);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(179, 20);
            lblSubtitle.TabIndex = 0;
            lblSubtitle.Text = "POST /api/v1/user/signup";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(18, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(235, 30);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "TẠO TÀI KHOẢN MỚI";
            // 
            // pnlHeaderSep
            // 
            pnlHeaderSep.BackColor = Color.FromArgb(226, 232, 240);
            pnlHeaderSep.Dock = DockStyle.Fill;
            pnlHeaderSep.Location = new Point(0, 66);
            pnlHeaderSep.Margin = new Padding(0);
            pnlHeaderSep.Name = "pnlHeaderSep";
            pnlHeaderSep.Size = new Size(500, 1);
            pnlHeaderSep.TabIndex = 2;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(241, 245, 249);
            pnlBody.Controls.Add(pnlCardBorder);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 67);
            pnlBody.Margin = new Padding(0);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(16);
            pnlBody.Size = new Size(500, 503);
            pnlBody.TabIndex = 3;
            // 
            // pnlCardBorder
            // 
            pnlCardBorder.BackColor = Color.FromArgb(226, 232, 240);
            pnlCardBorder.Controls.Add(pnlCard);
            pnlCardBorder.Dock = DockStyle.Fill;
            pnlCardBorder.Location = new Point(16, 16);
            pnlCardBorder.Name = "pnlCardBorder";
            pnlCardBorder.Padding = new Padding(1);
            pnlCardBorder.Size = new Size(468, 471);
            pnlCardBorder.TabIndex = 0;
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(tlpForm);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(1, 1);
            pnlCard.Name = "pnlCard";
            pnlCard.Padding = new Padding(16, 12, 16, 14);
            pnlCard.Size = new Size(466, 469);
            pnlCard.TabIndex = 0;
            // 
            // tlpForm
            // 
            tlpForm.ColumnCount = 1;
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpForm.Controls.Add(lblUsername, 0, 0);
            tlpForm.Controls.Add(txtUsername, 0, 1);
            tlpForm.Controls.Add(lblPassword, 0, 2);
            tlpForm.Controls.Add(txtPassword, 0, 3);
            tlpForm.Controls.Add(lblEmail, 0, 4);
            tlpForm.Controls.Add(txtEmail, 0, 5);
            tlpForm.Controls.Add(tlpNameLabels, 0, 6);
            tlpForm.Controls.Add(tlpNameInputs, 0, 7);
            tlpForm.Controls.Add(lblPhone, 0, 8);
            tlpForm.Controls.Add(txtPhone, 0, 9);
            tlpForm.Controls.Add(tlpBirthLangLabels, 0, 10);
            tlpForm.Controls.Add(tlpBirthLangInputs, 0, 11);
            tlpForm.Controls.Add(lblSex, 0, 12);
            tlpForm.Controls.Add(flpSex, 0, 13);
            tlpForm.Controls.Add(pnlActions, 0, 14);
            tlpForm.Dock = DockStyle.Fill;
            tlpForm.Location = new Point(16, 12);
            tlpForm.Margin = new Padding(0);
            tlpForm.Name = "tlpForm";
            tlpForm.RowCount = 15;
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpForm.Size = new Size(434, 443);
            tlpForm.TabIndex = 0;
            // 
            // lblUsername
            // 
            lblUsername.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI Semibold", 8.5F);
            lblUsername.ForeColor = Color.FromArgb(71, 85, 105);
            lblUsername.Location = new Point(3, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(82, 20);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtUsername.Location = new Point(3, 23);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(428, 29);
            txtUsername.TabIndex = 0;
            // 
            // lblPassword
            // 
            lblPassword.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI Semibold", 8.5F);
            lblPassword.ForeColor = Color.FromArgb(71, 85, 105);
            lblPassword.Location = new Point(3, 54);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(77, 20);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.Location = new Point(3, 77);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(428, 29);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblEmail
            // 
            lblEmail.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI Semibold", 8.5F);
            lblEmail.ForeColor = Color.FromArgb(71, 85, 105);
            lblEmail.Location = new Point(3, 108);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(50, 20);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.Location = new Point(3, 131);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(428, 29);
            txtEmail.TabIndex = 2;
            // 
            // tlpNameLabels
            // 
            tlpNameLabels.ColumnCount = 2;
            tlpNameLabels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpNameLabels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpNameLabels.Controls.Add(lblFirstName, 0, 0);
            tlpNameLabels.Controls.Add(lblLastName, 1, 0);
            tlpNameLabels.Dock = DockStyle.Fill;
            tlpNameLabels.Location = new Point(0, 160);
            tlpNameLabels.Margin = new Padding(0);
            tlpNameLabels.Name = "tlpNameLabels";
            tlpNameLabels.RowCount = 1;
            tlpNameLabels.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpNameLabels.Size = new Size(434, 22);
            tlpNameLabels.TabIndex = 3;
            // 
            // lblFirstName
            // 
            lblFirstName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI Semibold", 8.5F);
            lblFirstName.ForeColor = Color.FromArgb(71, 85, 105);
            lblFirstName.Location = new Point(3, 2);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(87, 20);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First Name:";
            // 
            // lblLastName
            // 
            lblLastName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI Semibold", 8.5F);
            lblLastName.ForeColor = Color.FromArgb(71, 85, 105);
            lblLastName.Location = new Point(223, 2);
            lblLastName.Margin = new Padding(6, 0, 0, 0);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(84, 20);
            lblLastName.TabIndex = 1;
            lblLastName.Text = "Last Name:";
            // 
            // tlpNameInputs
            // 
            tlpNameInputs.ColumnCount = 2;
            tlpNameInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpNameInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpNameInputs.Controls.Add(txtFirstName, 0, 0);
            tlpNameInputs.Controls.Add(txtLastName, 1, 0);
            tlpNameInputs.Dock = DockStyle.Fill;
            tlpNameInputs.Location = new Point(0, 182);
            tlpNameInputs.Margin = new Padding(0);
            tlpNameInputs.Name = "tlpNameInputs";
            tlpNameInputs.RowCount = 1;
            tlpNameInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpNameInputs.Size = new Size(434, 32);
            tlpNameInputs.TabIndex = 4;
            // 
            // txtFirstName
            // 
            txtFirstName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtFirstName.Location = new Point(0, 1);
            txtFirstName.Margin = new Padding(0, 0, 6, 0);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(211, 29);
            txtFirstName.TabIndex = 3;
            // 
            // txtLastName
            // 
            txtLastName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtLastName.Location = new Point(223, 1);
            txtLastName.Margin = new Padding(6, 0, 0, 0);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(211, 29);
            txtLastName.TabIndex = 4;
            // 
            // lblPhone
            // 
            lblPhone.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI Semibold", 8.5F);
            lblPhone.ForeColor = Color.FromArgb(71, 85, 105);
            lblPhone.Location = new Point(3, 216);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(57, 20);
            lblPhone.TabIndex = 5;
            lblPhone.Text = "Phone:";
            // 
            // txtPhone
            // 
            txtPhone.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPhone.Location = new Point(3, 239);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(428, 29);
            txtPhone.TabIndex = 5;
            // 
            // tlpBirthLangLabels
            // 
            tlpBirthLangLabels.ColumnCount = 2;
            tlpBirthLangLabels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpBirthLangLabels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpBirthLangLabels.Controls.Add(lblBirthday, 0, 0);
            tlpBirthLangLabels.Controls.Add(lblLanguage, 1, 0);
            tlpBirthLangLabels.Dock = DockStyle.Fill;
            tlpBirthLangLabels.Location = new Point(0, 268);
            tlpBirthLangLabels.Margin = new Padding(0);
            tlpBirthLangLabels.Name = "tlpBirthLangLabels";
            tlpBirthLangLabels.RowCount = 1;
            tlpBirthLangLabels.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBirthLangLabels.Size = new Size(434, 22);
            tlpBirthLangLabels.TabIndex = 6;
            // 
            // lblBirthday
            // 
            lblBirthday.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblBirthday.AutoSize = true;
            lblBirthday.Font = new Font("Segoe UI Semibold", 8.5F);
            lblBirthday.ForeColor = Color.FromArgb(71, 85, 105);
            lblBirthday.Location = new Point(3, 2);
            lblBirthday.Name = "lblBirthday";
            lblBirthday.Size = new Size(71, 20);
            lblBirthday.TabIndex = 0;
            lblBirthday.Text = "Birthday:";
            // 
            // lblLanguage
            // 
            lblLanguage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblLanguage.AutoSize = true;
            lblLanguage.Font = new Font("Segoe UI Semibold", 8.5F);
            lblLanguage.ForeColor = Color.FromArgb(71, 85, 105);
            lblLanguage.Location = new Point(266, 2);
            lblLanguage.Margin = new Padding(6, 0, 0, 0);
            lblLanguage.Name = "lblLanguage";
            lblLanguage.Size = new Size(80, 20);
            lblLanguage.TabIndex = 1;
            lblLanguage.Text = "Language:";
            // 
            // tlpBirthLangInputs
            // 
            tlpBirthLangInputs.ColumnCount = 2;
            tlpBirthLangInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpBirthLangInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpBirthLangInputs.Controls.Add(dtpBirthday, 0, 0);
            tlpBirthLangInputs.Controls.Add(cboLanguage, 1, 0);
            tlpBirthLangInputs.Dock = DockStyle.Fill;
            tlpBirthLangInputs.Location = new Point(0, 290);
            tlpBirthLangInputs.Margin = new Padding(0);
            tlpBirthLangInputs.Name = "tlpBirthLangInputs";
            tlpBirthLangInputs.RowCount = 1;
            tlpBirthLangInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBirthLangInputs.Size = new Size(434, 32);
            tlpBirthLangInputs.TabIndex = 7;
            // 
            // dtpBirthday
            // 
            dtpBirthday.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpBirthday.Format = DateTimePickerFormat.Short;
            dtpBirthday.Location = new Point(0, 1);
            dtpBirthday.Margin = new Padding(0, 0, 6, 0);
            dtpBirthday.Name = "dtpBirthday";
            dtpBirthday.Size = new Size(254, 29);
            dtpBirthday.TabIndex = 6;
            // 
            // cboLanguage
            // 
            cboLanguage.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLanguage.FormattingEnabled = true;
            cboLanguage.Items.AddRange(new object[] { "vi", "en" });
            cboLanguage.Location = new Point(266, 2);
            cboLanguage.Margin = new Padding(6, 0, 0, 0);
            cboLanguage.Name = "cboLanguage";
            cboLanguage.Size = new Size(168, 29);
            cboLanguage.TabIndex = 7;
            // 
            // lblSex
            // 
            lblSex.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSex.AutoSize = true;
            lblSex.Font = new Font("Segoe UI Semibold", 8.5F);
            lblSex.ForeColor = Color.FromArgb(71, 85, 105);
            lblSex.Location = new Point(3, 324);
            lblSex.Name = "lblSex";
            lblSex.Size = new Size(37, 20);
            lblSex.TabIndex = 8;
            lblSex.Text = "Sex:";
            // 
            // flpSex
            // 
            flpSex.Controls.Add(rbMale);
            flpSex.Controls.Add(rbFemale);
            flpSex.Dock = DockStyle.Fill;
            flpSex.Location = new Point(0, 346);
            flpSex.Margin = new Padding(0, 2, 0, 0);
            flpSex.Name = "flpSex";
            flpSex.Size = new Size(434, 32);
            flpSex.TabIndex = 9;
            // 
            // rbMale
            // 
            rbMale.AutoSize = true;
            rbMale.Checked = true;
            rbMale.Location = new Point(0, 3);
            rbMale.Margin = new Padding(0, 3, 24, 0);
            rbMale.Name = "rbMale";
            rbMale.Size = new Size(65, 25);
            rbMale.TabIndex = 8;
            rbMale.TabStop = true;
            rbMale.Text = "Male";
            rbMale.UseVisualStyleBackColor = true;
            // 
            // rbFemale
            // 
            rbFemale.AutoSize = true;
            rbFemale.Location = new Point(89, 3);
            rbFemale.Margin = new Padding(0, 3, 0, 0);
            rbFemale.Name = "rbFemale";
            rbFemale.Size = new Size(81, 25);
            rbFemale.TabIndex = 9;
            rbFemale.Text = "Female";
            rbFemale.UseVisualStyleBackColor = true;
            // 
            // pnlActions
            // 
            pnlActions.Controls.Add(tlpActions);
            pnlActions.Dock = DockStyle.Fill;
            pnlActions.Location = new Point(0, 390);
            pnlActions.Margin = new Padding(0, 12, 0, 0);
            pnlActions.Name = "pnlActions";
            pnlActions.Size = new Size(434, 53);
            pnlActions.TabIndex = 10;
            // 
            // tlpActions
            // 
            tlpActions.ColumnCount = 2;
            tlpActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpActions.Controls.Add(btnClear, 0, 0);
            tlpActions.Controls.Add(btnSubmit, 1, 0);
            tlpActions.Dock = DockStyle.Bottom;
            tlpActions.Location = new Point(0, 15);
            tlpActions.Name = "tlpActions";
            tlpActions.RowCount = 1;
            tlpActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpActions.Size = new Size(434, 38);
            tlpActions.TabIndex = 0;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(248, 250, 252);
            btnClear.Cursor = Cursors.Hand;
            btnClear.Dock = DockStyle.Fill;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(51, 65, 85);
            btnClear.Location = new Point(0, 0);
            btnClear.Margin = new Padding(0, 0, 6, 0);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(167, 38);
            btnClear.TabIndex = 10;
            btnClear.Text = "Xóa trắng";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.FromArgb(5, 150, 105);
            btnSubmit.Cursor = Cursors.Hand;
            btnSubmit.Dock = DockStyle.Fill;
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.FlatAppearance.MouseDownBackColor = Color.FromArgb(6, 95, 70);
            btnSubmit.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 120, 87);
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Location = new Point(179, 0);
            btnSubmit.Margin = new Padding(6, 0, 0, 0);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(255, 38);
            btnSubmit.TabIndex = 11;
            btnSubmit.Text = "Đăng ký";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // SignUpForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(500, 570);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SignUpForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đăng ký tài khoản — Hôm Nay Ăn Gì?";
            tlpRoot.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlCardBorder.ResumeLayout(false);
            pnlCard.ResumeLayout(false);
            tlpForm.ResumeLayout(false);
            tlpForm.PerformLayout();
            tlpNameLabels.ResumeLayout(false);
            tlpNameLabels.PerformLayout();
            tlpNameInputs.ResumeLayout(false);
            tlpNameInputs.PerformLayout();
            tlpBirthLangLabels.ResumeLayout(false);
            tlpBirthLangLabels.PerformLayout();
            tlpBirthLangInputs.ResumeLayout(false);
            flpSex.ResumeLayout(false);
            flpSex.PerformLayout();
            pnlActions.ResumeLayout(false);
            tlpActions.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
