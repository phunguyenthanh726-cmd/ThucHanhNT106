using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NetLabUI.Lab4.Bai7
{
    partial class UserProfileForm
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
        private TableLayoutPanel tlpCard = null!;
        private TableLayoutPanel tlpFields = null!;
        private Label lblUsernameCap = null!;
        public Label lblUsernameValue = null!;
        private Label lblFullNameCap = null!;
        public Label lblFullNameValue = null!;
        private Label lblEmailCap = null!;
        public Label lblEmailValue = null!;
        private Label lblPhoneCap = null!;
        public Label lblPhoneValue = null!;
        private Label lblBirthdayCap = null!;
        public Label lblBirthdayValue = null!;
        private Label lblSexCap = null!;
        public Label lblSexValue = null!;
        private Label lblLanguageCap = null!;
        public Label lblLanguageValue = null!;
        private Label lblJsonTag = null!;
        private Panel pnlJsonWrap = null!;
        public RichTextBox rtbRawJson = null!;
        private TableLayoutPanel tlpActions = null!;
        private Button btnClose = null!;
        private Button btnLoadProfile = null!;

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
            tlpCard = new TableLayoutPanel();
            tlpFields = new TableLayoutPanel();
            lblUsernameCap = new Label();
            lblUsernameValue = new Label();
            lblFullNameCap = new Label();
            lblFullNameValue = new Label();
            lblEmailCap = new Label();
            lblEmailValue = new Label();
            lblPhoneCap = new Label();
            lblPhoneValue = new Label();
            lblBirthdayCap = new Label();
            lblBirthdayValue = new Label();
            lblSexCap = new Label();
            lblSexValue = new Label();
            lblLanguageCap = new Label();
            lblLanguageValue = new Label();
            lblJsonTag = new Label();
            pnlJsonWrap = new Panel();
            rtbRawJson = new RichTextBox();
            tlpActions = new TableLayoutPanel();
            btnClose = new Button();
            btnLoadProfile = new Button();
            tlpRoot.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlCardBorder.SuspendLayout();
            pnlCard.SuspendLayout();
            tlpCard.SuspendLayout();
            tlpFields.SuspendLayout();
            pnlJsonWrap.SuspendLayout();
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
            tlpRoot.Size = new Size(480, 480);
            tlpRoot.TabIndex = 0;
            // 
            // pnlAccent
            // 
            pnlAccent.BackColor = Color.FromArgb(79, 70, 229);
            pnlAccent.Dock = DockStyle.Fill;
            pnlAccent.Location = new Point(0, 0);
            pnlAccent.Margin = new Padding(0);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(480, 4);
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
            pnlHeader.Size = new Size(480, 62);
            pnlHeader.TabIndex = 1;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 8.75F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(19, 35);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(333, 20);
            lblSubtitle.TabIndex = 0;
            lblSubtitle.Text = "GET /api/v1/user/me · JWT Bearer Authentication";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(18, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(287, 30);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "THÔNG TIN NGƯỜI DÙNG";
            // 
            // pnlHeaderSep
            // 
            pnlHeaderSep.BackColor = Color.FromArgb(226, 232, 240);
            pnlHeaderSep.Dock = DockStyle.Fill;
            pnlHeaderSep.Location = new Point(0, 66);
            pnlHeaderSep.Margin = new Padding(0);
            pnlHeaderSep.Name = "pnlHeaderSep";
            pnlHeaderSep.Size = new Size(480, 1);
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
            pnlBody.Size = new Size(480, 413);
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
            pnlCardBorder.Size = new Size(448, 381);
            pnlCardBorder.TabIndex = 0;
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(tlpCard);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(1, 1);
            pnlCard.Name = "pnlCard";
            pnlCard.Padding = new Padding(16, 12, 16, 14);
            pnlCard.Size = new Size(446, 379);
            pnlCard.TabIndex = 0;
            // 
            // tlpCard
            // 
            tlpCard.ColumnCount = 1;
            tlpCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCard.Controls.Add(tlpFields, 0, 0);
            tlpCard.Controls.Add(lblJsonTag, 0, 1);
            tlpCard.Controls.Add(pnlJsonWrap, 0, 2);
            tlpCard.Controls.Add(tlpActions, 0, 3);
            tlpCard.Dock = DockStyle.Fill;
            tlpCard.Location = new Point(16, 12);
            tlpCard.Margin = new Padding(0);
            tlpCard.Name = "tlpCard";
            tlpCard.RowCount = 4;
            tlpCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 186F));
            tlpCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpCard.Size = new Size(414, 353);
            tlpCard.TabIndex = 0;
            // 
            // tlpFields
            // 
            tlpFields.ColumnCount = 2;
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFields.Controls.Add(lblUsernameCap, 0, 0);
            tlpFields.Controls.Add(lblUsernameValue, 1, 0);
            tlpFields.Controls.Add(lblFullNameCap, 0, 1);
            tlpFields.Controls.Add(lblFullNameValue, 1, 1);
            tlpFields.Controls.Add(lblEmailCap, 0, 2);
            tlpFields.Controls.Add(lblEmailValue, 1, 2);
            tlpFields.Controls.Add(lblPhoneCap, 0, 3);
            tlpFields.Controls.Add(lblPhoneValue, 1, 3);
            tlpFields.Controls.Add(lblBirthdayCap, 0, 4);
            tlpFields.Controls.Add(lblBirthdayValue, 1, 4);
            tlpFields.Controls.Add(lblSexCap, 0, 5);
            tlpFields.Controls.Add(lblSexValue, 1, 5);
            tlpFields.Controls.Add(lblLanguageCap, 0, 6);
            tlpFields.Controls.Add(lblLanguageValue, 1, 6);
            tlpFields.Dock = DockStyle.Fill;
            tlpFields.Location = new Point(0, 0);
            tlpFields.Margin = new Padding(0, 0, 0, 6);
            tlpFields.Name = "tlpFields";
            tlpFields.RowCount = 7;
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Percent, 14.32F));
            tlpFields.Size = new Size(414, 180);
            tlpFields.TabIndex = 0;
            // 
            // lblUsernameCap
            // 
            lblUsernameCap.Anchor = AnchorStyles.Left;
            lblUsernameCap.AutoSize = true;
            lblUsernameCap.Font = new Font("Segoe UI Semibold", 8.75F);
            lblUsernameCap.ForeColor = Color.FromArgb(100, 116, 139);
            lblUsernameCap.Location = new Point(3, 2);
            lblUsernameCap.Name = "lblUsernameCap";
            lblUsernameCap.Size = new Size(82, 20);
            lblUsernameCap.TabIndex = 0;
            lblUsernameCap.Text = "Username:";
            // 
            // lblUsernameValue
            // 
            lblUsernameValue.Anchor = AnchorStyles.Left;
            lblUsernameValue.AutoSize = true;
            lblUsernameValue.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblUsernameValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblUsernameValue.Location = new Point(121, 2);
            lblUsernameValue.Name = "lblUsernameValue";
            lblUsernameValue.Size = new Size(26, 21);
            lblUsernameValue.TabIndex = 1;
            lblUsernameValue.Text = "—";
            // 
            // lblFullNameCap
            // 
            lblFullNameCap.Anchor = AnchorStyles.Left;
            lblFullNameCap.AutoSize = true;
            lblFullNameCap.Font = new Font("Segoe UI Semibold", 8.75F);
            lblFullNameCap.ForeColor = Color.FromArgb(100, 116, 139);
            lblFullNameCap.Location = new Point(3, 27);
            lblFullNameCap.Name = "lblFullNameCap";
            lblFullNameCap.Size = new Size(79, 20);
            lblFullNameCap.TabIndex = 2;
            lblFullNameCap.Text = "Họ và tên:";
            // 
            // lblFullNameValue
            // 
            lblFullNameValue.Anchor = AnchorStyles.Left;
            lblFullNameValue.AutoSize = true;
            lblFullNameValue.Font = new Font("Segoe UI", 9.5F);
            lblFullNameValue.ForeColor = Color.FromArgb(30, 41, 59);
            lblFullNameValue.Location = new Point(121, 27);
            lblFullNameValue.Name = "lblFullNameValue";
            lblFullNameValue.Size = new Size(26, 21);
            lblFullNameValue.TabIndex = 3;
            lblFullNameValue.Text = "—";
            // 
            // lblEmailCap
            // 
            lblEmailCap.Anchor = AnchorStyles.Left;
            lblEmailCap.AutoSize = true;
            lblEmailCap.Font = new Font("Segoe UI Semibold", 8.75F);
            lblEmailCap.ForeColor = Color.FromArgb(100, 116, 139);
            lblEmailCap.Location = new Point(3, 52);
            lblEmailCap.Name = "lblEmailCap";
            lblEmailCap.Size = new Size(50, 20);
            lblEmailCap.TabIndex = 4;
            lblEmailCap.Text = "Email:";
            // 
            // lblEmailValue
            // 
            lblEmailValue.Anchor = AnchorStyles.Left;
            lblEmailValue.AutoSize = true;
            lblEmailValue.Font = new Font("Segoe UI", 9.5F);
            lblEmailValue.ForeColor = Color.FromArgb(30, 41, 59);
            lblEmailValue.Location = new Point(121, 52);
            lblEmailValue.Name = "lblEmailValue";
            lblEmailValue.Size = new Size(26, 21);
            lblEmailValue.TabIndex = 5;
            lblEmailValue.Text = "—";
            // 
            // lblPhoneCap
            // 
            lblPhoneCap.Anchor = AnchorStyles.Left;
            lblPhoneCap.AutoSize = true;
            lblPhoneCap.Font = new Font("Segoe UI Semibold", 8.75F);
            lblPhoneCap.ForeColor = Color.FromArgb(100, 116, 139);
            lblPhoneCap.Location = new Point(3, 77);
            lblPhoneCap.Name = "lblPhoneCap";
            lblPhoneCap.Size = new Size(84, 20);
            lblPhoneCap.TabIndex = 6;
            lblPhoneCap.Text = "Điện thoại:";
            // 
            // lblPhoneValue
            // 
            lblPhoneValue.Anchor = AnchorStyles.Left;
            lblPhoneValue.AutoSize = true;
            lblPhoneValue.Font = new Font("Segoe UI", 9.5F);
            lblPhoneValue.ForeColor = Color.FromArgb(30, 41, 59);
            lblPhoneValue.Location = new Point(121, 77);
            lblPhoneValue.Name = "lblPhoneValue";
            lblPhoneValue.Size = new Size(26, 21);
            lblPhoneValue.TabIndex = 7;
            lblPhoneValue.Text = "—";
            // 
            // lblBirthdayCap
            // 
            lblBirthdayCap.Anchor = AnchorStyles.Left;
            lblBirthdayCap.AutoSize = true;
            lblBirthdayCap.Font = new Font("Segoe UI Semibold", 8.75F);
            lblBirthdayCap.ForeColor = Color.FromArgb(100, 116, 139);
            lblBirthdayCap.Location = new Point(3, 102);
            lblBirthdayCap.Name = "lblBirthdayCap";
            lblBirthdayCap.Size = new Size(82, 20);
            lblBirthdayCap.TabIndex = 8;
            lblBirthdayCap.Text = "Ngày sinh:";
            // 
            // lblBirthdayValue
            // 
            lblBirthdayValue.Anchor = AnchorStyles.Left;
            lblBirthdayValue.AutoSize = true;
            lblBirthdayValue.Font = new Font("Segoe UI", 9.5F);
            lblBirthdayValue.ForeColor = Color.FromArgb(30, 41, 59);
            lblBirthdayValue.Location = new Point(121, 102);
            lblBirthdayValue.Name = "lblBirthdayValue";
            lblBirthdayValue.Size = new Size(26, 21);
            lblBirthdayValue.TabIndex = 9;
            lblBirthdayValue.Text = "—";
            // 
            // lblSexCap
            // 
            lblSexCap.Anchor = AnchorStyles.Left;
            lblSexCap.AutoSize = true;
            lblSexCap.Font = new Font("Segoe UI Semibold", 8.75F);
            lblSexCap.ForeColor = Color.FromArgb(100, 116, 139);
            lblSexCap.Location = new Point(3, 127);
            lblSexCap.Name = "lblSexCap";
            lblSexCap.Size = new Size(71, 20);
            lblSexCap.TabIndex = 10;
            lblSexCap.Text = "Giới tính:";
            // 
            // lblSexValue
            // 
            lblSexValue.Anchor = AnchorStyles.Left;
            lblSexValue.AutoSize = true;
            lblSexValue.Font = new Font("Segoe UI", 9.5F);
            lblSexValue.ForeColor = Color.FromArgb(30, 41, 59);
            lblSexValue.Location = new Point(121, 127);
            lblSexValue.Name = "lblSexValue";
            lblSexValue.Size = new Size(26, 21);
            lblSexValue.TabIndex = 11;
            lblSexValue.Text = "—";
            // 
            // lblLanguageCap
            // 
            lblLanguageCap.Anchor = AnchorStyles.Left;
            lblLanguageCap.AutoSize = true;
            lblLanguageCap.Font = new Font("Segoe UI Semibold", 8.75F);
            lblLanguageCap.ForeColor = Color.FromArgb(100, 116, 139);
            lblLanguageCap.Location = new Point(3, 155);
            lblLanguageCap.Name = "lblLanguageCap";
            lblLanguageCap.Size = new Size(83, 20);
            lblLanguageCap.TabIndex = 12;
            lblLanguageCap.Text = "Ngôn ngữ:";
            // 
            // lblLanguageValue
            // 
            lblLanguageValue.Anchor = AnchorStyles.Left;
            lblLanguageValue.AutoSize = true;
            lblLanguageValue.Font = new Font("Segoe UI", 9.5F);
            lblLanguageValue.ForeColor = Color.FromArgb(30, 41, 59);
            lblLanguageValue.Location = new Point(121, 154);
            lblLanguageValue.Name = "lblLanguageValue";
            lblLanguageValue.Size = new Size(26, 21);
            lblLanguageValue.TabIndex = 13;
            lblLanguageValue.Text = "—";
            // 
            // lblJsonTag
            // 
            lblJsonTag.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblJsonTag.AutoSize = true;
            lblJsonTag.Font = new Font("Microsoft Sans Serif", 7.75F, FontStyle.Bold);
            lblJsonTag.ForeColor = Color.FromArgb(100, 116, 139);
            lblJsonTag.Location = new Point(3, 192);
            lblJsonTag.Name = "lblJsonTag";
            lblJsonTag.Size = new Size(173, 16);
            lblJsonTag.TabIndex = 1;
            lblJsonTag.Text = "RAW JSON RESPONSE";
            // 
            // pnlJsonWrap
            // 
            pnlJsonWrap.BackColor = Color.FromArgb(15, 23, 42);
            pnlJsonWrap.Controls.Add(rtbRawJson);
            pnlJsonWrap.Dock = DockStyle.Fill;
            pnlJsonWrap.Location = new Point(0, 210);
            pnlJsonWrap.Margin = new Padding(0, 2, 0, 0);
            pnlJsonWrap.Name = "pnlJsonWrap";
            pnlJsonWrap.Padding = new Padding(8);
            pnlJsonWrap.Size = new Size(414, 95);
            pnlJsonWrap.TabIndex = 2;
            // 
            // rtbRawJson
            // 
            rtbRawJson.BackColor = Color.FromArgb(15, 23, 42);
            rtbRawJson.BorderStyle = BorderStyle.None;
            rtbRawJson.Dock = DockStyle.Fill;
            rtbRawJson.Font = new Font("Consolas", 8.75F);
            rtbRawJson.ForeColor = Color.FromArgb(226, 232, 240);
            rtbRawJson.Location = new Point(8, 8);
            rtbRawJson.Name = "rtbRawJson";
            rtbRawJson.ReadOnly = true;
            rtbRawJson.Size = new Size(398, 79);
            rtbRawJson.TabIndex = 0;
            rtbRawJson.Text = "";
            rtbRawJson.WordWrap = false;
            // 
            // tlpActions
            // 
            tlpActions.ColumnCount = 2;
            tlpActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpActions.Controls.Add(btnClose, 0, 0);
            tlpActions.Controls.Add(btnLoadProfile, 1, 0);
            tlpActions.Dock = DockStyle.Fill;
            tlpActions.Location = new Point(0, 315);
            tlpActions.Margin = new Padding(0, 10, 0, 0);
            tlpActions.Name = "tlpActions";
            tlpActions.RowCount = 1;
            tlpActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpActions.Size = new Size(414, 38);
            tlpActions.TabIndex = 3;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(248, 250, 252);
            btnClose.Cursor = Cursors.Hand;
            btnClose.Dock = DockStyle.Fill;
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(51, 65, 85);
            btnClose.Location = new Point(0, 0);
            btnClose.Margin = new Padding(0, 0, 6, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(159, 38);
            btnClose.TabIndex = 1;
            btnClose.Text = "Đóng";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnLoadProfile
            // 
            btnLoadProfile.BackColor = Color.FromArgb(79, 70, 229);
            btnLoadProfile.Cursor = Cursors.Hand;
            btnLoadProfile.Dock = DockStyle.Fill;
            btnLoadProfile.FlatAppearance.BorderSize = 0;
            btnLoadProfile.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 48, 163);
            btnLoadProfile.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 56, 202);
            btnLoadProfile.FlatStyle = FlatStyle.Flat;
            btnLoadProfile.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnLoadProfile.ForeColor = Color.White;
            btnLoadProfile.Location = new Point(171, 0);
            btnLoadProfile.Margin = new Padding(6, 0, 0, 0);
            btnLoadProfile.Name = "btnLoadProfile";
            btnLoadProfile.Size = new Size(243, 38);
            btnLoadProfile.TabIndex = 2;
            btnLoadProfile.Text = "Tải từ API";
            btnLoadProfile.UseVisualStyleBackColor = false;
            btnLoadProfile.Click += btnLoadProfile_Click;
            // 
            // UserProfileForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(480, 480);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "UserProfileForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thông tin tài khoản ";
            tlpRoot.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlCardBorder.ResumeLayout(false);
            pnlCard.ResumeLayout(false);
            tlpCard.ResumeLayout(false);
            tlpCard.PerformLayout();
            tlpFields.ResumeLayout(false);
            tlpFields.PerformLayout();
            pnlJsonWrap.ResumeLayout(false);
            tlpActions.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
