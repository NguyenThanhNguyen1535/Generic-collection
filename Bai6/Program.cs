using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                Console.OutputEncoding = Encoding.UTF8;
                Console.WriteLine("Name : Nguyễn Thành Nguyên\nLớp:24t3\nMã sinh viên: 2415053122331");
                List<string> l = new List<string>();
                Console.WriteLine("Nhập số lượng sinh viên:");
                int n = int.Parse(Console.ReadLine());

                for (int i = 1; i <= n; i++)
                {
                    Console.WriteLine("Nhập sinh viên thứ: " + i);
                    string a = Console.ReadLine();
                    l.Add(a);
                }
                Console.WriteLine("Nhập tên bạn muốn tìm:");
                //string b = Console.ReadLine();
                string b = "Ngọc";
                if(l.Contains("Ngọc"))
                {
                    Console.WriteLine("Có tên bạn cần tìm");
                }
                else
                {
                    Console.WriteLine("Không có tên bạn cần tìm");
                }
            }
        }
    }

}
  
