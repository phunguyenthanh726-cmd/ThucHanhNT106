using System;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
namespace NetLabUI.TCP
{
    public partial class TcpServerForm : Form
    {
        TcpListener? tcpServerListener;
        TcpClient? tcpServer;
        NetworkStream? netStream;
        bool? isListening = false;
        public TcpServerForm()
        {
            InitializeComponent();
        }

        private async void btnStart_Click(object? sender, EventArgs e)
        {
            // TODO: Start TCP Server
            int port = int.Parse(txtPort.Text.Trim());
            tcpServerListener = new TcpListener(IPAddress.Any,port);
            tcpServerListener.Start();
            btnStart.Enabled = false;
            rtbLog.Text = $"Server đang lắng nghe tại cổng:{port}\n";
            try 
            { 
                tcpServer = await tcpServerListener.AcceptTcpClientAsync(); 
                rtbLog.AppendText($"Đã kết nối thành công với [Client:{tcpServer.Client.RemoteEndPoint}]\n");
            }
            catch(SocketException ex)
            {

            }
            isListening = true;
            netStream = tcpServer.GetStream();
            await DataReceiver();
        }

        private void btnStop_Click(object? sender, EventArgs e)
        {
            // TODO: Stop TCP Server
            isListening = false;
            tcpServer?.Close();
        }

        private void btnSend_Click(object? sender, EventArgs e)
        {
            // TODO: Send message to TCP Client
            string msg = txtMessage.Text.Trim();
            StreamWriter sw = new StreamWriter(netStream) { AutoFlush = true };
            sw.WriteLineAsync(msg);

        }
        private async Task DataReceiver()
        {
            StreamReader sr = new StreamReader(netStream);
            while(tcpServer!=null && isListening == true)
            {
                string? msg = await sr.ReadLineAsync();
                rtbLog.AppendText($"[{tcpServer.Client.RemoteEndPoint}]:" +
                    $"{msg}\n");
                if (msg == null) break;
            }
        }
    }
}
