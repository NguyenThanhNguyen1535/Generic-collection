using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Name : Nguyễn Thành Nguyên\nLớp:24t3\nMã sinh viên: 2415053122331");
            List<int> numbers = new List<int>();
            Console.Write("Nhập số lượng phần tử: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nhập phần tử thứ {i + 1}: ");
                int num = int.Parse(Console.ReadLine());
                numbers.Add(num);
            }
            Dictionary<int, int> count = new Dictionary<int, int>();

            foreach (int num in numbers)
            {
                if (count.ContainsKey(num))
                    count[num]++;
                else
                    count[num] = 1;
            }
            int maxCount = 0;
            int mostFrequent = numbers[0];

            foreach (var kvp in count)
            {
                if (kvp.Value > maxCount)
                {
                    maxCount = kvp.Value;
                    mostFrequent = kvp.Key;
                }
            }
             Console.WriteLine($"\nSố xuất hiện nhiều nhất: {mostFrequent} (xuất hiện {maxCount} lần)");
        }
    }
}
