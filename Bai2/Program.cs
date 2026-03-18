using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai2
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

            for (int i = 1; i <=n; i++)
            {
                Console.WriteLine("Nhập phần tử thứ "+i);
                int a= int.Parse(Console.ReadLine());
                l.Add(a);
            }
            int sum = l.Sum();  
            Console.WriteLine("Tổng các phần tử trong danh sách là:{0}", sum);
        }
    }
}
