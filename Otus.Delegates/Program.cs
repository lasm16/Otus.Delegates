namespace Otus.Delegates
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var items = new List<MyItem>
            {
                new() { Name = "Item1", Value = 10 },
                new() { Name = "Item2", Value = 20 },
                new() { Name = "Item3", Value = 15 }
            };

            var maxItem = items.GetMax(item => item.Value);

            Console.WriteLine($"Максимальный элемент: {maxItem!.Name} со значением {maxItem.Value}");

            var walker = new DirectoryWalker();

            walker.FileFound += (sender, args) =>
            {
                Console.WriteLine($"Файл найден: {args.FileName}");

                // останавливаем поиск при нахождении файла с определенным именем
                if (args.FileName.EndsWith("stop.txt"))
                {
                    Console.WriteLine("Обнаружен файл stop.txt. Остановка поиска.");
                    args.Cancel = true;
                }
            };

            Console.WriteLine("Начинаем обход каталогов...");

            var startPath = @"D:\"; 

            walker.Walk(startPath);

            Console.WriteLine("Обход завершен.");
        }
    }
}
