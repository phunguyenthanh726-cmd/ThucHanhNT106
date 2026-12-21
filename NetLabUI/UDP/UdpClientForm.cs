using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace NetLabUI.UDP
{
    public partial class UdpClientForm : Form
    {
        UdpClient? udpClient;
        bool isListening = false;
        public UdpClientForm()
        {
            InitializeComponent();
        }
        private async Task ReceiveData()
        {
            while(udpClient!=null && isListening == true)
            {
                UdpReceiveResult result = await udpClient.ReceiveAsync();
                byte[] data = result.Buffer;
                string msg= Encoding.UTF8.GetString(data);
                IPEndPoint serverIP = result.RemoteEndPoint;
                rtbLog.AppendText($"[{serverIP}]: {msg}");
            }
        }
        private async void btnSend_Click(object? sender, EventArgs e)
        {
            if (udpClient == null) return;
            string ip = txtIp.Text.Trim();
            int port =int.Parse( txtPort.Text.Trim());
            string msg= txtMessage.Text.Trim();
            byte[] data= Encoding.UTF8.GetBytes(msg);
            await udpClient.SendAsync(data, data.Length, ip, port);
        }

        private async void UdpClientForm_Load(object sender, EventArgs e)
        {
            isListening = true;
            udpClient= new UdpClient(0);
            await ReceiveData();
        }
    }
}
