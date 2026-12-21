using System;
using System.Windows.Forms;
using NetLabUI.HTTP;
using NetLabUI.Lab4.Bai3;
using NetLabUI.Lab4.Bai7;
using NetLabUI.TCP;
using NetLabUI.UDP;

namespace NetLabUI
{
    public partial class LauncherForm : Form
    {
        public LauncherForm()
        {
            InitializeComponent();
        }

        private void btnTcpServer_Click(object? sender, EventArgs e) => new TcpServerForm().Show();

        private void btnTcpClient_Click(object? sender, EventArgs e) => new TcpClientForm().Show();

        private void btnUdpServer_Click(object? sender, EventArgs e) => new UdpServerForm().Show();

        private void btnUdpClient_Click(object? sender, EventArgs e) => new UdpClientForm().Show();

        private void btnHttpClient_Click(object? sender, EventArgs e) => new HttpClientLabForm().Show();

        private void btnHttpServer_Click(object? sender, EventArgs e) => new HttpServerLabForm().Show();

        private void btnLab4Bai3_Click(object? sender, EventArgs e) => new WebBrowserLabForm().Show();

        private void btnLab4Bai7_Click(object? sender, EventArgs e) => new HomNayAnGiForm().Show();
    }
}
