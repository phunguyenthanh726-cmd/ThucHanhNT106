using System;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.Text;
namespace NetLabUI.UDP
{
    public partial class UdpServerForm : Form
    {
        //socket bind ở local để nghe 
        UdpClient? udpSever;
        // dùng để lưu lại Sender 
        IPEndPoint? clientIPEndPoint;
        bool isListening = false;
        public UdpServerForm()
        {
            InitializeComponent();
        }
        private async Task ReceiveMessage()
        {
            try
            {
                while (udpSever != null && isListening)
                {
                    UdpReceiveResult result = await udpSever.ReceiveAsync();
                    clientIPEndPoint = result.RemoteEndPoint;
                    byte[] data = result.Buffer;
                    string msg = Encoding.UTF8.GetString(data);
                    rtbLog.AppendText($"[{clientIPEndPoint}]:{msg}\n");
                }
            }
            catch (SocketException) { }
        }
        private async void btnStart_Click(object? sender, EventArgs e)
        {
            int port;
            int.TryParse(txtPort.Text, out port);
            IPEndPoint localIP = new IPEndPoint(IPAddress.Any, port);
            udpSever = new UdpClient(localIP);
            rtbLog.Text = $"Server đang lắng nghe tại cổng {port}...\n";
            isListening = true;
            await ReceiveMessage();
            btnStart.Enabled = false;
        }

        private void btnStop_Click(object? sender, EventArgs e)
        {
            // TODO: Stop listening UDP
            isListening = false;
            udpSever?.Close();
            btnStart.Enabled = true;
            rtbLog.AppendText("Server đã dừng");
        }

        private async void btnSend_Click(object? sender, EventArgs e)
        {
            if (udpSever == null || clientIPEndPoint == null) return;
            string msg = txtMessage.Text.Trim();
            byte[] data= Encoding.UTF8.GetBytes(msg);
            await udpSever.SendAsync(data, data.Length, clientIPEndPoint);
            rtbLog.AppendText($"[Server]: {msg}\n");
            txtMessage.Clear();
        }
    }
}
