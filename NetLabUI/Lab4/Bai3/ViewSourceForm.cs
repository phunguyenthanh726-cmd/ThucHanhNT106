using System;
using System.Windows.Forms;

namespace NetLabUI.Lab4.Bai3
{
    public partial class ViewSourceForm : Form
    {
        public ViewSourceForm()
        {
            InitializeComponent();
        }

        private void btnCopySource_Click(object? sender, EventArgs e)
        {
            // TODO: Sao chép toàn bộ mã nguồn HTML trong rtbSource vào Clipboard
        }

        private void btnSaveSource_Click(object? sender, EventArgs e)
        {
            // TODO: Mở SaveFileDialog và lưu nội dung rtbSource ra file .html
        }
    }
}
