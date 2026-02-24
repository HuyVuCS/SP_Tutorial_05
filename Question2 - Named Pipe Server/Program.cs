using System;
using System.IO;
using System.IO.Pipes;

class PipeServer
{
    static void Main()
    {
        // Tạo server pipe chờ client kết nối
        using (NamedPipeServerStream server =
            new NamedPipeServerStream("mypipe", PipeDirection.InOut))
        {
            Console.WriteLine("Server dang cho ket noi...");
            server.WaitForConnection();

            using (StreamReader reader = new StreamReader(server))
            using (StreamWriter writer = new StreamWriter(server))
            {
                writer.AutoFlush = true;

                // Đọc dữ liệu từ client
                string tinNhan = reader.ReadLine();
                Console.WriteLine("Server nhan: " + tinNhan);

                // Gửi phản hồi
                writer.WriteLine("Server da nhan tin");
            }
        }
    }
}