using System;
using System.IO;
using System.IO.Pipes;

class PipeClient
{
    static void Main()
    {
        using (NamedPipeClientStream client =
            new NamedPipeClientStream(".", "mypipe", PipeDirection.InOut))
        {
            client.Connect();

            using (StreamReader reader = new StreamReader(client))
            using (StreamWriter writer = new StreamWriter(client))
            {
                writer.AutoFlush = true;

                // Gửi thông điệp đến server
                writer.WriteLine("Xin chao tu Client");

                string phanHoi = reader.ReadLine();
                Console.WriteLine("Client nhan: " + phanHoi);
            }
        }
    }
}