using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Name : Nguyễn Thành Nguyên\nLớp:24t3\nMã sinh viên: 2415053122331");
            List<int> l = new List<int>();
            Console.WriteLine("Nhập số lượng phần tử :");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine("Nhập phần tử thứ " + i);
                int a = int.Parse(Console.ReadLine());
                l.Add(a);
            }
            int dem = 0;
            foreach (int x in l)
            {
                if (x % 2 == 0)
                    dem++;
            }
            Console.WriteLine("Số phần chẵn là :"+dem);

        }
    }
}
