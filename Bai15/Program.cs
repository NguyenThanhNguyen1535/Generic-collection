using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Name : Nguyễn Thành Nguyên\nLớp : 24T3\nMã sinh viên : 2415053122331");
            Dictionary<string, string> dict = new Dictionary<string, string>();

            Console.WriteLine("Nhập số lượng từ cần thêm vào từ điển:");
            int n = int.Parse(Console.ReadLine());
            for (int i = 1; i <= n; i++)
            {
                Console.Write($"Nhập từ tiếng Anh thứ {i}: ");
                string eng = Console.ReadLine();
                Console.Write($"Nhập nghĩa tiếng Việt của '{eng}': ");
                string viet = Console.ReadLine();
                dict[eng] = viet; 
            }
            Console.WriteLine("\nTra từ tiếng Anh (nhập 'exit' để thoát):");
            while (true)
            {
                Console.Write("Nhập từ: ");
                string search = Console.ReadLine();
                if (search.ToLower() == "exit")
                    break;

                if (dict.ContainsKey(search))
                {
                    Console.WriteLine($"Nghĩa của '{search}' là: {dict[search]}");
                }
                else
                {
                    Console.WriteLine($"Không tìm thấy từ '{search}' trong từ điển.");
                }
            }
            Console.WriteLine("Kết thúc chương trình.");
        }
    }
}
