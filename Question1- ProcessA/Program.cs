using System;
using System.Threading;

namespace ProcessA
{
    class Program
    {
        static void Main(string[] args)
        {
            // Du lieu bi mat cua Process A
            string secretData = "Day la du lieu bi mat cua A";
            Console.WriteLine("Process A: Dang chay voi Process ID: " + System.Diagnostics.Process.GetCurrentProcess().Id);
            Console.WriteLine("Process A: Gia tri bi mat la: " + secretData);

            // Giu chuong trinh chay de Process B co the chay song song
            Console.WriteLine("Process A: Nhan Enter de ket thuc...");
            Console.ReadLine();
        }
    }
}