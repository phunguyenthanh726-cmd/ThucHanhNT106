using System;
using System.Windows.Forms;

namespace NetLabUI.HTTP
{
    public partial class HttpClientLabForm : Form
    {
        public HttpClientLabForm()
        {
            InitializeComponent();
        }

        private void btnSend_Click(object? sender, EventArgs e)
        {
            // TODO: Thực hiện gửi HTTP Request bằng HttpClient và hiển thị Response
        }

        private void btnDownloadFile_Click(object? sender, EventArgs e)
        {
            // TODO: Dùng HttpClient tải nội dung từ URL và lưu xuống file cục bộ
        }

        private void btnBrowseSave_Click(object? sender, EventArgs e)
        {
            // TODO: Mở SaveFileDialog để chọn đường dẫn lưu file tải về
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            // TODO: Xóa dữ liệu phản hồi cũ (body, headers, cookies, trạng thái)
        }
    }
}
