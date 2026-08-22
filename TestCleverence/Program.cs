using System.Text;

namespace TestCleverence
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Запустите тесты через Test Explorer");
            Console.ReadKey();
            
            //Первичные тесты
            Console.WriteLine("Тест 1");
            string original = "aaabbcccdde";
            string compressed = Task1.Compress(original);
            string decompressed = Task1.Decompress(compressed);

            Console.WriteLine($"Оригинал: {original}");
            Console.WriteLine($"Компрессия: {compressed}");
            Console.WriteLine($"Декомпрессия: {decompressed}");
            Console.WriteLine();

            Console.WriteLine("Тест 2");
            List<Task> tasks = new List<Task>();
            for (int i = 0; i < 10; i++)
            {
                int readerId = i;
                tasks.Add(Task.Run(() =>
                {
                    for (int j = 0; j < 3; j++)
                    {
                        int value = Task2.GetCount();
                        Console.WriteLine($"Читатель {readerId} прочитал: {value}");
                        Thread.Sleep(5);
                    }
                }));
            }

            for (int i = 0; i < 3; i++)
            {
                int writerId = i;
                tasks.Add(Task.Run(() =>
                {
                    for (int j = 0; j < 2; j++)
                    {
                        Task2.AddToCount(writerId + 1);
                        Thread.Sleep(10);
                    }
                }));
            }

            Task.WaitAll(tasks.ToArray());
            Console.WriteLine($"Финальное значение count: {Task2.GetCount()}");
            Console.WriteLine();

            Console.WriteLine("Тест 3");
            string testLog = @"10.03.2025 15:14:49.523 INFORMATION Версия программы: '3.4.0.48729'
2025-03-10 15:14:51.5882| INFO|11|MobileComputer.GetDeviceId| Код устройства: '@MINDEO-M40-D-410244015546'
Invalid log entry here
2025-03-10 15:14:51.5882| WARNING|5|SomeMethod| Предупреждение";

            File.WriteAllText("input.log", testLog);

            // Обрабатываем
            Task3.ProcessLogFile("input.log", "output.txt", "problems.txt");

            Console.WriteLine($"- output.txt: {File.ReadAllText("output.txt")}");
            Console.WriteLine($"- problems.txt: {File.ReadAllText("problems.txt")}");
        }
    }
}
