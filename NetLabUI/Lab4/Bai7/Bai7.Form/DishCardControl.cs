using System;
using System.Windows.Forms;

namespace NetLabUI.Lab4.Bai7
{
    public partial class DishCardControl : UserControl
    {
        public DishCardControl()
        {
            InitializeComponent();
        }

        private void btnDeleteDish_Click(object? sender, EventArgs e)
        {
            // TODO: Gửi yêu cầu DELETE /api/v1/monan/{id} (hoặc phát sự kiện cho HomNayAnGiForm xử lý xóa món ăn)
        }
    }
}
