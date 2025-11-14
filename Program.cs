using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitap_tuan5_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<int> queue = new Queue<int>();
            int choice;

            do
            {
                Console.WriteLine("\n===== MENU QUEUE =====");
                Console.WriteLine("1. Thêm phần tử");
                Console.WriteLine("2. Xóa phần tử đầu");
                Console.WriteLine("3. Xem phần tử đầu");
                Console.WriteLine("4. Kiểm tra queue rỗng");
                Console.WriteLine("5. Duyệt queue");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Nhập số cần thêm: ");
                        int x = int.Parse(Console.ReadLine());
                        queue.Enqueue(x);
                        break;

                    case 2:
                        if (queue.Count > 0)
                            Console.WriteLine("Đã xóa: " + queue.Dequeue());
                        else
                            Console.WriteLine("Queue rỗng!");
                        break;

                    case 3:
                        if (queue.Count > 0)
                            Console.WriteLine("Phần tử đầu: " + queue.Peek());
                        else
                            Console.WriteLine("Queue rỗng!");
                        break;

                    case 4:
                        Console.WriteLine(queue.Count == 0 ? "Queue rỗng" : "Queue KHÔNG rỗng");
                        break;

                    case 5:
                        Console.WriteLine("Các phần tử trong queue:");
                        foreach (int i in queue)
                            Console.Write(i + " ");
                        break;
                }

            } while (choice != 0);
        }
    }
}
