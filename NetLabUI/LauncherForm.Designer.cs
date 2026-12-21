using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NetLabUI
{
    partial class LauncherForm
    {
        private IContainer components = null;

        private TableLayoutPanel tlpRoot = null!;
        private Panel pnlHeader = null!;
        private Label lblAppTitle = null!;
        private Label lblAppSubtitle = null!;
        private TableLayoutPanel tlpBody = null!;

        // Section 1: Chapter 3 TCP/UDP
        private Panel pnlCh3Border = null!;
        private TableLayoutPanel tlpCh3Card = null!;
        private Label lblCh3Title = null!;
        private TableLayoutPanel tlpMenu = null!;
        private Button btnTcpServer = null!;
        private Button btnTcpClient = null!;
        private Button btnUdpServer = null!;
        private Button btnUdpClient = null!;

        // Section 2: Chapter 4 HTTP Basic
        private Panel pnlCh4Border = null!;
        private TableLayoutPanel tlpCh4Card = null!;
        private Label lblCh4Title = null!;
        private TableLayoutPanel tlpHttpMenu = null!;
        private Button btnHttpClient = null!;
        private Button btnHttpServer = null!;

        // Section 3: Lab 4 (UIT) Selected 2 Exercises
        private Panel pnlLab4Border = null!;
        private TableLayoutPanel tlpLab4Card = null!;
        private Label lblLab4Title = null!;
        private TableLayoutPanel tlpLab4Menu = null!;
        private Button btnLab4Bai3 = null!;
        private Button btnLab4Bai7 = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tlpRoot = new TableLayoutPanel();
            this.pnlHeader = new Panel();
            this.lblAppTitle = new Label();
            this.lblAppSubtitle = new Label();
            this.tlpBody = new TableLayoutPanel();

            this.pnlCh3Border = new Panel();
            this.tlpCh3Card = new TableLayoutPanel();
            this.lblCh3Title = new Label();
            this.tlpMenu = new TableLayoutPanel();
            this.btnTcpServer = new Button();
            this.btnTcpClient = new Button();
            this.btnUdpServer = new Button();
            this.btnUdpClient = new Button();

            this.pnlCh4Border = new Panel();
            this.tlpCh4Card = new TableLayoutPanel();
            this.lblCh4Title = new Label();
            this.tlpHttpMenu = new TableLayoutPanel();
            this.btnHttpClient = new Button();
            this.btnHttpServer = new Button();

            this.pnlLab4Border = new Panel();
            this.tlpLab4Card = new TableLayoutPanel();
            this.lblLab4Title = new Label();
            this.tlpLab4Menu = new TableLayoutPanel();
            this.btnLab4Bai3 = new Button();
            this.btnLab4Bai7 = new Button();

            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.tlpBody.SuspendLayout();
            this.pnlCh3Border.SuspendLayout();
            this.tlpCh3Card.SuspendLayout();
            this.tlpMenu.SuspendLayout();
            this.pnlCh4Border.SuspendLayout();
            this.tlpCh4Card.SuspendLayout();
            this.tlpHttpMenu.SuspendLayout();
            this.pnlLab4Border.SuspendLayout();
            this.tlpLab4Card.SuspendLayout();
            this.tlpLab4Menu.SuspendLayout();
            this.SuspendLayout();

            // tlpRoot
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpRoot.RowCount = 2;
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 74F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpRoot.Controls.Add(this.tlpBody, 0, 1);
            this.tlpRoot.Dock = DockStyle.Fill;
            this.tlpRoot.Margin = new Padding(0);
            this.tlpRoot.Name = "tlpRoot";

            // pnlHeader
            this.pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
            this.pnlHeader.Controls.Add(this.lblAppSubtitle);
            this.pnlHeader.Controls.Add(this.lblAppTitle);
            this.pnlHeader.Dock = DockStyle.Fill;
            this.pnlHeader.Margin = new Padding(0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new Padding(18, 12, 18, 12);

            // lblAppTitle
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            this.lblAppTitle.ForeColor = Color.White;
            this.lblAppTitle.Location = new Point(18, 12);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Text = "NetLab UI Studio";

            // lblAppSubtitle
            this.lblAppSubtitle.AutoSize = true;
            this.lblAppSubtitle.Font = new Font("Segoe UI", 8.75F);
            this.lblAppSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblAppSubtitle.Location = new Point(19, 41);
            this.lblAppSubtitle.Name = "lblAppSubtitle";
            this.lblAppSubtitle.Text = "Lập trình mạng căn bản · Giao diện thực hành Windows Forms";

            // tlpBody
            this.tlpBody.BackColor = Color.FromArgb(241, 245, 249);
            this.tlpBody.ColumnCount = 1;
            this.tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpBody.RowCount = 3;
            this.tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
            this.tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));
            this.tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            this.tlpBody.Controls.Add(this.pnlCh3Border, 0, 0);
            this.tlpBody.Controls.Add(this.pnlCh4Border, 0, 1);
            this.tlpBody.Controls.Add(this.pnlLab4Border, 0, 2);
            this.tlpBody.Dock = DockStyle.Fill;
            this.tlpBody.Margin = new Padding(0);
            this.tlpBody.Name = "tlpBody";
            this.tlpBody.Padding = new Padding(16);

            // pnlCh3Border
            this.pnlCh3Border.BackColor = Color.FromArgb(226, 232, 240);
            this.pnlCh3Border.Controls.Add(this.tlpCh3Card);
            this.pnlCh3Border.Dock = DockStyle.Fill;
            this.pnlCh3Border.Margin = new Padding(0, 0, 0, 10);
            this.pnlCh3Border.Name = "pnlCh3Border";
            this.pnlCh3Border.Padding = new Padding(1);

            // tlpCh3Card
            this.tlpCh3Card.BackColor = Color.White;
            this.tlpCh3Card.ColumnCount = 1;
            this.tlpCh3Card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpCh3Card.RowCount = 2;
            this.tlpCh3Card.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            this.tlpCh3Card.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpCh3Card.Controls.Add(this.lblCh3Title, 0, 0);
            this.tlpCh3Card.Controls.Add(this.tlpMenu, 0, 1);
            this.tlpCh3Card.Dock = DockStyle.Fill;
            this.tlpCh3Card.Margin = new Padding(0);
            this.tlpCh3Card.Name = "tlpCh3Card";
            this.tlpCh3Card.Padding = new Padding(10, 8, 10, 10);

            // lblCh3Title
            this.lblCh3Title.Anchor = AnchorStyles.Left;
            this.lblCh3Title.AutoSize = true;
            this.lblCh3Title.Font = new Font("Segoe UI Bold", 8F, FontStyle.Bold);
            this.lblCh3Title.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblCh3Title.Margin = new Padding(4, 0, 0, 4);
            this.lblCh3Title.Name = "lblCh3Title";
            this.lblCh3Title.Text = "CHƯƠNG 3 — TCP / UDP SOCKET";

            // tlpMenu
            this.tlpMenu.ColumnCount = 2;
            this.tlpMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tlpMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tlpMenu.RowCount = 2;
            this.tlpMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.tlpMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.tlpMenu.Controls.Add(this.btnTcpServer, 0, 0);
            this.tlpMenu.Controls.Add(this.btnTcpClient, 1, 0);
            this.tlpMenu.Controls.Add(this.btnUdpServer, 0, 1);
            this.tlpMenu.Controls.Add(this.btnUdpClient, 1, 1);
            this.tlpMenu.Dock = DockStyle.Fill;
            this.tlpMenu.Margin = new Padding(0);
            this.tlpMenu.Name = "tlpMenu";

            // btnTcpServer
            this.btnTcpServer.BackColor = Color.FromArgb(37, 99, 235);
            this.btnTcpServer.Cursor = Cursors.Hand;
            this.btnTcpServer.Dock = DockStyle.Fill;
            this.btnTcpServer.FlatAppearance.BorderSize = 0;
            this.btnTcpServer.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            this.btnTcpServer.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
            this.btnTcpServer.FlatStyle = FlatStyle.Flat;
            this.btnTcpServer.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.btnTcpServer.ForeColor = Color.White;
            this.btnTcpServer.Margin = new Padding(4);
            this.btnTcpServer.Name = "btnTcpServer";
            this.btnTcpServer.TabIndex = 0;
            this.btnTcpServer.Text = "TCP Server";
            this.btnTcpServer.UseVisualStyleBackColor = false;
            this.btnTcpServer.Click += new EventHandler(this.btnTcpServer_Click);

            // btnTcpClient
            this.btnTcpClient.BackColor = Color.FromArgb(59, 130, 246);
            this.btnTcpClient.Cursor = Cursors.Hand;
            this.btnTcpClient.Dock = DockStyle.Fill;
            this.btnTcpClient.FlatAppearance.BorderSize = 0;
            this.btnTcpClient.FlatAppearance.MouseDownBackColor = Color.FromArgb(37, 99, 235);
            this.btnTcpClient.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            this.btnTcpClient.FlatStyle = FlatStyle.Flat;
            this.btnTcpClient.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.btnTcpClient.ForeColor = Color.White;
            this.btnTcpClient.Margin = new Padding(4);
            this.btnTcpClient.Name = "btnTcpClient";
            this.btnTcpClient.TabIndex = 1;
            this.btnTcpClient.Text = "TCP Client";
            this.btnTcpClient.UseVisualStyleBackColor = false;
            this.btnTcpClient.Click += new EventHandler(this.btnTcpClient_Click);

            // btnUdpServer
            this.btnUdpServer.BackColor = Color.FromArgb(16, 185, 129);
            this.btnUdpServer.Cursor = Cursors.Hand;
            this.btnUdpServer.Dock = DockStyle.Fill;
            this.btnUdpServer.FlatAppearance.BorderSize = 0;
            this.btnUdpServer.FlatAppearance.MouseDownBackColor = Color.FromArgb(5, 150, 105);
            this.btnUdpServer.FlatAppearance.MouseOverBackColor = Color.FromArgb(5, 150, 105);
            this.btnUdpServer.FlatStyle = FlatStyle.Flat;
            this.btnUdpServer.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.btnUdpServer.ForeColor = Color.White;
            this.btnUdpServer.Margin = new Padding(4);
            this.btnUdpServer.Name = "btnUdpServer";
            this.btnUdpServer.TabIndex = 2;
            this.btnUdpServer.Text = "UDP Server";
            this.btnUdpServer.UseVisualStyleBackColor = false;
            this.btnUdpServer.Click += new EventHandler(this.btnUdpServer_Click);

            // btnUdpClient
            this.btnUdpClient.BackColor = Color.FromArgb(52, 211, 153);
            this.btnUdpClient.Cursor = Cursors.Hand;
            this.btnUdpClient.Dock = DockStyle.Fill;
            this.btnUdpClient.FlatAppearance.BorderSize = 0;
            this.btnUdpClient.FlatAppearance.MouseDownBackColor = Color.FromArgb(16, 185, 129);
            this.btnUdpClient.FlatAppearance.MouseOverBackColor = Color.FromArgb(16, 185, 129);
            this.btnUdpClient.FlatStyle = FlatStyle.Flat;
            this.btnUdpClient.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.btnUdpClient.ForeColor = Color.White;
            this.btnUdpClient.Margin = new Padding(4);
            this.btnUdpClient.Name = "btnUdpClient";
            this.btnUdpClient.TabIndex = 3;
            this.btnUdpClient.Text = "UDP Client";
            this.btnUdpClient.UseVisualStyleBackColor = false;
            this.btnUdpClient.Click += new EventHandler(this.btnUdpClient_Click);

            // pnlCh4Border
            this.pnlCh4Border.BackColor = Color.FromArgb(199, 210, 254);
            this.pnlCh4Border.Controls.Add(this.tlpCh4Card);
            this.pnlCh4Border.Dock = DockStyle.Fill;
            this.pnlCh4Border.Margin = new Padding(0, 0, 0, 10);
            this.pnlCh4Border.Name = "pnlCh4Border";
            this.pnlCh4Border.Padding = new Padding(1);

            // tlpCh4Card
            this.tlpCh4Card.BackColor = Color.White;
            this.tlpCh4Card.ColumnCount = 1;
            this.tlpCh4Card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpCh4Card.RowCount = 2;
            this.tlpCh4Card.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            this.tlpCh4Card.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpCh4Card.Controls.Add(this.lblCh4Title, 0, 0);
            this.tlpCh4Card.Controls.Add(this.tlpHttpMenu, 0, 1);
            this.tlpCh4Card.Dock = DockStyle.Fill;
            this.tlpCh4Card.Margin = new Padding(0);
            this.tlpCh4Card.Name = "tlpCh4Card";
            this.tlpCh4Card.Padding = new Padding(10, 8, 10, 10);

            // lblCh4Title
            this.lblCh4Title.Anchor = AnchorStyles.Left;
            this.lblCh4Title.AutoSize = true;
            this.lblCh4Title.Font = new Font("Segoe UI Bold", 8F, FontStyle.Bold);
            this.lblCh4Title.ForeColor = Color.FromArgb(79, 70, 229);
            this.lblCh4Title.Margin = new Padding(4, 0, 0, 4);
            this.lblCh4Title.Name = "lblCh4Title";
            this.lblCh4Title.Text = "CHƯƠNG 4 — HTTP CƠ BẢN";

            // tlpHttpMenu
            this.tlpHttpMenu.ColumnCount = 2;
            this.tlpHttpMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tlpHttpMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tlpHttpMenu.RowCount = 1;
            this.tlpHttpMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpHttpMenu.Controls.Add(this.btnHttpClient, 0, 0);
            this.tlpHttpMenu.Controls.Add(this.btnHttpServer, 1, 0);
            this.tlpHttpMenu.Dock = DockStyle.Fill;
            this.tlpHttpMenu.Margin = new Padding(0);
            this.tlpHttpMenu.Name = "tlpHttpMenu";

            // btnHttpClient
            this.btnHttpClient.BackColor = Color.FromArgb(79, 70, 229);
            this.btnHttpClient.Cursor = Cursors.Hand;
            this.btnHttpClient.Dock = DockStyle.Fill;
            this.btnHttpClient.FlatAppearance.BorderSize = 0;
            this.btnHttpClient.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 48, 163);
            this.btnHttpClient.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 56, 202);
            this.btnHttpClient.FlatStyle = FlatStyle.Flat;
            this.btnHttpClient.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            this.btnHttpClient.ForeColor = Color.White;
            this.btnHttpClient.Margin = new Padding(4);
            this.btnHttpClient.Name = "btnHttpClient";
            this.btnHttpClient.TabIndex = 4;
            this.btnHttpClient.Text = "HTTP Web Client\r\n(HttpClient)";
            this.btnHttpClient.UseVisualStyleBackColor = false;
            this.btnHttpClient.Click += new EventHandler(this.btnHttpClient_Click);

            // btnHttpServer
            this.btnHttpServer.BackColor = Color.FromArgb(13, 148, 136);
            this.btnHttpServer.Cursor = Cursors.Hand;
            this.btnHttpServer.Dock = DockStyle.Fill;
            this.btnHttpServer.FlatAppearance.BorderSize = 0;
            this.btnHttpServer.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 94, 89);
            this.btnHttpServer.FlatAppearance.MouseOverBackColor = Color.FromArgb(15, 118, 110);
            this.btnHttpServer.FlatStyle = FlatStyle.Flat;
            this.btnHttpServer.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            this.btnHttpServer.ForeColor = Color.White;
            this.btnHttpServer.Margin = new Padding(4);
            this.btnHttpServer.Name = "btnHttpServer";
            this.btnHttpServer.TabIndex = 5;
            this.btnHttpServer.Text = "Mini HTTP Server\r\n(HttpListener)";
            this.btnHttpServer.UseVisualStyleBackColor = false;
            this.btnHttpServer.Click += new EventHandler(this.btnHttpServer_Click);

            // pnlLab4Border
            this.pnlLab4Border.BackColor = Color.FromArgb(253, 186, 116);
            this.pnlLab4Border.Controls.Add(this.tlpLab4Card);
            this.pnlLab4Border.Dock = DockStyle.Fill;
            this.pnlLab4Border.Margin = new Padding(0);
            this.pnlLab4Border.Name = "pnlLab4Border";
            this.pnlLab4Border.Padding = new Padding(1);

            // tlpLab4Card
            this.tlpLab4Card.BackColor = Color.White;
            this.tlpLab4Card.ColumnCount = 1;
            this.tlpLab4Card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpLab4Card.RowCount = 2;
            this.tlpLab4Card.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            this.tlpLab4Card.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpLab4Card.Controls.Add(this.lblLab4Title, 0, 0);
            this.tlpLab4Card.Controls.Add(this.tlpLab4Menu, 0, 1);
            this.tlpLab4Card.Dock = DockStyle.Fill;
            this.tlpLab4Card.Margin = new Padding(0);
            this.tlpLab4Card.Name = "tlpLab4Card";
            this.tlpLab4Card.Padding = new Padding(10, 8, 10, 10);

            // lblLab4Title
            this.lblLab4Title.Anchor = AnchorStyles.Left;
            this.lblLab4Title.AutoSize = true;
            this.lblLab4Title.Font = new Font("Segoe UI Bold", 8F, FontStyle.Bold);
            this.lblLab4Title.ForeColor = Color.FromArgb(234, 88, 12);
            this.lblLab4Title.Margin = new Padding(4, 0, 0, 4);
            this.lblLab4Title.Name = "lblLab4Title";
            this.lblLab4Title.Text = "LAB 4 (UIT) — 2 BÀI TRỌNG TÂM";

            // tlpLab4Menu
            this.tlpLab4Menu.ColumnCount = 2;
            this.tlpLab4Menu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tlpLab4Menu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tlpLab4Menu.RowCount = 1;
            this.tlpLab4Menu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpLab4Menu.Controls.Add(this.btnLab4Bai3, 0, 0);
            this.tlpLab4Menu.Controls.Add(this.btnLab4Bai7, 1, 0);
            this.tlpLab4Menu.Dock = DockStyle.Fill;
            this.tlpLab4Menu.Margin = new Padding(0);
            this.tlpLab4Menu.Name = "tlpLab4Menu";

            // btnLab4Bai3
            this.btnLab4Bai3.BackColor = Color.FromArgb(2, 132, 199);
            this.btnLab4Bai3.Cursor = Cursors.Hand;
            this.btnLab4Bai3.Dock = DockStyle.Fill;
            this.btnLab4Bai3.FlatAppearance.BorderSize = 0;
            this.btnLab4Bai3.FlatAppearance.MouseDownBackColor = Color.FromArgb(3, 105, 161);
            this.btnLab4Bai3.FlatAppearance.MouseOverBackColor = Color.FromArgb(3, 105, 161);
            this.btnLab4Bai3.FlatStyle = FlatStyle.Flat;
            this.btnLab4Bai3.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            this.btnLab4Bai3.ForeColor = Color.White;
            this.btnLab4Bai3.Margin = new Padding(4);
            this.btnLab4Bai3.Name = "btnLab4Bai3";
            this.btnLab4Bai3.TabIndex = 6;
            this.btnLab4Bai3.Text = "Bài 3 · Web Browser\r\n& Resource Downloader";
            this.btnLab4Bai3.UseVisualStyleBackColor = false;
            this.btnLab4Bai3.Click += new EventHandler(this.btnLab4Bai3_Click);

            // btnLab4Bai7
            this.btnLab4Bai7.BackColor = Color.FromArgb(234, 88, 12);
            this.btnLab4Bai7.Cursor = Cursors.Hand;
            this.btnLab4Bai7.Dock = DockStyle.Fill;
            this.btnLab4Bai7.FlatAppearance.BorderSize = 0;
            this.btnLab4Bai7.FlatAppearance.MouseDownBackColor = Color.FromArgb(154, 52, 18);
            this.btnLab4Bai7.FlatAppearance.MouseOverBackColor = Color.FromArgb(194, 65, 12);
            this.btnLab4Bai7.FlatStyle = FlatStyle.Flat;
            this.btnLab4Bai7.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            this.btnLab4Bai7.ForeColor = Color.White;
            this.btnLab4Bai7.Margin = new Padding(4);
            this.btnLab4Bai7.Name = "btnLab4Bai7";
            this.btnLab4Bai7.TabIndex = 7;
            this.btnLab4Bai7.Text = "Bài 7 · Hôm Nay Ăn Gì?\r\n(REST API + JWT)";
            this.btnLab4Bai7.UseVisualStyleBackColor = false;
            this.btnLab4Bai7.Click += new EventHandler(this.btnLab4Bai7_Click);

            // LauncherForm
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(480, 470);
            this.Controls.Add(this.tlpRoot);
            this.Font = new Font("Segoe UI", 9.5F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LauncherForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "NetLab UI Studio — Launcher";

            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tlpBody.ResumeLayout(false);
            this.pnlCh3Border.ResumeLayout(false);
            this.tlpCh3Card.ResumeLayout(false);
            this.tlpCh3Card.PerformLayout();
            this.tlpMenu.ResumeLayout(false);
            this.pnlCh4Border.ResumeLayout(false);
            this.tlpCh4Card.ResumeLayout(false);
            this.tlpCh4Card.PerformLayout();
            this.tlpHttpMenu.ResumeLayout(false);
            this.pnlLab4Border.ResumeLayout(false);
            this.tlpLab4Card.ResumeLayout(false);
            this.tlpLab4Card.PerformLayout();
            this.tlpLab4Menu.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
