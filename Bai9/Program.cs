using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Name : Nguyễn Thành Nguyên\nLớp : 24T3\nMã sinh viên : 2415053122331");
            List<int> l = new List<int>();
            Console.WriteLine("Nhập số lượng phần tử");
            int a = int.Parse(Console.ReadLine());
            for (int i = 0; i < a; i++)
            {
                Console.WriteLine("Nhập phần tử thứ:" + i);
                int b = int.Parse(Console.ReadLine());
                if(l.Contains(b))
                {
                    Console.WriteLine("Phần tử đã tồn tại, vui lòng nhập lại");
                    i--;
                   
                }
                else
                {
                    l.Add(b);
                }   
            }
            
            Console.WriteLine("Danh sách phần tử không trùng : ");
            foreach (int j in l)
            {
                Console.WriteLine(j);
            }
        }
    }
}
