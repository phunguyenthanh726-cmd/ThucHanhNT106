using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NetLabUI.Lab4.Bai7
{
    partial class DishCardControl
    {
        private IContainer components = null;

        private Panel pnlBorder = null!;
        private Panel pnlCard = null!;
        private TableLayoutPanel tlpCard = null!;
        public PictureBox picDish = null!;
        private TableLayoutPanel tlpInfo = null!;
        public Label lblDishName = null!;
        private TableLayoutPanel tlpMeta = null!;
        private Label lblPriceCaption = null!;
        public Label lblPrice = null!;
        private Label lblAddressCaption = null!;
        public Label lblAddress = null!;
        private Label lblContributorCaption = null!;
        public Label lblContributor = null!;
        private Panel pnlRightAction = null!;
        public Button btnDeleteDish = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlBorder = new Panel();
            pnlCard = new Panel();
            tlpCard = new TableLayoutPanel();
            picDish = new PictureBox();
            tlpInfo = new TableLayoutPanel();
            lblDishName = new Label();
            tlpMeta = new TableLayoutPanel();
            lblPriceCaption = new Label();
            lblPrice = new Label();
            lblAddressCaption = new Label();
            lblAddress = new Label();
            lblContributorCaption = new Label();
            lblContributor = new Label();
            pnlRightAction = new Panel();
            btnDeleteDish = new Button();
            pnlBorder.SuspendLayout();
            pnlCard.SuspendLayout();
            tlpCard.SuspendLayout();
            ((ISupportInitialize)picDish).BeginInit();
            tlpInfo.SuspendLayout();
            tlpMeta.SuspendLayout();
            pnlRightAction.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBorder
            // 
            pnlBorder.BackColor = Color.FromArgb(226, 232, 240);
            pnlBorder.Controls.Add(pnlCard);
            pnlBorder.Dock = DockStyle.Fill;
            pnlBorder.Location = new Point(0, 0);
            pnlBorder.Name = "pnlBorder";
            pnlBorder.Padding = new Padding(1);
            pnlBorder.Size = new Size(880, 124);
            pnlBorder.TabIndex = 0;
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(tlpCard);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(1, 1);
            pnlCard.Name = "pnlCard";
            pnlCard.Padding = new Padding(10);
            pnlCard.Size = new Size(878, 122);
            pnlCard.TabIndex = 0;
            // 
            // tlpCard
            // 
            tlpCard.ColumnCount = 3;
            tlpCard.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
            tlpCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCard.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            tlpCard.Controls.Add(picDish, 0, 0);
            tlpCard.Controls.Add(tlpInfo, 1, 0);
            tlpCard.Controls.Add(pnlRightAction, 2, 0);
            tlpCard.Dock = DockStyle.Fill;
            tlpCard.Location = new Point(10, 10);
            tlpCard.Margin = new Padding(0);
            tlpCard.Name = "tlpCard";
            tlpCard.RowCount = 1;
            tlpCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCard.Size = new Size(858, 102);
            tlpCard.TabIndex = 0;
            // 
            // picDish
            // 
            picDish.BackColor = Color.FromArgb(241, 245, 249);
            picDish.Dock = DockStyle.Fill;
            picDish.Location = new Point(0, 0);
            picDish.Margin = new Padding(0, 0, 12, 0);
            picDish.Name = "picDish";
            picDish.Size = new Size(116, 102);
            picDish.SizeMode = PictureBoxSizeMode.Zoom;
            picDish.TabIndex = 0;
            picDish.TabStop = false;
            // 
            // tlpInfo
            // 
            tlpInfo.ColumnCount = 1;
            tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpInfo.Controls.Add(lblDishName, 0, 0);
            tlpInfo.Controls.Add(tlpMeta, 0, 1);
            tlpInfo.Dock = DockStyle.Fill;
            tlpInfo.Location = new Point(128, 0);
            tlpInfo.Margin = new Padding(0);
            tlpInfo.Name = "tlpInfo";
            tlpInfo.RowCount = 2;
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpInfo.Size = new Size(642, 102);
            tlpInfo.TabIndex = 1;
            // 
            // lblDishName
            // 
            lblDishName.Anchor = AnchorStyles.Left;
            lblDishName.AutoSize = true;
            lblDishName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDishName.ForeColor = Color.FromArgb(234, 88, 12);
            lblDishName.Location = new Point(3, 1);
            lblDishName.Name = "lblDishName";
            lblDishName.Size = new Size(122, 28);
            lblDishName.TabIndex = 0;
            lblDishName.Text = "Tên món ăn";
            // 
            // tlpMeta
            // 
            tlpMeta.ColumnCount = 2;
            tlpMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
            tlpMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMeta.Controls.Add(lblPriceCaption, 0, 0);
            tlpMeta.Controls.Add(lblPrice, 1, 0);
            tlpMeta.Controls.Add(lblAddressCaption, 0, 1);
            tlpMeta.Controls.Add(lblAddress, 1, 1);
            tlpMeta.Controls.Add(lblContributorCaption, 0, 2);
            tlpMeta.Controls.Add(lblContributor, 1, 2);
            tlpMeta.Dock = DockStyle.Fill;
            tlpMeta.Location = new Point(0, 30);
            tlpMeta.Margin = new Padding(0);
            tlpMeta.Name = "tlpMeta";
            tlpMeta.RowCount = 3;
            tlpMeta.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tlpMeta.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tlpMeta.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
            tlpMeta.Size = new Size(642, 72);
            tlpMeta.TabIndex = 1;
            // 
            // lblPriceCaption
            // 
            lblPriceCaption.Anchor = AnchorStyles.Left;
            lblPriceCaption.AutoSize = true;
            lblPriceCaption.Font = new Font("Segoe UI Semibold", 8.75F);
            lblPriceCaption.ForeColor = Color.FromArgb(100, 116, 139);
            lblPriceCaption.Location = new Point(3, 1);
            lblPriceCaption.Name = "lblPriceCaption";
            lblPriceCaption.Size = new Size(35, 20);
            lblPriceCaption.TabIndex = 0;
            lblPriceCaption.Text = "Giá:";
            // 
            // lblPrice
            // 
            lblPrice.Anchor = AnchorStyles.Left;
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPrice.ForeColor = Color.FromArgb(15, 23, 42);
            lblPrice.Location = new Point(87, 1);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(96, 21);
            lblPrice.TabIndex = 1;
            lblPrice.Text = "45,000 VNĐ";
            // 
            // lblAddressCaption
            // 
            lblAddressCaption.Anchor = AnchorStyles.Left;
            lblAddressCaption.AutoSize = true;
            lblAddressCaption.Font = new Font("Segoe UI Semibold", 8.75F);
            lblAddressCaption.ForeColor = Color.FromArgb(100, 116, 139);
            lblAddressCaption.Location = new Point(3, 24);
            lblAddressCaption.Name = "lblAddressCaption";
            lblAddressCaption.Size = new Size(60, 20);
            lblAddressCaption.TabIndex = 2;
            lblAddressCaption.Text = "Địa chỉ:";
            // 
            // lblAddress
            // 
            lblAddress.Anchor = AnchorStyles.Left;
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 9F);
            lblAddress.ForeColor = Color.FromArgb(71, 85, 105);
            lblAddress.Location = new Point(87, 24);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(112, 20);
            lblAddress.TabIndex = 3;
            lblAddress.Text = "Địa chỉ quán ăn";
            // 
            // lblContributorCaption
            // 
            lblContributorCaption.Anchor = AnchorStyles.Left;
            lblContributorCaption.AutoSize = true;
            lblContributorCaption.Font = new Font("Segoe UI Semibold", 8.75F);
            lblContributorCaption.ForeColor = Color.FromArgb(100, 116, 139);
            lblContributorCaption.Location = new Point(3, 46);
            lblContributorCaption.Name = "lblContributorCaption";
            lblContributorCaption.Size = new Size(51, 26);
            lblContributorCaption.TabIndex = 4;
            lblContributorCaption.Text = "Đóng góp:";
            // 
            // lblContributor
            // 
            lblContributor.Anchor = AnchorStyles.Left;
            lblContributor.AutoSize = true;
            lblContributor.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblContributor.ForeColor = Color.FromArgb(5, 150, 105);
            lblContributor.Location = new Point(87, 49);
            lblContributor.Name = "lblContributor";
            lblContributor.Size = new Size(112, 20);
            lblContributor.TabIndex = 5;
            lblContributor.Text = "nguoidonggop";
            // 
            // pnlRightAction
            // 
            pnlRightAction.Controls.Add(btnDeleteDish);
            pnlRightAction.Dock = DockStyle.Fill;
            pnlRightAction.Location = new Point(770, 0);
            pnlRightAction.Margin = new Padding(0);
            pnlRightAction.Name = "pnlRightAction";
            pnlRightAction.Size = new Size(88, 102);
            pnlRightAction.TabIndex = 2;
            // 
            // btnDeleteDish
            // 
            btnDeleteDish.Anchor = AnchorStyles.Right;
            btnDeleteDish.BackColor = Color.FromArgb(255, 241, 242);
            btnDeleteDish.Cursor = Cursors.Hand;
            btnDeleteDish.FlatAppearance.BorderColor = Color.FromArgb(254, 205, 211);
            btnDeleteDish.FlatAppearance.MouseDownBackColor = Color.FromArgb(254, 205, 211);
            btnDeleteDish.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 228, 230);
            btnDeleteDish.FlatStyle = FlatStyle.Flat;
            btnDeleteDish.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
            btnDeleteDish.ForeColor = Color.FromArgb(225, 29, 72);
            btnDeleteDish.Location = new Point(0, 3);
            btnDeleteDish.Name = "btnDeleteDish";
            btnDeleteDish.Size = new Size(88, 96);
            btnDeleteDish.TabIndex = 0;
            btnDeleteDish.Text = "Xóa";
            btnDeleteDish.UseVisualStyleBackColor = false;
            btnDeleteDish.Click += btnDeleteDish_Click;
            // 
            // DishCardControl
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(pnlBorder);
            Font = new Font("Segoe UI", 9.5F);
            Margin = new Padding(0, 0, 0, 8);
            Name = "DishCardControl";
            Size = new Size(880, 124);
            pnlBorder.ResumeLayout(false);
            pnlCard.ResumeLayout(false);
            tlpCard.ResumeLayout(false);
            ((ISupportInitialize)picDish).EndInit();
            tlpInfo.ResumeLayout(false);
            tlpInfo.PerformLayout();
            tlpMeta.ResumeLayout(false);
            tlpMeta.PerformLayout();
            pnlRightAction.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
