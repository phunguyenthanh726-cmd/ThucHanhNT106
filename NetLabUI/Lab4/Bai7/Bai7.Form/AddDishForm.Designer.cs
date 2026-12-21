using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NetLabUI.Lab4.Bai7
{
    partial class AddDishForm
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
        private Label lblDishName = null!;
        private TextBox txtDishName = null!;
        private Label lblPrice = null!;
        private TextBox txtPrice = null!;
        private Label lblAddress = null!;
        private TextBox txtAddress = null!;
        private Label lblImageUrl = null!;
        private TextBox txtImageUrl = null!;
        private Label lblDescription = null!;
        private Panel pnlDescBorder = null!;
        private RichTextBox rtbDescription = null!;
        private TableLayoutPanel tlpActions = null!;
        private Button btnClear = null!;
        private Button btnAdd = null!;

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
            lblDishName = new Label();
            txtDishName = new TextBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblImageUrl = new Label();
            txtImageUrl = new TextBox();
            lblDescription = new Label();
            pnlDescBorder = new Panel();
            rtbDescription = new RichTextBox();
            tlpActions = new TableLayoutPanel();
            btnClear = new Button();
            btnAdd = new Button();
            tlpRoot.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlCardBorder.SuspendLayout();
            pnlCard.SuspendLayout();
            tlpForm.SuspendLayout();
            pnlDescBorder.SuspendLayout();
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
            tlpRoot.Size = new Size(480, 470);
            tlpRoot.TabIndex = 0;
            // 
            // pnlAccent
            // 
            pnlAccent.BackColor = Color.FromArgb(5, 150, 105);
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
            lblSubtitle.Size = new Size(180, 20);
            lblSubtitle.TabIndex = 0;
            lblSubtitle.Text = "POST /api/v1/monan/add";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(18, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(226, 30);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "THÊM MÓN ĂN MỚI";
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
            pnlBody.Size = new Size(480, 403);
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
            pnlCardBorder.Size = new Size(448, 371);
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
            pnlCard.Size = new Size(446, 369);
            pnlCard.TabIndex = 0;
            // 
            // tlpForm
            // 
            tlpForm.ColumnCount = 1;
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpForm.Controls.Add(lblDishName, 0, 0);
            tlpForm.Controls.Add(txtDishName, 0, 1);
            tlpForm.Controls.Add(lblPrice, 0, 2);
            tlpForm.Controls.Add(txtPrice, 0, 3);
            tlpForm.Controls.Add(lblAddress, 0, 4);
            tlpForm.Controls.Add(txtAddress, 0, 5);
            tlpForm.Controls.Add(lblImageUrl, 0, 6);
            tlpForm.Controls.Add(txtImageUrl, 0, 7);
            tlpForm.Controls.Add(lblDescription, 0, 8);
            tlpForm.Controls.Add(pnlDescBorder, 0, 9);
            tlpForm.Controls.Add(tlpActions, 0, 10);
            tlpForm.Dock = DockStyle.Fill;
            tlpForm.Location = new Point(16, 12);
            tlpForm.Margin = new Padding(0);
            tlpForm.Name = "tlpForm";
            tlpForm.RowCount = 11;
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpForm.Size = new Size(414, 343);
            tlpForm.TabIndex = 0;
            // 
            // lblDishName
            // 
            lblDishName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDishName.AutoSize = true;
            lblDishName.Font = new Font("Segoe UI Semibold", 8.5F);
            lblDishName.ForeColor = Color.FromArgb(71, 85, 105);
            lblDishName.Location = new Point(3, 0);
            lblDishName.Name = "lblDishName";
            lblDishName.Size = new Size(93, 20);
            lblDishName.TabIndex = 0;
            lblDishName.Text = "Tên món ăn:";
            // 
            // txtDishName
            // 
            txtDishName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDishName.Location = new Point(3, 23);
            txtDishName.Name = "txtDishName";
            txtDishName.PlaceholderText = "Ví dụ: Bún Bò Huế";
            txtDishName.Size = new Size(408, 29);
            txtDishName.TabIndex = 0;
            // 
            // lblPrice
            // 
            lblPrice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI Semibold", 8.5F);
            lblPrice.ForeColor = Color.FromArgb(71, 85, 105);
            lblPrice.Location = new Point(3, 54);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(82, 20);
            lblPrice.TabIndex = 1;
            lblPrice.Text = "Giá (VNĐ):";
            // 
            // txtPrice
            // 
            txtPrice.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPrice.Location = new Point(3, 77);
            txtPrice.Name = "txtPrice";
            txtPrice.PlaceholderText = "Ví dụ: 45000";
            txtPrice.Size = new Size(408, 29);
            txtPrice.TabIndex = 1;
            // 
            // lblAddress
            // 
            lblAddress.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI Semibold", 8.5F);
            lblAddress.ForeColor = Color.FromArgb(71, 85, 105);
            lblAddress.Location = new Point(3, 108);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(60, 20);
            lblAddress.TabIndex = 2;
            lblAddress.Text = "Địa chỉ:";
            // 
            // txtAddress
            // 
            txtAddress.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.Location = new Point(3, 131);
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "Ví dụ: Khu phố 6, Linh Trung, Thủ Đức";
            txtAddress.Size = new Size(408, 29);
            txtAddress.TabIndex = 2;
            // 
            // lblImageUrl
            // 
            lblImageUrl.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblImageUrl.AutoSize = true;
            lblImageUrl.Font = new Font("Segoe UI Semibold", 8.5F);
            lblImageUrl.ForeColor = Color.FromArgb(71, 85, 105);
            lblImageUrl.Location = new Point(3, 162);
            lblImageUrl.Name = "lblImageUrl";
            lblImageUrl.Size = new Size(105, 20);
            lblImageUrl.TabIndex = 3;
            lblImageUrl.Text = "URL hình ảnh:";
            // 
            // txtImageUrl
            // 
            txtImageUrl.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtImageUrl.Font = new Font("Consolas", 9F);
            txtImageUrl.Location = new Point(3, 185);
            txtImageUrl.Name = "txtImageUrl";
            txtImageUrl.PlaceholderText = "https://...";
            txtImageUrl.Size = new Size(408, 25);
            txtImageUrl.TabIndex = 3;
            // 
            // lblDescription
            // 
            lblDescription.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI Semibold", 8.5F);
            lblDescription.ForeColor = Color.FromArgb(71, 85, 105);
            lblDescription.Location = new Point(3, 218);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(53, 20);
            lblDescription.TabIndex = 4;
            lblDescription.Text = "Mô tả:";
            // 
            // pnlDescBorder
            // 
            pnlDescBorder.BackColor = Color.FromArgb(203, 213, 225);
            pnlDescBorder.Controls.Add(rtbDescription);
            pnlDescBorder.Dock = DockStyle.Fill;
            pnlDescBorder.Location = new Point(0, 240);
            pnlDescBorder.Margin = new Padding(0, 2, 0, 0);
            pnlDescBorder.Name = "pnlDescBorder";
            pnlDescBorder.Padding = new Padding(1);
            pnlDescBorder.Size = new Size(414, 55);
            pnlDescBorder.TabIndex = 5;
            // 
            // rtbDescription
            // 
            rtbDescription.BackColor = Color.FromArgb(248, 250, 252);
            rtbDescription.BorderStyle = BorderStyle.None;
            rtbDescription.Dock = DockStyle.Fill;
            rtbDescription.Font = new Font("Segoe UI", 9.5F);
            rtbDescription.Location = new Point(1, 1);
            rtbDescription.Name = "rtbDescription";
            rtbDescription.Size = new Size(412, 53);
            rtbDescription.TabIndex = 4;
            rtbDescription.Text = "";
            // 
            // tlpActions
            // 
            tlpActions.ColumnCount = 2;
            tlpActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpActions.Controls.Add(btnClear, 0, 0);
            tlpActions.Controls.Add(btnAdd, 1, 0);
            tlpActions.Dock = DockStyle.Fill;
            tlpActions.Location = new Point(0, 305);
            tlpActions.Margin = new Padding(0, 10, 0, 0);
            tlpActions.Name = "tlpActions";
            tlpActions.RowCount = 1;
            tlpActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpActions.Size = new Size(414, 38);
            tlpActions.TabIndex = 6;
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
            btnClear.Size = new Size(159, 38);
            btnClear.TabIndex = 5;
            btnClear.Text = "Xóa trắng";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(5, 150, 105);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Dock = DockStyle.Fill;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatAppearance.MouseDownBackColor = Color.FromArgb(6, 95, 70);
            btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 120, 87);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(171, 0);
            btnAdd.Margin = new Padding(6, 0, 0, 0);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(243, 38);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Thêm món";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // AddDishForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(480, 470);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AddDishForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thêm món ăn mới";
            tlpRoot.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlCardBorder.ResumeLayout(false);
            pnlCard.ResumeLayout(false);
            tlpForm.ResumeLayout(false);
            tlpForm.PerformLayout();
            pnlDescBorder.ResumeLayout(false);
            tlpActions.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
