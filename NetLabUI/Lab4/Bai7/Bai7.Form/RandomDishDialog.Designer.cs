using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NetLabUI.Lab4.Bai7
{
    partial class RandomDishDialog
    {
        private IContainer components = null;

        private TableLayoutPanel tlpRoot = null!;
        private Panel pnlAccent = null!;
        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        public Label lblResultHeadline = null!;
        private Panel pnlHeaderSep = null!;
        private Panel pnlBody = null!;
        private Panel pnlCardBorder = null!;
        private Panel pnlCard = null!;
        private TableLayoutPanel tlpCard = null!;
        private TableLayoutPanel tlpTop = null!;
        public PictureBox picDish = null!;
        private TableLayoutPanel tlpMeta = null!;
        public Label lblDishName = null!;
        public Label lblPrice = null!;
        public Label lblAddress = null!;
        public Label lblContributor = null!;
        private Label lblDescTag = null!;
        private Panel pnlDescWrap = null!;
        public RichTextBox rtbDescription = null!;
        private TableLayoutPanel tlpActions = null!;
        private Button btnClose = null!;
        private Button btnPickAgain = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tlpRoot = new TableLayoutPanel();
            this.pnlAccent = new Panel();
            this.pnlHeader = new Panel();
            this.lblTitle = new Label();
            this.lblResultHeadline = new Label();
            this.pnlHeaderSep = new Panel();
            this.pnlBody = new Panel();
            this.pnlCardBorder = new Panel();
            this.pnlCard = new Panel();
            this.tlpCard = new TableLayoutPanel();
            this.tlpTop = new TableLayoutPanel();
            this.picDish = new PictureBox();
            this.tlpMeta = new TableLayoutPanel();
            this.lblDishName = new Label();
            this.lblPrice = new Label();
            this.lblAddress = new Label();
            this.lblContributor = new Label();
            this.lblDescTag = new Label();
            this.pnlDescWrap = new Panel();
            this.rtbDescription = new RichTextBox();
            this.tlpActions = new TableLayoutPanel();
            this.btnClose = new Button();
            this.btnPickAgain = new Button();

            ((ISupportInitialize)(this.picDish)).BeginInit();
            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlCardBorder.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.tlpCard.SuspendLayout();
            this.tlpTop.SuspendLayout();
            this.tlpMeta.SuspendLayout();
            this.pnlDescWrap.SuspendLayout();
            this.tlpActions.SuspendLayout();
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
            this.tlpRoot.Controls.Add(this.pnlBody, 0, 3);
            this.tlpRoot.Dock = DockStyle.Fill;
            this.tlpRoot.Margin = new Padding(0);
            this.tlpRoot.Name = "tlpRoot";

            // pnlAccent
            this.pnlAccent.BackColor = Color.FromArgb(234, 88, 12);
            this.pnlAccent.Dock = DockStyle.Fill;
            this.pnlAccent.Margin = new Padding(0);
            this.pnlAccent.Name = "pnlAccent";

            // pnlHeader
            this.pnlHeader.BackColor = Color.White;
            this.pnlHeader.Controls.Add(this.lblResultHeadline);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = DockStyle.Fill;
            this.pnlHeader.Margin = new Padding(0);
            this.pnlHeader.Name = "pnlHeader";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(234, 88, 12);
            this.lblTitle.Location = new Point(18, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "GỢI Ý MÓN ĂN HÔM NAY";

            // lblResultHeadline
            this.lblResultHeadline.AutoSize = true;
            this.lblResultHeadline.Font = new Font("Segoe UI", 8.75F);
            this.lblResultHeadline.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblResultHeadline.Location = new Point(19, 35);
            this.lblResultHeadline.Name = "lblResultHeadline";
            this.lblResultHeadline.Text = "Kết quả chọn ngẫu nhiên";

            // pnlHeaderSep
            this.pnlHeaderSep.BackColor = Color.FromArgb(226, 232, 240);
            this.pnlHeaderSep.Dock = DockStyle.Fill;
            this.pnlHeaderSep.Margin = new Padding(0);
            this.pnlHeaderSep.Name = "pnlHeaderSep";

            // pnlBody
            this.pnlBody.BackColor = Color.FromArgb(241, 245, 249);
            this.pnlBody.Controls.Add(this.pnlCardBorder);
            this.pnlBody.Dock = DockStyle.Fill;
            this.pnlBody.Margin = new Padding(0);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new Padding(16);

            // pnlCardBorder
            this.pnlCardBorder.BackColor = Color.FromArgb(226, 232, 240);
            this.pnlCardBorder.Controls.Add(this.pnlCard);
            this.pnlCardBorder.Dock = DockStyle.Fill;
            this.pnlCardBorder.Name = "pnlCardBorder";
            this.pnlCardBorder.Padding = new Padding(1);

            // pnlCard
            this.pnlCard.BackColor = Color.White;
            this.pnlCard.Controls.Add(this.tlpCard);
            this.pnlCard.Dock = DockStyle.Fill;
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Padding = new Padding(14);

            // tlpCard
            this.tlpCard.ColumnCount = 1;
            this.tlpCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpCard.RowCount = 4;
            this.tlpCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 158F));
            this.tlpCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            this.tlpCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            this.tlpCard.Controls.Add(this.tlpTop, 0, 0);
            this.tlpCard.Controls.Add(this.lblDescTag, 0, 1);
            this.tlpCard.Controls.Add(this.pnlDescWrap, 0, 2);
            this.tlpCard.Controls.Add(this.tlpActions, 0, 3);
            this.tlpCard.Dock = DockStyle.Fill;
            this.tlpCard.Margin = new Padding(0);
            this.tlpCard.Name = "tlpCard";

            // tlpTop
            this.tlpTop.ColumnCount = 2;
            this.tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 194F));
            this.tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpTop.RowCount = 1;
            this.tlpTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpTop.Controls.Add(this.picDish, 0, 0);
            this.tlpTop.Controls.Add(this.tlpMeta, 1, 0);
            this.tlpTop.Dock = DockStyle.Fill;
            this.tlpTop.Margin = new Padding(0);
            this.tlpTop.Name = "tlpTop";

            // picDish
            this.picDish.BackColor = Color.FromArgb(241, 245, 249);
            this.picDish.Dock = DockStyle.Fill;
            this.picDish.Margin = new Padding(0, 0, 14, 0);
            this.picDish.Name = "picDish";
            this.picDish.SizeMode = PictureBoxSizeMode.Zoom;
            this.picDish.TabStop = false;

            // tlpMeta
            this.tlpMeta.ColumnCount = 1;
            this.tlpMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpMeta.RowCount = 4;
            this.tlpMeta.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            this.tlpMeta.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.tlpMeta.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.tlpMeta.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpMeta.Controls.Add(this.lblDishName, 0, 0);
            this.tlpMeta.Controls.Add(this.lblPrice, 0, 1);
            this.tlpMeta.Controls.Add(this.lblAddress, 0, 2);
            this.tlpMeta.Controls.Add(this.lblContributor, 0, 3);
            this.tlpMeta.Dock = DockStyle.Fill;
            this.tlpMeta.Margin = new Padding(0);
            this.tlpMeta.Name = "tlpMeta";

            // lblDishName
            this.lblDishName.Dock = DockStyle.Fill;
            this.lblDishName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblDishName.ForeColor = Color.FromArgb(220, 38, 38);
            this.lblDishName.Name = "lblDishName";
            this.lblDishName.Text = "Phở Bò";
            this.lblDishName.TextAlign = ContentAlignment.MiddleLeft;

            // lblPrice
            this.lblPrice.Dock = DockStyle.Fill;
            this.lblPrice.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblPrice.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Text = "Giá: —";
            this.lblPrice.TextAlign = ContentAlignment.MiddleLeft;

            // lblAddress
            this.lblAddress.Dock = DockStyle.Fill;
            this.lblAddress.Font = new Font("Segoe UI", 9.25F);
            this.lblAddress.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Text = "Địa chỉ: —";
            this.lblAddress.TextAlign = ContentAlignment.MiddleLeft;

            // lblContributor
            this.lblContributor.Dock = DockStyle.Fill;
            this.lblContributor.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            this.lblContributor.ForeColor = Color.FromArgb(5, 150, 105);
            this.lblContributor.Name = "lblContributor";
            this.lblContributor.Text = "Đóng góp: —";
            this.lblContributor.TextAlign = ContentAlignment.MiddleLeft;

            // lblDescTag
            this.lblDescTag.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblDescTag.AutoSize = true;
            this.lblDescTag.Font = new Font("Segoe UI Bold", 8F, FontStyle.Bold);
            this.lblDescTag.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblDescTag.Name = "lblDescTag";
            this.lblDescTag.Text = "MÔ TẢ";

            // pnlDescWrap
            this.pnlDescWrap.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlDescWrap.BorderStyle = BorderStyle.FixedSingle;
            this.pnlDescWrap.Controls.Add(this.rtbDescription);
            this.pnlDescWrap.Dock = DockStyle.Fill;
            this.pnlDescWrap.Margin = new Padding(0, 4, 0, 0);
            this.pnlDescWrap.Name = "pnlDescWrap";
            this.pnlDescWrap.Padding = new Padding(8);

            // rtbDescription
            this.rtbDescription.BackColor = Color.FromArgb(248, 250, 252);
            this.rtbDescription.BorderStyle = BorderStyle.None;
            this.rtbDescription.Dock = DockStyle.Fill;
            this.rtbDescription.Font = new Font("Segoe UI", 9.5F);
            this.rtbDescription.ForeColor = Color.FromArgb(51, 65, 85);
            this.rtbDescription.Name = "rtbDescription";
            this.rtbDescription.ReadOnly = true;
            this.rtbDescription.TabIndex = 0;
            this.rtbDescription.Text = "";

            // tlpActions
            this.tlpActions.ColumnCount = 2;
            this.tlpActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            this.tlpActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            this.tlpActions.RowCount = 1;
            this.tlpActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpActions.Controls.Add(this.btnClose, 0, 0);
            this.tlpActions.Controls.Add(this.btnPickAgain, 1, 0);
            this.tlpActions.Dock = DockStyle.Fill;
            this.tlpActions.Margin = new Padding(0, 10, 0, 0);
            this.tlpActions.Name = "tlpActions";

            // btnClose
            this.btnClose.BackColor = Color.FromArgb(248, 250, 252);
            this.btnClose.Cursor = Cursors.Hand;
            this.btnClose.Dock = DockStyle.Fill;
            this.btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            this.btnClose.FlatAppearance.BorderSize = 1;
            this.btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.btnClose.ForeColor = Color.FromArgb(51, 65, 85);
            this.btnClose.Margin = new Padding(0, 0, 6, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new EventHandler(this.btnClose_Click);

            // btnPickAgain
            this.btnPickAgain.BackColor = Color.FromArgb(234, 88, 12);
            this.btnPickAgain.Cursor = Cursors.Hand;
            this.btnPickAgain.Dock = DockStyle.Fill;
            this.btnPickAgain.FlatAppearance.BorderSize = 0;
            this.btnPickAgain.FlatAppearance.MouseDownBackColor = Color.FromArgb(154, 52, 18);
            this.btnPickAgain.FlatAppearance.MouseOverBackColor = Color.FromArgb(194, 65, 12);
            this.btnPickAgain.FlatStyle = FlatStyle.Flat;
            this.btnPickAgain.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.btnPickAgain.ForeColor = Color.White;
            this.btnPickAgain.Margin = new Padding(6, 0, 0, 0);
            this.btnPickAgain.Name = "btnPickAgain";
            this.btnPickAgain.TabIndex = 2;
            this.btnPickAgain.Text = "Chọn món khác";
            this.btnPickAgain.UseVisualStyleBackColor = false;
            this.btnPickAgain.Click += new EventHandler(this.btnPickAgain_Click);

            // RandomDishDialog
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(520, 420);
            this.Controls.Add(this.tlpRoot);
            this.Font = new Font("Segoe UI", 9.5F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "RandomDishDialog";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Hôm nay ăn món này!";

            ((ISupportInitialize)(this.picDish)).EndInit();
            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.pnlCardBorder.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.tlpCard.ResumeLayout(false);
            this.tlpCard.PerformLayout();
            this.tlpTop.ResumeLayout(false);
            this.tlpMeta.ResumeLayout(false);
            this.pnlDescWrap.ResumeLayout(false);
            this.tlpActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
