using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NetLabUI.Lab4.Bai7
{
    partial class LoginForm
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
        private Label lblApiUrl = null!;
        private TextBox txtApiUrl = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private Button btnLogin = null!;
        private LinkLabel lnkSignUp = null!;
        private Label lblResultTag = null!;
        private Panel pnlResultWrap = null!;
        private RichTextBox rtbTokenResult = null!;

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
            lblApiUrl = new Label();
            txtApiUrl = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            lnkSignUp = new LinkLabel();
            lblResultTag = new Label();
            pnlResultWrap = new Panel();
            rtbTokenResult = new RichTextBox();
            tlpRoot.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlCardBorder.SuspendLayout();
            pnlCard.SuspendLayout();
            tlpForm.SuspendLayout();
            pnlResultWrap.SuspendLayout();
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
            tlpRoot.Size = new Size(460, 450);
            tlpRoot.TabIndex = 0;
            // 
            // pnlAccent
            // 
            pnlAccent.BackColor = Color.FromArgb(79, 70, 229);
            pnlAccent.Dock = DockStyle.Fill;
            pnlAccent.Location = new Point(0, 0);
            pnlAccent.Margin = new Padding(0);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(460, 4);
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
            pnlHeader.Size = new Size(460, 62);
            pnlHeader.TabIndex = 1;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 8.75F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(19, 35);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(214, 20);
            lblSubtitle.TabIndex = 0;
            lblSubtitle.Text = "POST /auth/token (Bài 5 & Bài 7)";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(18, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(146, 30);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "ĐĂNG NHẬP";
            // 
            // pnlHeaderSep
            // 
            pnlHeaderSep.BackColor = Color.FromArgb(226, 232, 240);
            pnlHeaderSep.Dock = DockStyle.Fill;
            pnlHeaderSep.Location = new Point(0, 66);
            pnlHeaderSep.Margin = new Padding(0);
            pnlHeaderSep.Name = "pnlHeaderSep";
            pnlHeaderSep.Size = new Size(460, 1);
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
            pnlBody.Size = new Size(460, 383);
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
            pnlCardBorder.Size = new Size(428, 351);
            pnlCardBorder.TabIndex = 0;
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(tlpForm);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(1, 1);
            pnlCard.Name = "pnlCard";
            pnlCard.Padding = new Padding(16, 14, 16, 14);
            pnlCard.Size = new Size(426, 349);
            pnlCard.TabIndex = 0;
            // 
            // tlpForm
            // 
            tlpForm.ColumnCount = 1;
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpForm.Controls.Add(lblApiUrl, 0, 0);
            tlpForm.Controls.Add(txtApiUrl, 0, 1);
            tlpForm.Controls.Add(lblUsername, 0, 2);
            tlpForm.Controls.Add(txtUsername, 0, 3);
            tlpForm.Controls.Add(lblPassword, 0, 4);
            tlpForm.Controls.Add(txtPassword, 0, 5);
            tlpForm.Controls.Add(btnLogin, 0, 6);
            tlpForm.Controls.Add(lnkSignUp, 0, 7);
            tlpForm.Controls.Add(lblResultTag, 0, 8);
            tlpForm.Controls.Add(pnlResultWrap, 0, 9);
            tlpForm.Dock = DockStyle.Fill;
            tlpForm.Location = new Point(16, 14);
            tlpForm.Margin = new Padding(0);
            tlpForm.Name = "tlpForm";
            tlpForm.RowCount = 10;
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpForm.Size = new Size(394, 321);
            tlpForm.TabIndex = 0;
            // 
            // lblApiUrl
            // 
            lblApiUrl.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblApiUrl.AutoSize = true;
            lblApiUrl.Font = new Font("Segoe UI Semibold", 8.5F);
            lblApiUrl.ForeColor = Color.FromArgb(71, 85, 105);
            lblApiUrl.Location = new Point(3, 0);
            lblApiUrl.Name = "lblApiUrl";
            lblApiUrl.Size = new Size(102, 20);
            lblApiUrl.TabIndex = 0;
            lblApiUrl.Text = "API Endpoint:";
            // 
            // txtApiUrl
            // 
            txtApiUrl.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtApiUrl.Font = new Font("Consolas", 9F);
            txtApiUrl.Location = new Point(3, 23);
            txtApiUrl.Name = "txtApiUrl";
            txtApiUrl.Size = new Size(388, 25);
            txtApiUrl.TabIndex = 0;
            txtApiUrl.Text = "http://localhost:5194/auth/token";
            // 
            // lblUsername
            // 
            lblUsername.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI Semibold", 8.5F);
            lblUsername.ForeColor = Color.FromArgb(71, 85, 105);
            lblUsername.Location = new Point(3, 54);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(82, 20);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtUsername.Font = new Font("Segoe UI", 9.5F);
            txtUsername.Location = new Point(3, 77);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(388, 29);
            txtUsername.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI Semibold", 8.5F);
            lblPassword.ForeColor = Color.FromArgb(71, 85, 105);
            lblPassword.Location = new Point(3, 108);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(77, 20);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.Font = new Font("Segoe UI", 9.5F);
            txtPassword.Location = new Point(3, 131);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(388, 29);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(234, 88, 12);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Dock = DockStyle.Fill;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(154, 52, 18);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(194, 65, 12);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(0, 166);
            btnLogin.Margin = new Padding(0, 6, 0, 2);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(394, 36);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lnkSignUp
            // 
            lnkSignUp.Anchor = AnchorStyles.Top;
            lnkSignUp.AutoSize = true;
            lnkSignUp.Font = new Font("Segoe UI", 8.75F);
            lnkSignUp.LinkColor = Color.FromArgb(79, 70, 229);
            lnkSignUp.Location = new Point(82, 207);
            lnkSignUp.Margin = new Padding(0, 3, 0, 0);
            lnkSignUp.Name = "lnkSignUp";
            lnkSignUp.Size = new Size(229, 20);
            lnkSignUp.TabIndex = 4;
            lnkSignUp.TabStop = true;
            lnkSignUp.Text = "Chưa có tài khoản? Đăng ký ngay";
            lnkSignUp.LinkClicked += lnkSignUp_LinkClicked;
            // 
            // lblResultTag
            // 
            lblResultTag.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblResultTag.AutoSize = true;
            lblResultTag.Font = new Font("Microsoft Sans Serif", 7.75F, FontStyle.Bold);
            lblResultTag.ForeColor = Color.FromArgb(100, 116, 139);
            lblResultTag.Location = new Point(3, 234);
            lblResultTag.Name = "lblResultTag";
            lblResultTag.Size = new Size(172, 16);
            lblResultTag.TabIndex = 5;
            lblResultTag.Text = "KẾT QUẢ / JWT TOKEN";
            // 
            // pnlResultWrap
            // 
            pnlResultWrap.BackColor = Color.FromArgb(15, 23, 42);
            pnlResultWrap.Controls.Add(rtbTokenResult);
            pnlResultWrap.Dock = DockStyle.Fill;
            pnlResultWrap.Location = new Point(0, 252);
            pnlResultWrap.Margin = new Padding(0, 2, 0, 0);
            pnlResultWrap.Name = "pnlResultWrap";
            pnlResultWrap.Padding = new Padding(8);
            pnlResultWrap.Size = new Size(394, 69);
            pnlResultWrap.TabIndex = 6;
            // 
            // rtbTokenResult
            // 
            rtbTokenResult.BackColor = Color.FromArgb(15, 23, 42);
            rtbTokenResult.BorderStyle = BorderStyle.None;
            rtbTokenResult.Dock = DockStyle.Fill;
            rtbTokenResult.Font = new Font("Consolas", 8.75F);
            rtbTokenResult.ForeColor = Color.FromArgb(226, 232, 240);
            rtbTokenResult.Location = new Point(8, 8);
            rtbTokenResult.Name = "rtbTokenResult";
            rtbTokenResult.ReadOnly = true;
            rtbTokenResult.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbTokenResult.Size = new Size(378, 53);
            rtbTokenResult.TabIndex = 5;
            rtbTokenResult.Text = "";
            // 
            // LoginForm
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(460, 450);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đăng nhập — Hôm Nay Ăn Gì?";
            tlpRoot.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlCardBorder.ResumeLayout(false);
            pnlCard.ResumeLayout(false);
            tlpForm.ResumeLayout(false);
            tlpForm.PerformLayout();
            pnlResultWrap.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
