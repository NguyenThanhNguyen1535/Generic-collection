using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai18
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
                Console.WriteLine("Nhập tên sinh viên thứ " + i);
                sv.Name = Console.ReadLine();
                Console.WriteLine("Nhập điểm sinh viên thứ " + i);
                sv.Score = double.Parse(Console.ReadLine());
                l.Add(sv);

            }
            double max = -1;
            foreach (Student sv in l)
            {
                if (sv.Score > max)
                    max = sv.Score;
            }
            Console.WriteLine("Sinh viên có điểm cao nhất là : ");
            foreach (Student sv in l)
            {
                if (sv.Score == max)
                    Console.WriteLine(sv.Name +" và có điểm : "+sv.Score );

            }
        }
    }
}
