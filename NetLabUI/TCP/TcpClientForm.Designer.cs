using System;
using System.Drawing;
using System.Windows.Forms;

namespace NetLabUI.TCP
{
    partial class TcpClientForm
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel tlpMain = null!;
        private TableLayoutPanel tlpTop = null!;
        private Label lblIp = null!;
        private TextBox txtIp = null!;
        private Label lblPort = null!;
        private TextBox txtPort = null!;
        private Button btnConnect = null!;
        private Button btnDisconnect = null!;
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
            this.tlpMain = new TableLayoutPanel();
            this.tlpTop = new TableLayoutPanel();
            this.lblIp = new Label();
            this.txtIp = new TextBox();
            this.lblPort = new Label();
            this.txtPort = new TextBox();
            this.btnConnect = new Button();
            this.btnDisconnect = new Button();
            this.rtbLog = new RichTextBox();
            this.tlpBottom = new TableLayoutPanel();
            this.txtMessage = new TextBox();
            this.btnSend = new Button();

            this.tlpMain.SuspendLayout();
            this.tlpTop.SuspendLayout();
            this.tlpBottom.SuspendLayout();
            this.SuspendLayout();

            // tlpMain
            this.tlpMain.ColumnCount = 1;
            this.tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpMain.RowCount = 3;
            this.tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            this.tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            this.tlpMain.Controls.Add(this.tlpTop, 0, 0);
            this.tlpMain.Controls.Add(this.rtbLog, 0, 1);
            this.tlpMain.Controls.Add(this.tlpBottom, 0, 2);
            this.tlpMain.Dock = DockStyle.Fill;
            this.tlpMain.Name = "tlpMain";

            // tlpTop
            this.tlpTop.ColumnCount = 6;
            this.tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            this.tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            this.tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            this.tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            this.tlpTop.RowCount = 1;
            this.tlpTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpTop.Controls.Add(this.lblIp, 0, 0);
            this.tlpTop.Controls.Add(this.txtIp, 1, 0);
            this.tlpTop.Controls.Add(this.lblPort, 2, 0);
            this.tlpTop.Controls.Add(this.txtPort, 3, 0);
            this.tlpTop.Controls.Add(this.btnConnect, 4, 0);
            this.tlpTop.Controls.Add(this.btnDisconnect, 5, 0);
            this.tlpTop.Dock = DockStyle.Fill;
            this.tlpTop.Margin = new Padding(0, 0, 0, 8);
            this.tlpTop.Name = "tlpTop";

            // lblIp
            this.lblIp.Anchor = AnchorStyles.Left;
            this.lblIp.AutoSize = true;
            this.lblIp.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblIp.Margin = new Padding(0, 0, 6, 0);
            this.lblIp.Name = "lblIp";
            this.lblIp.Text = "IP";

            // txtIp
            this.txtIp.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtIp.Margin = new Padding(0, 0, 8, 0);
            this.txtIp.Name = "txtIp";
            this.txtIp.TabIndex = 0;
            this.txtIp.Text = "127.0.0.1";

            // lblPort
            this.lblPort.Anchor = AnchorStyles.Left;
            this.lblPort.AutoSize = true;
            this.lblPort.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblPort.Margin = new Padding(0, 0, 6, 0);
            this.lblPort.Name = "lblPort";
            this.lblPort.Text = "Port";

            // txtPort
            this.txtPort.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtPort.Margin = new Padding(0, 0, 8, 0);
            this.txtPort.Name = "txtPort";
            this.txtPort.TabIndex = 1;
            this.txtPort.Text = "8080";

            // btnConnect
            this.btnConnect.BackColor = Color.FromArgb(37, 99, 235);
            this.btnConnect.Cursor = Cursors.Hand;
            this.btnConnect.Dock = DockStyle.Fill;
            this.btnConnect.FlatAppearance.BorderSize = 0;
            this.btnConnect.FlatStyle = FlatStyle.Flat;
            this.btnConnect.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnConnect.ForeColor = Color.White;
            this.btnConnect.Margin = new Padding(0, 0, 6, 0);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.TabIndex = 2;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new EventHandler(this.btnConnect_Click);

            // btnDisconnect
            this.btnDisconnect.BackColor = Color.FromArgb(220, 38, 38);
            this.btnDisconnect.Cursor = Cursors.Hand;
            this.btnDisconnect.Dock = DockStyle.Fill;
            this.btnDisconnect.FlatAppearance.BorderSize = 0;
            this.btnDisconnect.FlatStyle = FlatStyle.Flat;
            this.btnDisconnect.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnDisconnect.ForeColor = Color.White;
            this.btnDisconnect.Margin = new Padding(0);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.TabIndex = 3;
            this.btnDisconnect.Text = "Disconnect";
            this.btnDisconnect.UseVisualStyleBackColor = false;
            this.btnDisconnect.Click += new EventHandler(this.btnDisconnect_Click);

            // rtbLog
            this.rtbLog.BackColor = Color.FromArgb(15, 23, 42);
            this.rtbLog.BorderStyle = BorderStyle.None;
            this.rtbLog.Dock = DockStyle.Fill;
            this.rtbLog.Font = new Font("Consolas", 9.5F);
            this.rtbLog.ForeColor = Color.FromArgb(226, 232, 240);
            this.rtbLog.Margin = new Padding(0, 0, 0, 8);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.ReadOnly = true;
            this.rtbLog.ScrollBars = RichTextBoxScrollBars.Vertical;
            this.rtbLog.TabIndex = 4;

            // tlpBottom
            this.tlpBottom.ColumnCount = 2;
            this.tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            this.tlpBottom.RowCount = 1;
            this.tlpBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpBottom.Controls.Add(this.txtMessage, 0, 0);
            this.tlpBottom.Controls.Add(this.btnSend, 1, 0);
            this.tlpBottom.Dock = DockStyle.Fill;
            this.tlpBottom.Margin = new Padding(0);
            this.tlpBottom.Name = "tlpBottom";

            // txtMessage
            this.txtMessage.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtMessage.Margin = new Padding(0, 0, 8, 0);
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.TabIndex = 5;

            // btnSend
            this.btnSend.BackColor = Color.FromArgb(37, 99, 235);
            this.btnSend.Cursor = Cursors.Hand;
            this.btnSend.Dock = DockStyle.Fill;
            this.btnSend.FlatAppearance.BorderSize = 0;
            this.btnSend.FlatStyle = FlatStyle.Flat;
            this.btnSend.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnSend.ForeColor = Color.White;
            this.btnSend.Margin = new Padding(0);
            this.btnSend.Name = "btnSend";
            this.btnSend.TabIndex = 6;
            this.btnSend.Text = "Gửi";
            this.btnSend.UseVisualStyleBackColor = false;
            this.btnSend.Click += new EventHandler(this.btnSend_Click);

            // TcpClientForm
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(248, 250, 252);
            this.ClientSize = new Size(540, 400);
            this.Controls.Add(this.tlpMain);
            this.Font = new Font("Segoe UI", 9.5F);
            this.MinimumSize = new Size(460, 320);
            this.Name = "TcpClientForm";
            this.Padding = new Padding(12);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "TCP Client";

            this.tlpMain.ResumeLayout(false);
            this.tlpTop.ResumeLayout(false);
            this.tlpTop.PerformLayout();
            this.tlpBottom.ResumeLayout(false);
            this.tlpBottom.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
