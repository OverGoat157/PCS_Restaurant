using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantSystem
{
    // Enum for Dish Category
    public enum Category
    {
        Drinks,
        Salads,
        ColdAppetizers,
        HotAppetizers,
        Soups,
        HotDishes,
        Desserts
    }

    // Table class for Reservation System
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
            // Initialize hourly slots from 09:00 to 18:00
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
            // For demo, randomly decide if occupied
            Random rnd = new Random(ID + (int)DateTime.Now.Ticks);
            IsOccupied = rnd.Next(0, 2) == 1;
        }
    }

    // Restaurant Map class
    public class RestaurantMap
    {
        public const int Width = 40;
        public const int Height = 20;
        private char[,] map;
        private List<(int x, int y, int id)> tablePositions;

        // VIP zone boundaries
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
            // Fill with empty space
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    map[y, x] = ' ';
                }
            }

            // Draw outer walls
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

            // Corners
            map[0, 0] = '╔';
            map[0, Width - 1] = '╗';
            map[Height - 1, 0] = '╚';
            map[Height - 1, Width - 1] = '╝';

            // Create VIP zone
            CreateVIPZone();

            // Add inner walls and windows
            AddWallsAndWindows();
        }

        private void CreateVIPZone()
        {
            // Draw VIP room walls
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

            // VIP room corners
            map[VIPStartY, VIPStartX] = '╔';
            map[VIPStartY, VIPEndX] = '╗';
            map[VIPEndY, VIPStartX] = '╚';
            map[VIPEndY, VIPEndX] = '╝';

            // VIP room entrance
            map[VIPStartY + 2, VIPStartX] = ' ';
            map[VIPStartY + 2, VIPStartX - 1] = '→'; // Entrance arrow

            // Add VIP label
            map[VIPStartY + 1, VIPStartX + 5] = 'V';
            map[VIPStartY + 1, VIPStartX + 6] = 'I';
            map[VIPStartY + 1, VIPStartX + 7] = 'P';
        }

        private void AddWallsAndWindows()
        {
            // Add some inner walls in main area
            for (int x = 8; x < 20; x++)
            {
                map[5, x] = '─';
            }

            for (int y = 3; y < 8; y++)
            {
                map[y, 12] = '│';
            }

            // Add windows on walls
            map[0, 6] = '▢';
            map[0, 15] = '▢';
            map[0, 22] = '▢';
            map[Height - 1, 8] = '▢';
            map[Height - 1, 18] = '▢';
            map[8, 0] = '▢';
            map[15, Width - 1] = '▢';

            // Window in VIP zone
            map[VIPStartY + 5, VIPEndX] = '▢';
        }

        private bool IsValidTablePosition(int x, int y, bool isVIP = false)
        {
            // Check if position is not on walls, windows, or other obstacles
            if (x <= 0 || x >= Width - 1 || y <= 0 || y >= Height - 1)
                return false;

            // For VIP tables, they must be in VIP zone
            if (isVIP)
            {
                if (x <= VIPStartX || x >= VIPEndX || y <= VIPStartY || y >= VIPEndY)
                    return false;
            }
            else
            {
                // For regular tables, they must NOT be in VIP zone
                if (x >= VIPStartX && x <= VIPEndX && y >= VIPStartY && y <= VIPEndY)
                    return false;
            }

            char current = map[y, x];
            return current == ' '; // Only allow empty spaces
        }

        public void PlaceTables(List<Table> tables)
        {
            tablePositions.Clear();
            
            // Place regular tables first
            foreach (var table in tables.Where(t => !t.IsVIP))
            {
                if (!IsValidTablePosition(table.PosX, table.PosY, false))
                {
                    FindValidPosition(table, false);
                }

                PlaceTableOnMap(table);
            }

            // Place VIP tables
            foreach (var table in tables.Where(t => t.IsVIP))
            {
                if (!IsValidTablePosition(table.PosX, table.PosY, true))
                {
                    FindValidPosition(table, true);
                }

                PlaceTableOnMap(table);
            }
        }

        private void PlaceTableOnMap(Table table)
        {
            // Place table symbol (VIP tables have different symbol)
            char symbol = table.IsOccupied ? (table.IsVIP ? 'X' : 'x') : (table.IsVIP ? 'V' : 'O');
            map[table.PosY, table.PosX] = symbol;
            tablePositions.Add((table.PosX, table.PosY, table.ID));

            // Place table ID nearby
            PlaceTableId(table);
        }

        private void FindValidPosition(Table table, bool isVIP)
        {
            int startX, endX, startY, endY;

            if (isVIP)
            {
                // Search within VIP zone
                startX = VIPStartX + 2;
                endX = VIPEndX - 2;
                startY = VIPStartY + 2;
                endY = VIPEndY - 2;
            }
            else
            {
                // Search in main area (avoid VIP zone)
                startX = 2;
                endX = VIPStartX - 2;
                startY = 2;
                endY = Height - 3;
            }

            // Try to find a valid position
            for (int distance = 1; distance < 5; distance++)
            {
                for (int dy = -distance; dy <= distance; dy++)
                {
                    for (int dx = -distance; dx <= distance; dx++)
                    {
                        int newX = table.PosX + dx;
                        int newY = table.PosY + dy;
                        
                        if (newX >= startX && newX <= endX && newY >= startY && newY <= endY &&
                            IsValidTablePosition(newX, newY, isVIP) && 
                            !tablePositions.Any(t => t.x == newX && t.y == newY))
                        {
                            table.PosX = newX;
                            table.PosY = newY;
                            return;
                        }
                    }
                }
            }
            
            // If no position found, place randomly in appropriate area
            PlaceRandomPosition(table, isVIP);
        }

        private void PlaceRandomPosition(Table table, bool isVIP)
        {
            int startX, endX, startY, endY;

            if (isVIP)
            {
                startX = VIPStartX + 2;
                endX = VIPEndX - 2;
                startY = VIPStartY + 2;
                endY = VIPEndY - 2;
            }
            else
            {
                startX = 2;
                endX = VIPStartX - 2;
                startY = 2;
                endY = Height - 3;
            }

            for (int attempts = 0; attempts < 100; attempts++)
            {
                int x = random.Next(startX, endX);
                int y = random.Next(startY, endY);
                
                if (IsValidTablePosition(x, y, isVIP) && 
                    !tablePositions.Any(t => t.x == x && t.y == y))
                {
                    table.PosX = x;
                    table.PosY = y;
                    return;
                }
            }
        }

        private void PlaceTableId(Table table)
        {
            string idStr = table.ID.ToString();
            
            // Try to place ID to the right
            if (table.PosX + idStr.Length < Width - 1 && 
                IsValidTablePosition(table.PosX + 1, table.PosY, table.IsVIP) &&
                map[table.PosY, table.PosX + 1] == ' ')
            {
                for (int i = 0; i < idStr.Length; i++)
                {
                    if (table.PosX + 1 + i < Width - 1)
                    {
                        map[table.PosY, table.PosX + 1 + i] = idStr[i];
                    }
                }
                return;
            }
            
            // Try to place ID below
            if (table.PosY + 1 < Height - 1 && 
                IsValidTablePosition(table.PosX, table.PosY + 1, table.IsVIP) &&
                map[table.PosY + 1, table.PosX] == ' ')
            {
                for (int i = 0; i < idStr.Length && table.PosY + 1 < Height - 1; i++)
                {
                    if (table.PosX + i < Width - 1)
                    {
                        map[table.PosY + 1, table.PosX + i] = i < idStr.Length ? idStr[i] : ' ';
                    }
                }
                return;
            }
        }

        public void DisplayMap()
        {
            Console.Clear();
            Console.WriteLine("🗺️  КАРТА РЕСТОРАНА\n");
            Console.WriteLine("Легенда:");
            Console.WriteLine("════║│─ - стены, ▢ - окна, → - вход в VIP зону");
            Console.WriteLine("O - свободный стол, x - занятый стол");
            Console.WriteLine("V - свободный VIP стол, X - занятый VIP стол");
            Console.WriteLine("цифры рядом - ID стола");
            Console.WriteLine();

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Console.Write(map[y, x]);
                }
                Console.WriteLine();
            }

            var vipTables = tables.Count(t => t.IsVIP);
            var regularTables = tables.Count(t => !t.IsVIP);
            var freeVipTables = tables.Count(t => t.IsVIP && !t.IsOccupied);
            var freeRegularTables = tables.Count(t => !t.IsVIP && !t.IsOccupied);

            Console.WriteLine($"\nВсего столов: {tables.Count}");
            Console.WriteLine($"Обычные: {regularTables} (свободно: {freeRegularTables})");
            Console.WriteLine($"VIP: {vipTables} (свободно: {freeVipTables})");
        }

        private static Random random = new Random();
        private List<Table> tables = new List<Table>();
        
        public void SetTables(List<Table> tableList)
        {
            tables = tableList;
        }
    }

    // Booking class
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
            ClientID = clientId;
            Name = name;
            Phone = phone;
            StartTime = start;
            EndTime = end;
            Comment = comment;
            AssignedTable = table;
            table.IsOccupied = true;
            UpdateTableSchedule(true);
        }

        public void ChangeBooking(string start, string end, string comment)
        {
            UpdateTableSchedule(false);
            StartTime = start;
            EndTime = end;
            Comment = comment;
            UpdateTableSchedule(true);
        }

        public void CancelBooking()
        {
            UpdateTableSchedule(false);
            AssignedTable.IsOccupied = false;
        }

        private void UpdateTableSchedule(bool occupy)
        {
            int startHour = int.Parse(StartTime.Split(':')[0]);
            int endHour = int.Parse(EndTime.Split(':')[0]);
            string occupancy = occupy ? $"ID {ClientID}, {Name}, {Phone}" : "";
            for (int h = startHour; h < endHour; h++)
            {
                string slot = $"{h:00}:00-{(h + 1):00}:00";
                if (AssignedTable.Schedule.ContainsKey(slot))
                {
                    AssignedTable.Schedule[slot] = occupancy;
                }
            }
        }
    }

    // Dish class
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

        public void CreateDish(int id, string name, string ingredients, string weight, double price, Category cat, int cookingTime, params string[] types)
        {
            ID = id;
            Name = name;
            Ingredients = ingredients;
            Weight = weight;
            Price = price;
            Cat = cat;
            CookingTime = cookingTime;
            Types = types;
        }

        public void EditDish(string name, string ingredients, string weight, double price, Category cat, int cookingTime, params string[] types)
        {
            Name = name;
            Ingredients = ingredients;
            Weight = weight;
            Price = price;
            Cat = cat;
            CookingTime = cookingTime;
            Types = types;
        }

        public string DisplayDish()
        {
            return $"ID: {ID}, Name: {Name}, Ingredients: {Ingredients}, Weight: {Weight}, Price: {Price}, Category: {Cat}, Cooking Time: {CookingTime} min, Types: {string.Join(", ", Types)}";
        }
    }

    // Order class
    public class Order
    {
        public int ID { get; set; }
        public int TableID { get; set; }
        public List<(Dish dish, int quantity)> Dishes { get; set; }
        public string Comment { get; set; }
        public string AcceptanceTime { get; set; }
        public int WaiterID { get; set; }
        public string ClosingTime { get; set; }
        public double TotalCost => CalculateTotal();

        public Order()
        {
            Dishes = new List<(Dish, int)>();
            ClosingTime = "";
        }

        public void CreateOrder(int id, int tableId, string acceptanceTime, int waiterId, string comment)
        {
            ID = id;
            TableID = tableId;
            AcceptanceTime = acceptanceTime;
            WaiterID = waiterId;
            Comment = comment;
        }

        public void ChangeOrder(string comment)
        {
            Comment = comment;
        }

        public void AddDish(Dish dish, int quantity)
        {
            Dishes.Add((dish, quantity));
        }

        public void RemoveDish(int dishId)
        {
            var item = Dishes.FirstOrDefault(d => d.dish.ID == dishId);
            if (item.dish != null)
            {
                Dishes.Remove(item);
            }
        }

        public string DisplayOrder()
        {
            string info = $"Order ID: {ID}, Table ID: {TableID}, Acceptance: {AcceptanceTime}, Closing: {ClosingTime}, Waiter: {WaiterID}, Comment: {Comment}\nDishes:\n";
            foreach (var (dish, qty) in Dishes)
            {
                info += $"{dish.Name} x {qty} = {qty * dish.Price}\n";
            }
            info += $"Total: {TotalCost}";
            return info;
        }

        public void CloseOrder(string closingTime)
        {
            ClosingTime = closingTime;
        }

        public string PrintReceipt()
        {
            if (string.IsNullOrEmpty(ClosingTime))
                return "Order not closed.";

            string receipt = $"Столик: {TableID}\n" +
                             $"Официант: {WaiterID}\n" +
                             $"Период обслуживания: с {AcceptanceTime} по {ClosingTime}\n";

            var grouped = Dishes.GroupBy(d => d.dish.Cat);
            foreach (var group in grouped)
            {
                receipt += $"{group.Key}:\n";
                double subtotal = 0;
                foreach (var (dish, qty) in group)
                {
                    double itemTotal = qty * dish.Price;
                    receipt += $"{dish.Name} {qty}*{dish.Price}={itemTotal}\n";
                    subtotal += itemTotal;
                }
                receipt += $"Под_итог категории: {subtotal}\n";
            }
            receipt += $"Итог счета: {TotalCost}";
            return receipt;
        }

        private double CalculateTotal()
        {
            return Dishes.Sum(d => d.quantity * d.dish.Price);
        }
    }

    // Main program class
    class Program
    {
        static List<Table> tables = new List<Table>();
        static List<Booking> bookings = new List<Booking>();
        static List<Dish> dishes = new List<Dish>();
        static List<Order> orders = new List<Order>();
        static RestaurantMap restaurantMap = new RestaurantMap();
        
        static int tableIdCounter = 1;
        static int bookingIdCounter = 1;
        static int dishIdCounter = 1;
        static int orderIdCounter = 1;
        static Random random = new Random();

        static void Main(string[] args)
        {
            // Create some random tables for demo
            CreateRandomTables(15);
            
            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("🏨 РЕСТОРАННАЯ СИСТЕМА: БРОНИРОВАНИЕ И ЗАКАЗЫ");
                Console.WriteLine("1. Создать стол");
                Console.WriteLine("2. Создать случайные столы");
                Console.WriteLine("3. Создать VIP стол");
                Console.WriteLine("4. Редактировать стол по ID");
                Console.WriteLine("5. Вывести информацию о столе по ID");
                Console.WriteLine("6. Вывести доступные столы (фильтр по местам)");
                Console.WriteLine("7. Создать бронирование");
                Console.WriteLine("8. Показать карту ресторана");
                Console.WriteLine("9. Обновить статусы столов");
                Console.WriteLine("10. Создать блюдо");
                Console.WriteLine("11. Показать меню");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateTable(false);
                        break;
                    case "2":
                        CreateRandomTables(10);
                        break;
                    case "3":
                        CreateTable(true);
                        break;
                    case "4":
                        EditTable();
                        break;
                    case "5":
                        DisplayTable();
                        break;
                    case "6":
                        ListAvailableTables();
                        break;
                    case "7":
                        CreateBooking();
                        break;
                    case "8":
                        ShowRestaurantMap();
                        break;
                    case "9":
                        UpdateTableStatuses();
                        break;
                    case "10":
                        CreateDish();
                        break;
                    case "11":
                        DisplayMenu();
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }
                Console.WriteLine("\nНажмите любую клавишу...");
                Console.ReadKey();
            }
        }

        static void CreateRandomTables(int count)
        {
            string[] regularLocations = { "у окна", "в центре", "в углу", "у стены", "на террасе" };
            string[] vipLocations = { "в VIP зоне у окна", "в центре VIP зоны", "в VIP углу" };
            
            int vipCount = count / 4; // 25% VIP tables
            
            for (int i = 0; i < count; i++)
            {
                bool isVIP = i < vipCount;
                string location;
                int seats;
                int x, y;

                if (isVIP)
                {
                    location = vipLocations[random.Next(vipLocations.Length)];
                    seats = random.Next(4, 9); // VIP tables have 4-8 seats
                    x = random.Next(27, 36);
                    y = random.Next(5, 15);
                }
                else
                {
                    location = regularLocations[random.Next(regularLocations.Length)];
                    seats = random.Next(2, 7); // Regular tables have 2-6 seats
                    x = random.Next(3, 23);
                    y = random.Next(3, 17);
                }
                
                Table table = new Table();
                table.CreateTable(tableIdCounter++, location, seats, x, y, isVIP);
                table.UpdateOccupancy();
                tables.Add(table);
            }
            Console.WriteLine($"Создано {count} случайных столов ({vipCount} VIP)");
        }

        static void CreateTable(bool isVIP)
        {
            string tableType = isVIP ? "VIP" : "обычный";
            Console.Write($"Расположение ({tableType} стол): ");
            string loc = Console.ReadLine();
            Console.Write("Количество мест: ");
            int seats = int.Parse(Console.ReadLine());
            
            int x, y;
            if (isVIP)
            {
                Console.Write("Позиция X (27-36): ");
                x = int.Parse(Console.ReadLine());
                Console.Write("Позиция Y (5-15): ");
                y = int.Parse(Console.ReadLine());
            }
            else
            {
                Console.Write("Позиция X (2-23): ");
                x = int.Parse(Console.ReadLine());
                Console.Write("Позиция Y (2-17): ");
                y = int.Parse(Console.ReadLine());
            }
            
            Table t = new Table();
            t.CreateTable(tableIdCounter++, loc, seats, x, y, isVIP);
            t.UpdateOccupancy();
            tables.Add(t);
            Console.WriteLine($"{tableType} стол создан.");
        }

        static void EditTable()
        {
            Console.Write("ID стола: ");
            int id = int.Parse(Console.ReadLine());
            var table = tables.FirstOrDefault(t => t.ID == id);
            if (table != null)
            {
                bool isOccupied = table.Schedule.Values.Any(v => !string.IsNullOrEmpty(v));
                if (isOccupied)
                {
                    Console.WriteLine("Стол занят в активном бронировании, редактирование невозможно.");
                    return;
                }
                Console.Write("Новое расположение: ");
                string loc = Console.ReadLine();
                Console.Write("Новое количество мест: ");
                int seats = int.Parse(Console.ReadLine());
                Console.Write("VIP стол? (y/n): ");
                bool isVIP = Console.ReadLine().ToLower() == "y";
                
                table.ChangeInfo(loc, seats, isVIP);
                Console.WriteLine("Стол обновлен.");
            }
            else
            {
                Console.WriteLine("Стол не найден.");
            }
        }

        static void DisplayTable()
        {
            Console.Write("ID стола: ");
            int id = int.Parse(Console.ReadLine());
            var table = tables.FirstOrDefault(t => t.ID == id);
            if (table != null)
            {
                Console.WriteLine(table.DisplayInfo());
            }
            else
            {
                Console.WriteLine("Стол не найден.");
            }
        }

        static void ListAvailableTables()
        {
            Console.Write("Минимальное количество мест: ");
            int minSeats = int.Parse(Console.ReadLine());
            Console.Write("Только VIP? (y/n): ");
            bool onlyVIP = Console.ReadLine().ToLower() == "y";
            
            var availableTables = tables.Where(t => 
                t.Seats >= minSeats && 
                !t.IsOccupied &&
                (!onlyVIP || t.IsVIP));
            
            if (availableTables.Any())
            {
                Console.WriteLine("Доступные столы:");
                foreach (var table in availableTables)
                {
                    string vipInfo = table.IsVIP ? " (VIP)" : "";
                    Console.WriteLine($"ID: {table.ID}{vipInfo}, Мест: {table.Seats}, Расположение: {table.Location}");
                }
            }
            else
            {
                Console.WriteLine("Нет доступных столов по вашему запросу.");
            }
        }

        static void CreateBooking()
        {
            Console.Write("ID клиента: ");
            int cid = int.Parse(Console.ReadLine());
            Console.Write("Имя: ");
            string name = Console.ReadLine();
            Console.Write("Телефон: ");
            string phone = Console.ReadLine();
            Console.Write("Начальное время (HH:00): ");
            string start = Console.ReadLine();
            Console.Write("Конечное время (HH:00): ");
            string end = Console.ReadLine();
            Console.Write("Комментарий: ");
            string comm = Console.ReadLine();
            Console.Write("Требуется VIP? (y/n): ");
            bool requireVIP = Console.ReadLine().ToLower() == "y";
            Console.Write("ID стола: ");
            int tid = int.Parse(Console.ReadLine());
            
            var table = tables.FirstOrDefault(t => t.ID == tid);
            if (table != null && table.IsFreeInRange(start, end))
            {
                if (requireVIP && !table.IsVIP)
                {
                    Console.WriteLine("Выбранный стол не VIP. Бронирование отменено.");
                    return;
                }
                
                Booking b = new Booking();
                b.CreateBooking(cid, name, phone, start, end, comm, table);
                bookings.Add(b);
                Console.WriteLine("Бронирование создано.");
            }
            else
            {
                Console.WriteLine("Стол не найден или занят.");
            }
        }

        static void ShowRestaurantMap()
        {
            restaurantMap.SetTables(tables);
            restaurantMap.PlaceTables(tables);
            restaurantMap.DisplayMap();
            
            Console.WriteLine("\nСписок всех столов:");
            foreach (var table in tables.OrderBy(t => t.ID))
            {
                string vipInfo = table.IsVIP ? " (VIP)" : "";
                Console.WriteLine($"Стол {table.ID}{vipInfo}: {table.Location}, {table.Seats} мест, Статус: {(table.IsOccupied ? "Занят" : "Свободен")}");
            }
        }

        static void UpdateTableStatuses()
        {
            foreach (var table in tables)
            {
                table.UpdateOccupancy();
            }
            Console.WriteLine("Статусы столов обновлены!");
        }

        static void CreateDish()
        {
            Console.Write("Название: ");
            string name = Console.ReadLine();
            Console.Write("Состав: ");
            string ing = Console.ReadLine();
            Console.Write("Вес (100/20/50): ");
            string weight = Console.ReadLine();
            Console.Write("Цена: ");
            double price = double.Parse(Console.ReadLine());
            Console.Write("Категория (0=Drinks,1=Salads,...6=Desserts): ");
            Category cat = (Category)int.Parse(Console.ReadLine());
            Console.Write("Время готовки (мин): ");
            int time = int.Parse(Console.ReadLine());
            Console.Write("Типы (через запятую: острое,веганское): ");
            string[] types = Console.ReadLine().Split(',');
            
            Dish d = new Dish();
            d.CreateDish(dishIdCounter++, name, ing, weight, price, cat, time, types);
            dishes.Add(d);
            Console.WriteLine("Блюдо создано.");
        }

        static void DisplayMenu()
        {
            if (!dishes.Any())
            {
                Console.WriteLine("Меню пустое.");
                return;
            }

            var grouped = dishes.GroupBy(d => d.Cat);
            foreach (var group in grouped)
            {
                Console.WriteLine($"\n{group.Key}:");
                foreach (var d in group)
                {
                    Console.WriteLine($"  {d.ID}. {d.Name} - {d.Weight} - {d.Price}₽ - {string.Join(", ", d.Types)}");
                }
            }
        }
    }
}