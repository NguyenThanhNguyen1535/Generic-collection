using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Name : Nguyễn Thành Nguyên\nLớp:24t3\nMã sinh viên: 2415053122331");
            List<Student> l = new List<Student>();
            int a;
            Console.WriteLine("Nhập số lượng sinh viên");
            a = int.Parse(Console.ReadLine());
            for (int i = 1; i <= a; i++)
            {
                Student sv = new Student();
                Console.WriteLine("Nhập id sinh viên thứ " + i);
                sv.Id = int.Parse(Console.ReadLine());
                Console.WriteLine("Nhập tên sinh viên thứ " + i);
                sv.Name = Console.ReadLine();
                l.Add(sv);

            }
            Console.WriteLine("Nhập tên sinh viên muốn tìm");
            string ten = Console.ReadLine();
            bool check = false;
            foreach (Student s in l) {
                if (s.Name.Equals(ten, StringComparison.OrdinalIgnoreCase))
                {
                    check = true;
                }
            }
            if(check == true)
            {
                Console.WriteLine("Có sinh viên {0} trong danh sách", ten);
            }
            if (!check)
            {
                Console.WriteLine("Không tìm thấy sinh viên");
            }    
        }
    }
}
