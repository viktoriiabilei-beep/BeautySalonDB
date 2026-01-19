using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace BeautySalonDB_Txt
{
    // --- КЛАС КОРИСТУВАЧА ---
    public class User
    {
        public string Login { get; set; }
        public string Password { get; set; }
    }

    // --- КЛАС МОДЕЛІ ДАНИХ (Клієнт) ---
    public class Client
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string ServiceType { get; set; }
        public decimal Price { get; set; }
        public DateTime VisitDate { get; set; }

        // Конвертація об'єкта в текст для запису у файл
        public string ToTxtFormat()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(Id.ToString());
            sb.AppendLine(FullName);
            sb.AppendLine(PhoneNumber);
            sb.AppendLine(ServiceType);
            sb.AppendLine(Price.ToString());
            sb.AppendLine(VisitDate.ToString());
            return sb.ToString();
        }

        // Відновлення об'єкта з тексту
        public static Client FromTxtLines(string[] lines)
        {
            if (lines.Length < 6) return null;
            try
            {
                return new Client
                {
                    Id = int.Parse(lines[0]),
                    FullName = lines[1],
                    PhoneNumber = lines[2],
                    ServiceType = lines[3],
                    Price = decimal.Parse(lines[4]),
                    VisitDate = DateTime.Parse(lines[5])
                };
            }
            catch { return null; }
        }
    }

    class Program
    {
        // Шляхи до файлів
        private static string rootFolder = "BeautySalonData";
        private static string clientsFolder = Path.Combine(rootFolder, "Clients");
        private static string usersFile = Path.Combine(rootFolder, "users.txt");

        private static List<Client> clients = new List<Client>();
        private static List<User> users = new List<User>();

        static void Main(string[] args)
        {
            // Налаштування консолі для коректного відображення кирилиці
            Console.OutputEncoding = Encoding.Unicode;
            Console.InputEncoding = Encoding.Unicode;
            Console.Title = "Система управління салоном краси v2.0 (File Persistence)";

            // Ініціалізація даних
            InitializeDatabaseStructure();
            LoadUsers();          // Завантаження користувачів (або створення дефолтного)
            LoadDataFromFiles();  // Завантаження клієнтів

            // --- БЛОК АВТОРИЗАЦІЇ ---
            bool isAuthorized = false;

            while (!isAuthorized)
            {
                Console.Clear();
                DrawHeader("ВХІД У СИСТЕМУ");
                Console.WriteLine(" 1. Увійти (Логін)");
                Console.WriteLine(" 2. Зареєструватися");
                Console.WriteLine(" 3. Вихід");
                DrawLine();
                Console.Write(" Ваша дія: ");

                string authChoice = Console.ReadLine();

                switch (authChoice)
                {
                    case "1": // Вхід
                        Console.Write("\n Введіть логін: ");
                        string login = Console.ReadLine();
                        Console.Write(" Введіть пароль: ");
                        string pass = Console.ReadLine();

                        // Перевірка у списку
                        bool userFound = users.Any(u => u.Login == login && u.Password == pass);

                        if (userFound)
                        {
                            isAuthorized = true;
                            PrintSuccess($"Вітаємо, {login}! Вхід виконано.");
                            Thread.Sleep(1000);
                        }
                        else
                        {
                            PrintError("Невірний логін або пароль.");
                            Pause();
                        }
                        break;

                    case "2": // Реєстрація з ВАЛІДАЦІЄЮ та ЗБЕРЕЖЕННЯМ
                        string newLogin = "";
                        while (true)
                        {
                            Console.Write("\n Придумайте логін (мін. 3 символи): ");
                            newLogin = Console.ReadLine();

                            // Валідація логіна
                            if (string.IsNullOrWhiteSpace(newLogin) || newLogin.Length < 3 || newLogin.Contains("|"))
                            {
                                PrintError("Логін занадто короткий або містить заборонені символи ('|').");
                                continue;
                            }

                            // Перевірка на унікальність
                            if (users.Any(u => u.Login == newLogin))
                            {
                                PrintError("Такий користувач вже існує!");
                                continue;
                            }
                            break;
                        }

                        string newPass = "";
                        while (true)
                        {
                            Console.Write(" Придумайте пароль (мін. 4 символи): ");
                            newPass = Console.ReadLine();

                            if (string.IsNullOrWhiteSpace(newPass) || newPass.Length < 4)
                            {
                                PrintError("Пароль занадто простий! Мінімум 4 символи.");
                                continue;
                            }

                            Console.Write(" Повторіть пароль: ");
                            string confirmPass = Console.ReadLine();

                            if (newPass != confirmPass)
                            {
                                PrintError("Паролі не співпадають!");
                                continue;
                            }
                            break;
                        }

                        // Додаємо користувача в пам'ять і зберігаємо у файл
                        users.Add(new User { Login = newLogin, Password = newPass });
                        SaveUsers(); // <-- ЗБЕРЕЖЕННЯ У ФАЙЛ

                        PrintSuccess("Реєстрація успішна! Дані збережено.");
                        Pause();
                        break;

                    case "3": // Вихід
                        return;

                    default:
                        PrintError("Невірний вибір.");
                        Pause();
                        break;
                }
            }

            // --- ГОЛОВНИЙ ЦИКЛ ПРОГРАМИ ---
            bool isRunning = true;
            while (isRunning)
            {
                Console.Clear();

                DrawHeader("ГОЛОВНЕ МЕНЮ");

                PrintMenuOption("1", "Додати нового клієнта");
                PrintMenuOption("2", "Переглянути базу клієнтів");
                PrintMenuOption("3", "Редагувати запис");
                PrintMenuOption("4", "Видалити запис");
                PrintMenuOption("5", "Пошук та Фільтрація");
                PrintMenuOption("6", "Сортування списку");
                Console.WriteLine();
                PrintMenuOption("0", "Вихід з програми");

                DrawLine();
                Console.Write(" Ваша дія: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": CreateClient(); break;
                    case "2": ShowAllClients(); Pause(); break;
                    case "3": UpdateClient(); break;
                    case "4": DeleteClient(); break;
                    case "5": SearchClients(); break;
                    case "6": SortClients(); break;
                    case "0": isRunning = false; break;
                    default:
                        PrintError("Невірний вибір! Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        // --- РОБОТА З ФАЙЛАМИ ---

        static void InitializeDatabaseStructure()
        {
            if (!Directory.Exists(rootFolder)) Directory.CreateDirectory(rootFolder);
            if (!Directory.Exists(clientsFolder)) Directory.CreateDirectory(clientsFolder);
        }

        // Завантаження або створення користувачів
        static void LoadUsers()
        {
            users.Clear();

            if (!File.Exists(usersFile))
            {
                // Якщо файлу немає, створюємо дефолтного адміна
                users.Add(new User { Login = "admin", Password = "123" });
                SaveUsers(); // Створюємо файл
            }
            else
            {
                // Читаємо файл
                try
                {
                    string[] lines = File.ReadAllLines(usersFile, Encoding.UTF8);
                    foreach (string line in lines)
                    {
                        // Формат: Login|Password
                        string[] parts = line.Split('|');
                        if (parts.Length == 2)
                        {
                            users.Add(new User { Login = parts[0], Password = parts[1] });
                        }
                    }
                }
                catch
                {
                    // Якщо файл пошкоджено, створюємо адміна
                    users.Add(new User { Login = "admin", Password = "123" });
                }
            }
        }

        // Збереження користувачів у файл
        static void SaveUsers()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var u in users)
            {
                sb.AppendLine($"{u.Login}|{u.Password}");
            }
            File.WriteAllText(usersFile, sb.ToString(), Encoding.UTF8);
        }

        static void LoadDataFromFiles()
        {
            clients.Clear();
            string[] files = Directory.GetFiles(clientsFolder, "*.txt");
            foreach (string file in files)
            {
                try
                {
                    string[] lines = File.ReadAllLines(file, Encoding.UTF8);
                    Client c = Client.FromTxtLines(lines);
                    if (c != null) clients.Add(c);
                }
                catch { }
            }
        }

        static void SaveClientToFile(Client c)
        {
            string fullPath = Path.Combine(clientsFolder, $"{c.Id}.txt");
            File.WriteAllText(fullPath, c.ToTxtFormat(), Encoding.UTF8);
        }

        static void DeleteClientFile(int id)
        {
            string fullPath = Path.Combine(clientsFolder, $"{id}.txt");
            if (File.Exists(fullPath)) File.Delete(fullPath);
        }

        // --- ВАЛІДАЦІЯ ДАНИХ КЛІЄНТА ---

        static string GetValidName()
        {
            while (true)
            {
                Console.Write(" Введіть ПІБ: ");
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) && !input.Any(char.IsDigit))
                    return input;
                PrintError("ПІБ не може містити цифр або бути пустим.");
            }
        }

        static string GetValidPhone()
        {
            while (true)
            {
                Console.Write(" Введіть телефон (+380...): ");
                string input = Console.ReadLine();
                if (input.StartsWith("+380") && input.Length == 13 && input.Substring(1).All(char.IsDigit))
                    return input;
                PrintError("Формат телефону невірний! Приклад: +380501234567");
            }
        }

        static decimal GetValidPrice()
        {
            while (true)
            {
                Console.Write(" Введіть ціну (грн): ");
                string input = Console.ReadLine();
                if (decimal.TryParse(input, out decimal price) && price >= 0)
                    return price;
                PrintError("Ціна має бути числом (без літер) і не менше 0.");
            }
        }

        // --- CRUD ОПЕРАЦІЇ ---

        static void CreateClient()
        {
            Console.Clear();
            DrawHeader("НОВИЙ КЛІЄНТ");

            Client newClient = new Client();
            newClient.Id = clients.Any() ? clients.Max(c => c.Id) + 1 : 1;

            newClient.FullName = GetValidName();
            newClient.PhoneNumber = GetValidPhone();

            Console.Write(" Введіть послугу: ");
            newClient.ServiceType = Console.ReadLine();

            newClient.Price = GetValidPrice();
            newClient.VisitDate = DateTime.Now;

            clients.Add(newClient);
            SaveClientToFile(newClient);

            Console.WriteLine();
            PrintSuccess($"Клієнта {newClient.FullName} успішно додано!");
            Pause();
        }

        static void ShowAllClients(List<Client> source = null)
        {
            var list = source ?? clients;
            const int wId = 4, wName = 25, wPhone = 15, wService = 22, wPrice = 10;

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("\n {0} | {1} | {2} | {3} | {4}",
                FixLength("ID", wId), FixLength("Ім'я", wName), FixLength("Телефон", wPhone),
                FixLength("Послуга", wService), FixLength("Ціна", wPrice));
            Console.WriteLine(new string('-', wId + wName + wPhone + wService + wPrice + 16));
            Console.ResetColor();

            if (list.Count == 0) Console.WriteLine(" База даних порожня.");
            else
            {
                foreach (var c in list)
                {
                    Console.WriteLine(" {0} | {1} | {2} | {3} | {4}",
                        FixLength(c.Id.ToString(), wId), FixLength(c.FullName, wName),
                        FixLength(c.PhoneNumber, wPhone), FixLength(c.ServiceType, wService),
                        FixLength(c.Price + " грн", wPrice));
                }
            }
            Console.WriteLine(new string('-', wId + wName + wPhone + wService + wPrice + 16));
        }

        static void UpdateClient()
        {
            Console.Clear();
            DrawHeader("РЕДАГУВАННЯ");
            ShowAllClients();

            Console.Write("\n Введіть ID для редагування: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var client = clients.FirstOrDefault(c => c.Id == id);
                if (client != null)
                {
                    PrintInfo($"Редагуємо: {client.FullName}");

                    while (true)
                    {
                        Console.Write(" Нове ім'я (Enter - залишити): ");
                        string input = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(input)) break;
                        if (!input.Any(char.IsDigit)) { client.FullName = input; break; }
                        PrintError("Ім'я не може містити цифр!");
                    }

                    while (true)
                    {
                        Console.Write(" Новий телефон (Enter - залишити): ");
                        string input = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(input)) break;
                        if (input.StartsWith("+380") && input.Length == 13 && input.Substring(1).All(char.IsDigit))
                        { client.PhoneNumber = input; break; }
                        PrintError("Формат: +380XXXXXXXXX");
                    }

                    Console.Write(" Нова послуга (Enter - залишити): ");
                    string srv = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(srv)) client.ServiceType = srv;

                    while (true)
                    {
                        Console.Write(" Нова ціна (Enter - залишити): ");
                        string input = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(input)) break;
                        if (decimal.TryParse(input, out decimal newPr) && newPr >= 0) { client.Price = newPr; break; }
                        PrintError("Некоректна ціна!");
                    }

                    SaveClientToFile(client);
                    PrintSuccess("Дані оновлено!");
                }
                else PrintError("Клієнта з таким ID не знайдено.");
            }
            Pause();
        }

        static void DeleteClient()
        {
            Console.Clear();
            DrawHeader("ВИДАЛЕННЯ");
            ShowAllClients();

            Console.Write("\n Введіть ID для видалення: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var client = clients.FirstOrDefault(c => c.Id == id);
                if (client != null)
                {
                    clients.Remove(client);
                    DeleteClientFile(id);
                    PrintSuccess("Запис видалено!");
                }
                else PrintError("ID не знайдено.");
            }
            Pause();
        }

        static void SearchClients()
        {
            Console.Clear();
            DrawHeader("ПОШУК");
            Console.Write(" Введіть текст для пошуку: ");
            string query = Console.ReadLine().ToLower();

            var result = clients
                .Where(c => c.FullName.ToLower().Contains(query) || c.ServiceType.ToLower().Contains(query))
                .ToList();

            PrintInfo($"Знайдено записів: {result.Count}");
            ShowAllClients(result);
            Pause();
        }

        static void SortClients()
        {
            Console.Clear();
            DrawHeader("СОРТУВАННЯ");
            Console.WriteLine(" 1. За алфавітом (А-Я)");
            Console.WriteLine(" 2. За ціною (Дешевші -> Дорожчі)");
            Console.Write(" Вибір: ");
            string key = Console.ReadLine();

            if (key == "1") clients = clients.OrderBy(c => c.FullName).ToList();
            else if (key == "2") clients = clients.OrderBy(c => c.Price).ToList();

            PrintSuccess("Список відсортовано!");
            ShowAllClients();
            Pause();
        }

        // --- ДОПОМІЖНІ МЕТОДИ ---

        static void DrawHeader(string text)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n" + new string('=', 60));
            int spaces = (60 - text.Length) / 2;
            Console.WriteLine(new string(' ', spaces) + text);
            Console.WriteLine(new string('=', 60) + "\n");
            Console.ResetColor();
        }

        static void DrawLine()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('-', 60));
            Console.ResetColor();
        }

        static void PrintMenuOption(string key, string description)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($" [{key}] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(description);
            Console.ResetColor();
        }

        static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($" [OK] {message}");
            Console.ResetColor();
        }

        static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($" [!] {message}");
            Console.ResetColor();
        }

        static void PrintInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($" [i] {message}");
            Console.ResetColor();
        }

        static string FixLength(string text, int length)
        {
            if (string.IsNullOrEmpty(text)) return new string(' ', length);
            if (text.Length > length) return text.Substring(0, length - 3) + "...";
            return text.PadRight(length);
        }

        static void Pause()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n Натисніть будь-яку клавішу...");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}