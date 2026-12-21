using System;
using System.Drawing;
using System.Windows.Forms;

namespace NetLabUI.UDP
{
    partial class UdpServerForm
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel tlpMain = null!;
        private TableLayoutPanel tlpTop = null!;
        private Label lblPort = null!;
        private TextBox txtPort = null!;
        private Button btnStart = null!;
        private Button btnStop = null!;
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
            this.lblPort = new Label();
            this.txtPort = new TextBox();
            this.btnStart = new Button();
            this.btnStop = new Button();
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
            this.tlpTop.ColumnCount = 4;
            this.tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            this.tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            this.tlpTop.RowCount = 1;
            this.tlpTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpTop.Controls.Add(this.lblPort, 0, 0);
            this.tlpTop.Controls.Add(this.txtPort, 1, 0);
            this.tlpTop.Controls.Add(this.btnStart, 2, 0);
            this.tlpTop.Controls.Add(this.btnStop, 3, 0);
            this.tlpTop.Dock = DockStyle.Fill;
            this.tlpTop.Margin = new Padding(0, 0, 0, 8);
            this.tlpTop.Name = "tlpTop";

            // lblPort
            this.lblPort.Anchor = AnchorStyles.Left;
            this.lblPort.AutoSize = true;
            this.lblPort.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblPort.Margin = new Padding(0, 0, 8, 0);
            this.lblPort.Name = "lblPort";
            this.lblPort.Text = "Port";

            // txtPort
            this.txtPort.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtPort.Margin = new Padding(0, 0, 8, 0);
            this.txtPort.Name = "txtPort";
            this.txtPort.TabIndex = 0;
            this.txtPort.Text = "8080";

            // btnStart
            this.btnStart.BackColor = Color.FromArgb(16, 185, 129);
            this.btnStart.Cursor = Cursors.Hand;
            this.btnStart.Dock = DockStyle.Fill;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.FlatStyle = FlatStyle.Flat;
            this.btnStart.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnStart.ForeColor = Color.White;
            this.btnStart.Margin = new Padding(0, 0, 6, 0);
            this.btnStart.Name = "btnStart";
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "Listen";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new EventHandler(this.btnStart_Click);

            // btnStop
            this.btnStop.BackColor = Color.FromArgb(220, 38, 38);
            this.btnStop.Cursor = Cursors.Hand;
            this.btnStop.Dock = DockStyle.Fill;
            this.btnStop.FlatAppearance.BorderSize = 0;
            this.btnStop.FlatStyle = FlatStyle.Flat;
            this.btnStop.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnStop.ForeColor = Color.White;
            this.btnStop.Margin = new Padding(0);
            this.btnStop.Name = "btnStop";
            this.btnStop.TabIndex = 2;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new EventHandler(this.btnStop_Click);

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
            this.rtbLog.TabIndex = 3;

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
            this.txtMessage.TabIndex = 4;

            // btnSend
            this.btnSend.BackColor = Color.FromArgb(16, 185, 129);
            this.btnSend.Cursor = Cursors.Hand;
            this.btnSend.Dock = DockStyle.Fill;
            this.btnSend.FlatAppearance.BorderSize = 0;
            this.btnSend.FlatStyle = FlatStyle.Flat;
            this.btnSend.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnSend.ForeColor = Color.White;
            this.btnSend.Margin = new Padding(0);
            this.btnSend.Name = "btnSend";
            this.btnSend.TabIndex = 5;
            this.btnSend.Text = "Gửi";
            this.btnSend.UseVisualStyleBackColor = false;
            this.btnSend.Click += new EventHandler(this.btnSend_Click);

            // UdpServerForm
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(248, 250, 252);
            this.ClientSize = new Size(500, 400);
            this.Controls.Add(this.tlpMain);
            this.Font = new Font("Segoe UI", 9.5F);
            this.MinimumSize = new Size(420, 320);
            this.Name = "UdpServerForm";
            this.Padding = new Padding(12);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "UDP Server";

            this.tlpMain.ResumeLayout(false);
            this.tlpTop.ResumeLayout(false);
            this.tlpTop.PerformLayout();
            this.tlpBottom.ResumeLayout(false);
            this.tlpBottom.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
