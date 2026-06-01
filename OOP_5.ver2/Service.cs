using System;
using System.IO;

namespace Lab5_Version1
{
    public class Service
    {
        public string FilePath { get; set; } = "protocol.txt";

        // Метод, який одночасно виводить на консоль і пише у файл
        public void PrintAndLog(string data)
        {
            Console.WriteLine(data);
            WriteToFile(data);
        }

        public void WriteToFile(string data)
        {
            try
            {
                // Дозаписуємо в кінець файлу
                using (StreamWriter sw = new StreamWriter(FilePath, true))
                {
                    sw.WriteLine($"{DateTime.Now:HH:mm:ss} | {data}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка запису у файл: {ex.Message}");
            }
        }

        public string ReadFromConsole(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }
    }
}