using System;
using System.Windows.Forms;

namespace NetLabUI.Lab4.Bai7
{
    public partial class RandomDishDialog : Form
    {
        public RandomDishDialog()
        {
            InitializeComponent();
        }

        private void btnPickAgain_Click(object? sender, EventArgs e)
        {
            // TODO: Chọn ngẫu nhiên một món ăn khác trong danh sách hiện tại và cập nhật lại thông tin trên dialog
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            // TODO: Đóng hộp thoại gợi ý món ăn
        }
    }
}
