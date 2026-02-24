using System;
using System.Net.Sockets;
using System.IO;

class TcpClientApp
{
    static void Main()
    {
        TcpClient client = new TcpClient("127.0.0.1", 5000);

        using (StreamReader reader = new StreamReader(client.GetStream()))
        using (StreamWriter writer = new StreamWriter(client.GetStream()))
        {
            writer.AutoFlush = true;

            writer.WriteLine("Yeu cau tu Client");

            string response = reader.ReadLine();
            Console.WriteLine("Client nhan: " + response);
        }

        client.Close();
    }
}