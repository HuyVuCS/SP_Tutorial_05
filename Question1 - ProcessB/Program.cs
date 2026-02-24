using System;

namespace ProcessB
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Process B: Dang chay voi Process ID: " + System.Diagnostics.Process.GetCurrentProcess().Id);
            
            Console.WriteLine("Process B: Khong the truy cap bien 'secretData' cua Process A.");
            Console.WriteLine("Process B: Bo nho cua hai tien trinh la doc lap hoan toan.");
            
            Console.ReadLine();
        }
    }
}