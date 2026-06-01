using Lab5_Version1;
using System;

namespace Lab5_Version2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Service service = new Service();
            service.FilePath = "protocol_v2.txt";
            System.IO.File.WriteAllText(service.FilePath, "--- ПОЧАТОК РОБОТИ З МЕНЮ (ВЕРСІЯ 2) ---\n");

            // Створюємо "тестові" об'єкти для дослідів
            Conference myConf = new Conference("C1", "IT Весна", "Активна", DateTime.Now, "Київ", 3);

            Author author1 = new Author("A1", "Іван Петренко", "Студент", new DateTime(2026, 5, 10), "Бакалавр", 1000);
            Author author2 = new Author("A2", "Олена Коваленко", "Аспірант", new DateTime(2026, 5, 1), "Магістр", 1500);

            Paper paper1 = new Paper("C# Basics", 10, 5, 85.5);
            Paper paper2 = new Paper("OOP Magic", 15, 5, 92.0);

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n=================================================");
                Console.WriteLine(" ГОЛОВНЕ МЕНЮ: ПЕРЕВАНТАЖЕННЯ ОПЕРАТОРІВ (ВЕРСІЯ 2)");
                Console.WriteLine("=================================================");
                Console.WriteLine($"[Конференція '{myConf.Title}': {myConf.ParticipantsCount} учасників, {myConf.DirectionsCount} напрямків]");
                Console.WriteLine($"[Стаття '{paper1.Title}': {paper1.PagesCount} сторінок]");
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine("1. Додати учасників до конференції (Оператор +)");
                Console.WriteLine("2. Збільшити кількість напрямків конференції (Оператор ++)");
                Console.WriteLine("3. Порівняти авторів за датою подачі (Оператор >)");
                Console.WriteLine("4. Додати сторінки до статті (Оператор +)");
                Console.WriteLine("5. Перевірити чи однакова кількість посилань у двох статтей (Оператор ==)");
                Console.WriteLine("0. Вихід");
                Console.WriteLine("=================================================");

                string choice = service.ReadFromConsole("Оберіть дію (0-5): ");
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        string inputCount = service.ReadFromConsole("Скільки учасників додати? Введіть число: ");
                        if (int.TryParse(inputCount, out int count))
                        {
                            myConf = myConf + count; // Магія оператора +
                            service.PrintAndLog($"[Успіх] Додано {count} учасників. Тепер їх: {myConf.ParticipantsCount}");
                        }
                        else
                        {
                            Console.WriteLine("Помилка: потрібно ввести ціле число.");
                        }
                        break;

                    case "2":
                        myConf++; // Магія оператора ++
                        service.PrintAndLog($"[Успіх] Кількість напрямків конференції збільшено на 1. Тепер їх: {myConf.DirectionsCount}");
                        break;

                    case "3":
                        service.PrintAndLog($"Порівнюємо дати подачі: Іван ({author1.EventDate.ToShortDateString()}) та Олена ({author2.EventDate.ToShortDateString()})");
                        bool isIvanLater = author1 > author2; // Магія оператора >
                        if (isIvanLater)
                            service.PrintAndLog("Іван подав заявку ПІЗНІШЕ за Олену.");
                        else
                            service.PrintAndLog("Іван подав заявку РАНІШЕ або одночасно з Оленою.");
                        break;

                    case "4":
                        string inputPages = service.ReadFromConsole($"Скільки сторінок додати до статті '{paper1.Title}'? Введіть число: ");
                        if (int.TryParse(inputPages, out int pages))
                        {
                            paper1 = paper1 + pages; // Магія оператора + для статті
                            service.PrintAndLog($"[Успіх] Додано {pages} сторінок. Тепер у статті '{paper1.Title}' {paper1.PagesCount} сторінок.");
                        }
                        else
                        {
                            Console.WriteLine("Помилка: потрібно ввести ціле число.");
                        }
                        break;

                    case "5":
                        service.PrintAndLog($"Стаття 1 має {paper1.ReferencesCount} посилань. Стаття 2 має {paper2.ReferencesCount} посилань.");
                        bool areEqual = paper1 == paper2; // Магія оператора ==
                        if (areEqual)
                            service.PrintAndLog("Кількість посилань ОДНАКОВА!");
                        else
                            service.PrintAndLog("Кількість посилань РІЗНА!");
                        break;

                    case "0":
                        exit = true;
                        service.PrintAndLog("Роботу програми завершено.");
                        break;

                    default:
                        Console.WriteLine("Помилка! Оберіть пункт від 0 до 5.");
                        break;
                }
            }
        }
    }
}