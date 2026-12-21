using System;
using System.Windows.Forms;

namespace NetLabUI.Lab4.Bai7
{
    public partial class AddDishForm : Form
    {
        public AddDishForm()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            // TODO: Kiểm tra dữ liệu món ăn và gửi POST /api/v1/monan/add kèm JWT Bearer token bằng HttpClient
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            // TODO: Xóa trắng các trường nhập liệu món ăn
        }
    }
}
