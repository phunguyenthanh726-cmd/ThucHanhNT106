using System;
using System.Net;

class Program
{
    static void Main()
    {
        // Bước 1: Lấy tên máy hiện tại
        string tenMay = Dns.GetHostName();

        // Bước 2: Tra cứu thông tin máy
        IPHostEntry may = Dns.GetHostEntry(tenMay);

        // Bước 3: In tên máy
        Console.WriteLine("Tên máy: " + may.HostName);

        // Bước 4: In từng địa chỉ IP
        foreach (IPAddress ip in may.AddressList)
        {
            Console.WriteLine("IP: " + ip.ToString());
        }
    }
}