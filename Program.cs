using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantSystem
{
    public enum Category
    {
        Drinks, Salads, ColdAppetizers, HotAppetizers, Soups, HotDishes, Desserts
    }

    public class Table
    {
        public int ID { get; set; }
        public string Location { get; set; }
        public int Seats { get; set; }
        public Dictionary<string, string> Schedule { get; set; }
        public int PosX { get; set; }
        public int PosY { get; set; }
        public bool IsOccupied { get; set; }
        public bool IsVIP { get; set; }

        public Table()
        {
            Schedule = new Dictionary<string, string>();
            for (int hour = 9; hour < 18; hour++)
            {
                string slot = $"{hour:00}:00-{(hour + 1):00}:00";
                Schedule[slot] = "";
            }
        }

        public void CreateTable(int id, string location, int seats, int x, int y, bool isVIP = false)
        {
            ID = id;
            Location = location;
            Seats = seats;
            PosX = x;
            PosY = y;
            IsVIP = isVIP;
        }

        public void ChangeInfo(string location, int seats, bool isVIP = false)
        {
            Location = location;
            Seats = seats;
            IsVIP = isVIP;
        }

        public string DisplayInfo()
        {
            string vipInfo = IsVIP ? " (VIP)" : "";
            string info = $"ID: {ID.ToString("D2")}{vipInfo}.\n" +
                          $"Расположение: «{Location}».\n" +
                          $"Количество мест: {Seats}\n" +
                          $"Статус: {(IsOccupied ? "Занят" : "Свободен")}\n" +
                          "Расписание:\n";
            foreach (var slot in Schedule)
            {
                info += $"{slot.Key} {slot.Value}\n";
            }
            return info;
        }

        public bool IsFreeInRange(string start, string end)
        {
            int startHour = int.Parse(start.Split(':')[0]);
            int endHour = int.Parse(end.Split(':')[0]);
            for (int h = startHour; h < endHour; h++)
            {
                string slot = $"{h:00}:00-{(h + 1):00}:00";
                if (!string.IsNullOrEmpty(Schedule[slot]))
                    return false;
            }
            return true;
        }

        public void UpdateOccupancy()
        {
            Random rnd = new Random(ID + (int)DateTime.Now.Ticks);
            IsOccupied = rnd.Next(0, 3) == 1; // ~33% шанс занят
        }
    }

    public class RestaurantMap
    {
        public const int Width = 40;
        public const int Height = 20;
        private char[,] map;
        private List<(int x, int y, int id)> tablePositions;

        private const int VIPStartX = 25;
        private const int VIPEndX = 38;
        private const int VIPStartY = 3;
        private const int VIPEndY = 16;

        public RestaurantMap()
        {
            map = new char[Height, Width];
            tablePositions = new List<(int x, int y, int id)>();
            InitializeMap();
        }

        private void InitializeMap()
        {
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    map[y, x] = ' ';

            // Outer walls
            for (int x = 0; x < Width; x++)
            {
                map[0, x] = '═';
                map[Height - 1, x] = '═';
            }
            for (int y = 0; y < Height; y++)
            {
                map[y, 0] = '║';
                map[y, Width - 1] = '║';
            }

            map[0, 0] = '╔'; map[0, Width - 1] = '╗';
            map[Height - 1, 0] = '╚'; map[Height - 1, Width - 1] = '╝';

            CreateVIPZone();
            AddWallsAndWindows();
        }

        private void CreateVIPZone()
        {
            for (int x = VIPStartX; x <= VIPEndX; x++)
            {
                map[VIPStartY, x] = '═';
                map[VIPEndY, x] = '═';
            }
            for (int y = VIPStartY; y <= VIPEndY; y++)
            {
                map[y, VIPStartX] = '║';
                map[y, VIPEndX] = '║';
            }

            map[VIPStartY, VIPStartX] = '╔';
            map[VIPStartY, VIPEndX] = '╗';
            map[VIPEndY, VIPStartX] = '╚';
            map[VIPEndY, VIPEndX] = '╝';

            map[VIPStartY + 2, VIPStartX] = ' ';
            map[VIPStartY + 2, VIPStartX - 1] = '→';

            string vip = "VIP";
            for (int i = 0; i < vip.Length; i++)
                map[VIPStartY + 1, VIPStartX + 5 + i] = vip[i];
        }

        private void AddWallsAndWindows()
        {
            for (int x = 8; x < 20; x++) map[5, x] = '─';
            for (int y = 3; y < 8; y++) map[y, 12] = '│';

            map[0, 6] = '▢'; map[0, 15] = '▢'; map[0, 22] = '▢';
            map[Height - 1, 8] = '▢'; map[Height - 1, 18] = '▢';
            map[8, 0] = '▢'; map[15, Width - 1] = '▢';
            map[VIPStartY + 5, VIPEndX] = '▢';
        }

        public void PlaceFixedTables(List<Table> tables)
        {
            tablePositions.Clear();

            // === Обычные столы (12 шт) ===
            int[,] regularGrid = {
                { 4, 4 }, { 12, 4 }, { 20, 4 },
                { 4, 9 }, { 12, 9 }, { 20, 9 },
                { 4, 14 }, { 12, 14 }, { 20, 14 },
                { 8, 7 }, { 16, 7 }, { 8, 12 }
            };

            // === VIP столы (4 шт) ===
            int[,] vipGrid = {
                { 28, 6 }, { 34, 6 },
                { 28, 12 }, { 34, 12 }
            };

            int regularIndex = 0, vipIndex = 0;
            foreach (var table in tables)
            {
                int x, y;
                if (table.IsVIP)
                {
                    x = vipGrid[vipIndex, 0];
                    y = vipGrid[vipIndex, 1];
                    vipIndex++;
                }
                else
                {
                    x = regularGrid[regularIndex, 0];
                    y = regularGrid[regularIndex, 1];
                    regularIndex++;
                }

                table.PosX = x;
                table.PosY = y;
                PlaceTableOnMap(table);
            }
        }

        private void PlaceTableOnMap(Table table)
        {
            char symbol = table.IsOccupied ? (table.IsVIP ? 'X' : 'x') : (table.IsVIP ? 'V' : 'O');
            map[table.PosY, table.PosX] = symbol;
            tablePositions.Add((table.PosX, table.PosY, table.ID));

            // ID рядом
            string idStr = table.ID.ToString("D2");
            int offset = 1;
            foreach (char c in idStr)
            {
                if (table.PosX + offset < Width - 1 && map[table.PosY, table.PosX + offset] == ' ')
                    map[table.PosY, table.PosX + offset] = c;
                offset++;
            }
        }

        public void DisplayMap()
        {
            Console.Clear();
            Console.WriteLine("🗺️  КАРТА РЕСТОРАНА\n");
            Console.WriteLine("Легенда: ═══║│─ стены, ▢ окно, → вход в VIP");
            Console.WriteLine("O свободный, x занятый | V свободный VIP, X занятый VIP");
            Console.WriteLine("цифры — ID стола\n");

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                    Console.Write(map[y, x]);
                Console.WriteLine();
            }

            int total = tables.Count;
            int vip = tables.Count(t => t.IsVIP);
            int free = tables.Count(t => !t.IsOccupied);
            int freeVip = tables.Count(t => t.IsVIP && !t.IsOccupied);

            Console.WriteLine($"\nСтолов: {total} | Обычных: {total - vip} (свободно: {free - freeVip}) | VIP: {vip} (свободно: {freeVip})");
        }

        private List<Table> tables = new List<Table>();
        public void SetTables(List<Table> tableList) => tables = tableList;
    }

    public class Booking
    {
        public int ClientID { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Comment { get; set; }
        public Table AssignedTable { get; set; }

        public void CreateBooking(int clientId, string name, string phone, string start, string end, string comment, Table table)
        {
            ClientID = clientId; Name = name; Phone = phone;
            StartTime = start; EndTime = end; Comment = comment;
            AssignedTable = table;
            table.IsOccupied = true;
            UpdateSchedule(true);
        }

        private void UpdateSchedule(bool occupy)
        {
            int start = int.Parse(StartTime.Split(':')[0]);
            int end = int.Parse(EndTime.Split(':')[0]);
            string info = occupy ? $"ID {ClientID}, {Name}" : "";
            for (int h = start; h < end; h++)
            {
                string slot = $"{h:00}:00-{(h + 1):00}:00";
                if (AssignedTable.Schedule.ContainsKey(slot))
                    AssignedTable.Schedule[slot] = info;
            }
        }
    }

    public class Dish
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Ingredients { get; set; }
        public string Weight { get; set; }
        public double Price { get; set; }
        public Category Cat { get; set; }
        public int CookingTime { get; set; }
        public string[] Types { get; set; }

        public void CreateDish(int id, string name, string ingredients, string weight, double price, Category cat, int time, params string[] types)
        {
            ID = id; Name = name; Ingredients = ingredients; Weight = weight; Price = price; Cat = cat; CookingTime = time; Types = types;
        }
    }

    class Program
    {
        static List<Table> tables = new List<Table>();
        static List<Booking> bookings = new List<Booking>();
        static List<Dish> dishes = new List<Dish>();
        static RestaurantMap map = new RestaurantMap();
        static int tableIdCounter = 1;
        static int bookingIdCounter = 1;
        static int dishIdCounter = 1;
        static void Main(string[] args)
        {
            InitializeFixedTables();
            InitializeMenu();

            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("РЕСТОРАННАЯ СИСТЕМА");
                Console.WriteLine("1. Показать карту ресторана");
                Console.WriteLine("2. Вывести информацию о столе");
                Console.WriteLine("3. Показать доступные столы");
                Console.WriteLine("4. Создать бронирование");
                Console.WriteLine("5. Показать меню");
                Console.WriteLine("6. Добавить блюдо");          // НОВАЯ ОПЦИЯ
                Console.WriteLine("7. Обновить статусы столов");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ShowMap(); break;
                    case "2": DisplayTableInfo(); break;
                    case "3": ListAvailableTables(); break;
                    case "4": CreateBooking(); break;
                    case "5": DisplayMenu(); break;
                    case "6": AddDish(); break;              // ОБРАБОТКА
                    case "7": UpdateStatuses(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Неверно."); break;
                }
                Console.WriteLine("\nНажмите клавишу...");
                Console.ReadKey();
            }
        }

        static void InitializeFixedTables()
        {
            string[] regularLocs = { "у окна", "в центре", "в углу", "у барной стойки", "на возвышении", "у колонны" };
            string[] vipLocs = { "VIP у окна", "VIP центр", "VIP у стены", "VIP угловой" };

            // 12 обычных
            for (int i = 0; i < 12; i++)
            {
                var t = new Table();
                t.CreateTable(tableIdCounter++, regularLocs[i % regularLocs.Length], random.Next(2, 6), 0, 0, false);
                t.UpdateOccupancy();
                tables.Add(t);
            }

            // 4 VIP
            for (int i = 0; i < 4; i++)
            {
                var t = new Table();
                t.CreateTable(tableIdCounter++, vipLocs[i], random.Next(4, 8), 0, 0, true);
                t.UpdateOccupancy();
                tables.Add(t);
            }
        }

        static void InitializeMenu()
        {
            // Напитки
            CreateDish("Кола", "газ. вода, сахар", "330мл", 150, Category.Drinks, 1, "газ.");
            CreateDish("Сок апельсин", "100% сок", "200мл", 180, Category.Drinks, 1, "веган");
            CreateDish("Чай чёрный", "цейлонский", "300мл", 120, Category.Drinks, 5);

            // Салаты
            CreateDish("Цезарь с курицей", "курица, салат, сухари, пармезан", "250г", 420, Category.Salads, 10);
            CreateDish("Греческий", "огурцы, помидоры, фета, оливки", "220г", 380, Category.Salads, 8, "веган");

            // Горячие блюда
            CreateDish("Стейк рибай", "говядина, специи", "300г", 1200, Category.HotDishes, 20, "мясо");
            CreateDish("Паста карбонара", "спагетти, бекон, яйцо, пармезан", "280г", 480, Category.HotDishes, 15);
            CreateDish("Рататуй", "баклажан, кабачок, перец", "250г", 360, Category.HotDishes, 25, "веган", "вегетарианское");

            // Десерты
            CreateDish("Тирамису", "маскарпоне, савоярди, кофе", "150г", 320, Category.Desserts, 10);
            CreateDish("Мороженое", "ванильное", "100г", 180, Category.Desserts, 2, "холодное");
        }

        static void CreateDish(string name, string ing, string weight, double price, Category cat, int time, params string[] types)
        {
            var d = new Dish();
            d.CreateDish(dishIdCounter++, name, ing, weight, price, cat, time, types);
            dishes.Add(d);
        }

        static Random random = new Random();

        static void ShowMap()
        {
            map.SetTables(tables);
            map.PlaceFixedTables(tables);
            map.DisplayMap();
        }

        static void DisplayTableInfo()
        {
            Console.Write("ID стола: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var t = tables.FirstOrDefault(x => x.ID == id);
                Console.WriteLine(t != null ? t.DisplayInfo() : "Не найден.");
            }
        }

        static void ListAvailableTables()
        {
            Console.Write("Мин. мест: ");
            int min = int.Parse(Console.ReadLine());
            Console.Write("Только VIP? (y/n): ");
            bool vipOnly = Console.ReadLine().ToLower() == "y";

            var list = tables.Where(t => t.Seats >= min && !t.IsOccupied && (!vipOnly || t.IsVIP));
            if (list.Any())
            {
                Console.WriteLine("Доступные:");
                foreach (var t in list)
                    Console.WriteLine($"ID: {t.ID} {(t.IsVIP ? "(VIP)" : "")}, {t.Seats} мест, {t.Location}");
            }
            else Console.WriteLine("Нет.");
        }

        static void CreateBooking()
        {
            Console.Write("ID клиента: "); int cid = int.Parse(Console.ReadLine());
            Console.Write("Имя: "); string name = Console.ReadLine();
            Console.Write("Телефон: "); string phone = Console.ReadLine();
            Console.Write("Начало (HH:00): "); string start = Console.ReadLine();
            Console.Write("Конец (HH:00): "); string end = Console.ReadLine();
            Console.Write("Комментарий: "); string comm = Console.ReadLine();
            Console.Write("VIP? (y/n): "); bool vip = Console.ReadLine().ToLower() == "y";
            Console.Write("ID стола: "); int tid = int.Parse(Console.ReadLine());

            var table = tables.FirstOrDefault(t => t.ID == tid);
            if (table != null && table.IsFreeInRange(start, end) && (!vip || table.IsVIP))
            {
                var b = new Booking();
                b.CreateBooking(cid, name, phone, start, end, comm, table);
                bookings.Add(b);
                Console.WriteLine("Бронь создана!");
            }
            else Console.WriteLine("Стол занят или не VIP.");
        }

        static void DisplayMenu()
        {
            if (!dishes.Any()) { Console.WriteLine("Меню пусто."); return; }

            var groups = dishes.GroupBy(d => d.Cat);
            foreach (var g in groups)
            {
                Console.WriteLine($"\n=== {g.Key} ===");
                foreach (var d in g)
                    Console.WriteLine($"  {d.ID:D2}. {d.Name} — {d.Weight} — {d.Price}₽ — {string.Join(", ", d.Types)}");
            }
        }

        static void UpdateStatuses()
        {
            foreach (var t in tables) t.UpdateOccupancy();
            Console.WriteLine("Статусы обновлены.");
        }
        static void AddDish()
        {
            Console.WriteLine("\nДОБАВЛЕНИЕ БЛЮДА В МЕНЮ");

            Console.Write("Название: ");
            string name = Console.ReadLine();

            Console.Write("Состав (ингредиенты): ");
            string ingredients = Console.ReadLine();

            Console.Write("Вес/объём (например, 250г, 330мл): ");
            string weight = Console.ReadLine();

            Console.Write("Цена (₽): ");
            if (!double.TryParse(Console.ReadLine(), out double price) || price <= 0)
            {
                Console.WriteLine("Неверная цена.");
                return;
            }

            Console.WriteLine("Категория:");
            Console.WriteLine("0 - Напитки, 1 - Салаты, 2 - Холодные закуски, 3 - Горячие закуски");
            Console.WriteLine("4 - Супы, 5 - Горячие блюда, 6 - Десерты");
            Console.Write("Выбор: ");
            if (!int.TryParse(Console.ReadLine(), out int catChoice) || catChoice < 0 || catChoice > 6)
            {
                Console.WriteLine("Неверная категория.");
                return;
            }
            Category category = (Category)catChoice;

            Console.Write("Время приготовления (мин): ");
            if (!int.TryParse(Console.ReadLine(), out int cookingTime) || cookingTime < 0)
            {
                Console.WriteLine("Неверное время.");
                return;
            }

            Console.Write("Типы (через запятую, например: острое,веган,безглютен): ");
            string[] types = Console.ReadLine()
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim())
                .Where(t => !string.IsNullOrEmpty(t))
                .ToArray();

            // Создаём и добавляем блюдо
            var dish = new Dish();
            dish.CreateDish(dishIdCounter++, name, ingredients, weight, price, category, cookingTime, types);
            dishes.Add(dish);

            Console.WriteLine($"\nБлюдо «{name}» успешно добавлено в меню (ID: {dish.ID})!");
        }
    }
}