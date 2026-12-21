using System;
using System.Windows.Forms;

namespace NetLabUI.HTTP
{
    public partial class HttpServerLabForm : Form
    {
        public HttpServerLabForm()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object? sender, EventArgs e)
        {
            // TODO: Khởi tạo và khởi động HttpListener theo Prefix URL và AuthenticationSchemes
        }

        private void btnStop_Click(object? sender, EventArgs e)
        {
            // TODO: Dừng HttpListener và giải phóng tài nguyên
        }

        private void btnBrowseFolder_Click(object? sender, EventArgs e)
        {
            // TODO: Mở FolderBrowserDialog để chọn thư mục Web Root phục vụ file tĩnh
        }

        private void btnClearLog_Click(object? sender, EventArgs e)
        {
            // TODO: Xóa danh sách request đến, bảng headers, payload và Server Console Log
        }

        private void dgvRequests_SelectionChanged(object? sender, EventArgs e)
        {
            // TODO: Hiển thị Request Headers và Body/Query tương ứng với request đang chọn
        }
    }
}
