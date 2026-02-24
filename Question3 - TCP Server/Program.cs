using System;
using System.Net;
using System.Net.Sockets;
using System.IO;

class TcpServerApp
{
    static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Loopback, 5000);
        server.Start();

        Console.WriteLine("Server dang lang nghe...");

        TcpClient client = server.AcceptTcpClient();

        using (StreamReader reader = new StreamReader(client.GetStream()))
        using (StreamWriter writer = new StreamWriter(client.GetStream()))
        {
            writer.AutoFlush = true;

            string request = reader.ReadLine();
            Console.WriteLine("Server nhan: " + request);

            writer.WriteLine("Server phan hoi");
        }

        client.Close();
        server.Stop();
    }
}