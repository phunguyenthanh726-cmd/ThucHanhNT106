using System;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
namespace NetLabUI.TCP
{
    public partial class TcpClientForm : Form
    {
        TcpClient? tcpClient;
        NetworkStream? netStream;
        bool isListening = false;
        public TcpClientForm()
        {
            InitializeComponent();
        }

        private async void btnConnect_Click(object? sender, EventArgs e)
        {
            // TODO: Connect to TCP Server
            int port = int.Parse(txtPort.Text.Trim());
            string ip = txtIp.Text.Trim();
            tcpClient = new TcpClient();
            rtbLog.Text = $"Đang kết nối với [Server:{ip}:{port}]\n";
            await tcpClient.ConnectAsync(ip, port);
            rtbLog.AppendText($"Đã kết nối thành công với [Server:{ip}:{port}]\n");
            btnConnect.Enabled = false;
            netStream = tcpClient.GetStream();
            isListening = true;
            await DataReceiver();
        }

        private void btnDisconnect_Click(object? sender, EventArgs e)
        {
            // TODO: Disconnect from TCP Server
        }

        private async void btnSend_Click(object? sender, EventArgs e)
        {
            // TODO: Send message to TCP Server
            StreamWriter sw = new StreamWriter(netStream) { AutoFlush=true};
            string msg = txtMessage.Text.Trim();
            await sw.WriteLineAsync(msg);
        }
        private async Task DataReceiver()
        {
            StreamReader sr = new StreamReader(netStream);
            while(tcpClient!=null && isListening == true)
            {
                string msg = await  sr.ReadLineAsync();
                rtbLog.AppendText($"[{tcpClient.Client.RemoteEndPoint}]:{msg}\n");
            }
        }
    }
}
