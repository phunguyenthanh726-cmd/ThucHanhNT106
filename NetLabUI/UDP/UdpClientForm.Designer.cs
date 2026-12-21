using System;
using System.Drawing;
using System.Windows.Forms;

namespace NetLabUI.UDP
{
    partial class UdpClientForm
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel tlpMain = null!;
        private TableLayoutPanel tlpTop = null!;
        private Label lblIp = null!;
        private TextBox txtIp = null!;
        private Label lblPort = null!;
        private TextBox txtPort = null!;
        private RichTextBox rtbLog = null!;
        private TableLayoutPanel tlpBottom = null!;
        private TextBox txtMessage = null!;
        private Button btnSend = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tlpMain = new TableLayoutPanel();
            tlpTop = new TableLayoutPanel();
            lblIp = new Label();
            txtIp = new TextBox();
            lblPort = new Label();
            txtPort = new TextBox();
            rtbLog = new RichTextBox();
            tlpBottom = new TableLayoutPanel();
            txtMessage = new TextBox();
            btnSend = new Button();
            tlpMain.SuspendLayout();
            tlpTop.SuspendLayout();
            tlpBottom.SuspendLayout();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(tlpTop, 0, 0);
            tlpMain.Controls.Add(rtbLog, 0, 1);
            tlpMain.Controls.Add(tlpBottom, 0, 2);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(12, 12);
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 3;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpMain.Size = new Size(476, 376);
            tlpMain.TabIndex = 0;
            // 
            // tlpTop
            // 
            tlpTop.ColumnCount = 4;
            tlpTop.ColumnStyles.Add(new ColumnStyle());
            tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tlpTop.ColumnStyles.Add(new ColumnStyle());
            tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpTop.Controls.Add(lblIp, 0, 0);
            tlpTop.Controls.Add(txtIp, 1, 0);
            tlpTop.Controls.Add(lblPort, 2, 0);
            tlpTop.Controls.Add(txtPort, 3, 0);
            tlpTop.Dock = DockStyle.Fill;
            tlpTop.Location = new Point(0, 0);
            tlpTop.Margin = new Padding(0, 0, 0, 8);
            tlpTop.Name = "tlpTop";
            tlpTop.RowCount = 1;
            tlpTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTop.Size = new Size(476, 30);
            tlpTop.TabIndex = 0;
            // 
            // lblIp
            // 
            lblIp.Anchor = AnchorStyles.Left;
            lblIp.AutoSize = true;
            lblIp.ForeColor = Color.FromArgb(51, 65, 85);
            lblIp.Location = new Point(0, 4);
            lblIp.Margin = new Padding(0, 0, 6, 0);
            lblIp.Name = "lblIp";
            lblIp.Size = new Size(23, 21);
            lblIp.TabIndex = 0;
            lblIp.Text = "IP";
            // 
            // txtIp
            // 
            txtIp.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtIp.Location = new Point(29, 0);
            txtIp.Margin = new Padding(0, 0, 8, 0);
            txtIp.Name = "txtIp";
            txtIp.Size = new Size(274, 29);
            txtIp.TabIndex = 0;
            txtIp.Text = "127.0.0.1";
            // 
            // lblPort
            // 
            lblPort.Anchor = AnchorStyles.Left;
            lblPort.AutoSize = true;
            lblPort.ForeColor = Color.FromArgb(51, 65, 85);
            lblPort.Location = new Point(311, 4);
            lblPort.Margin = new Padding(0, 0, 6, 0);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(38, 21);
            lblPort.TabIndex = 1;
            lblPort.Text = "Port";
            // 
            // txtPort
            // 
            txtPort.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPort.Location = new Point(355, 0);
            txtPort.Margin = new Padding(0);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(121, 29);
            txtPort.TabIndex = 1;
            txtPort.Text = "8080";
            // 
            // rtbLog
            // 
            rtbLog.BackColor = Color.FromArgb(15, 23, 42);
            rtbLog.BorderStyle = BorderStyle.None;
            rtbLog.Dock = DockStyle.Fill;
            rtbLog.Font = new Font("Consolas", 9.5F);
            rtbLog.ForeColor = Color.FromArgb(226, 232, 240);
            rtbLog.Location = new Point(0, 38);
            rtbLog.Margin = new Padding(0, 0, 0, 8);
            rtbLog.Name = "rtbLog";
            rtbLog.ReadOnly = true;
            rtbLog.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbLog.Size = new Size(476, 292);
            rtbLog.TabIndex = 2;
            rtbLog.Text = "";
            // 
            // tlpBottom
            // 
            tlpBottom.ColumnCount = 2;
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            tlpBottom.Controls.Add(txtMessage, 0, 0);
            tlpBottom.Controls.Add(btnSend, 1, 0);
            tlpBottom.Dock = DockStyle.Fill;
            tlpBottom.Location = new Point(0, 338);
            tlpBottom.Margin = new Padding(0);
            tlpBottom.Name = "tlpBottom";
            tlpBottom.RowCount = 1;
            tlpBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBottom.Size = new Size(476, 38);
            tlpBottom.TabIndex = 3;
            // 
            // txtMessage
            // 
            txtMessage.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtMessage.Location = new Point(0, 4);
            txtMessage.Margin = new Padding(0, 0, 8, 0);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(380, 29);
            txtMessage.TabIndex = 3;
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.FromArgb(16, 185, 129);
            btnSend.Cursor = Cursors.Hand;
            btnSend.Dock = DockStyle.Fill;
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(388, 0);
            btnSend.Margin = new Padding(0);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(88, 38);
            btnSend.TabIndex = 4;
            btnSend.Text = "Gửi";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // UdpClientForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(500, 400);
            Controls.Add(tlpMain);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(420, 320);
            Name = "UdpClientForm";
            Padding = new Padding(12);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UDP Client";
            Load += UdpClientForm_Load;
            tlpMain.ResumeLayout(false);
            tlpTop.ResumeLayout(false);
            tlpTop.PerformLayout();
            tlpBottom.ResumeLayout(false);
            tlpBottom.PerformLayout();
            ResumeLayout(false);
        }
    }
}
