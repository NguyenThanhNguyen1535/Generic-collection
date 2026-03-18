using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai14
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
            Console.WriteLine("Nhập id sinh viên muốn xóa");
            int id = int.Parse(Console.ReadLine());
            for(int i = 0; i < l.Count; i++)
            {
                if (l[i].Id == id)
                {
                    l.RemoveAt(i);
                    i--;
                   
                }
            }
            Console.WriteLine("List sau khi xóa ");
            foreach(Student s in l)
            {
                Console.WriteLine("Id : " + s.Id + " Name : " + s.Name);

            }
            
        }
    }
}
