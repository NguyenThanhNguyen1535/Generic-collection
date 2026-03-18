using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Name : Nguyễn Thành Nguyên\nLớp:24t3\nMã sinh viên: 2415053122331");
            Console.Write("Nhập một chuỗi: ");
            string input = Console.ReadLine();
            Dictionary<char, int> charCount = new Dictionary<char, int>();
            foreach (char c in input)
            {
                if (charCount.ContainsKey(c))
                {
                    charCount[c]++; 
                }
                else
                {
                    charCount[c] = 1; 
                }
            }
            Console.WriteLine("\nSố lần xuất hiện của mỗi ký tự:");
            foreach (var kvp in charCount)
            {
                Console.WriteLine($"{kvp.Key} : {kvp.Value}");
            }
        }
    }
}
