using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai7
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
            for(int i = 0; i < a; i++)
            {
                Console.WriteLine("Nhập phần tử thứ:"+i);
                int b=int.Parse(Console.ReadLine());    
                l.Add(b);
            }
            l.Sort();
            Console.WriteLine("Mảng sau khi sắp xếp ");
            foreach (int j in l)
            {
                Console.WriteLine(j);
            }    

                
        }
    }
}
