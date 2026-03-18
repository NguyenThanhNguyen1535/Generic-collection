using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Bai1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Name : Nguyễn Thành Nguyên \nLớp : 24T3 \nMã sinh viên : 2415053122331");
            List<int> l = new List<int>(5);
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Nhập số thứ {0}", i+1);
                int a = Convert.ToInt32(Console.ReadLine());
                l.Add(a);
            }
            Console.WriteLine("Danh sách mảng: ");
            foreach (int x in l)
            {
                Console.Write(x + " ");
            }


        }
    }
}
