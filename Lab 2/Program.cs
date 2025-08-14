using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab_2
{
    internal class Item
    {
        public string Code { get; }
        public string Name { get; }
        public double UnitPrice { get; }
            public int CurrentStock { get; }
        public int MinStock { get; }
        public List<int> Last7DaysSales { get; }
        public double AverageSalesPerDay => Last7DaysSales.Count == 0 ? 0 : Last7DaysSales.Average();
        public int LeadTimeDays { get; } = 3; 

        public Item(string code, string name, double unitPrice, int currentStock, int minStock, List<int> last7DaysSales)
        {
            if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Code required");
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name required");
            if (unitPrice <= 0) throw new ArgumentException("Unit price must be positive");
            if (currentStock < 0) throw new ArgumentException("Current stock cannot be negative");
            if (minStock < 0) throw new ArgumentException("Min stock cannot be negative");
            if (last7DaysSales == null || last7DaysSales.Count != 7 || last7DaysSales.Any(s => s < 0))
                throw new ArgumentException("Sales array must have 7 non-negative values");

            Code = code;
            Name = name;
            UnitPrice = unitPrice;
            CurrentStock = currentStock;
            MinStock = minStock;
            Last7DaysSales = last7DaysSales;
        }

        public bool NeedsReorder()
        {
            double projectedUsage = AverageSalesPerDay * LeadTimeDays;
            return CurrentStock < projectedUsage || CurrentStock < MinStock;
        }

        public double UrgencyScore()
        {
            double projectedUsage = AverageSalesPerDay * LeadTimeDays;
            return projectedUsage - CurrentStock;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter item count: ");
            if (!int.TryParse(Console.ReadLine(), out int itemCount) || itemCount <= 0)
            {
                Console.WriteLine("Invalid item count.");
                return;
            }

            var items = new List<Item>();
            for (int i = 0; i < itemCount; i++)
            {
                try
                {
                    Console.WriteLine($"\nItem {i + 1}:");
                    Console.Write("Code: ");
                    string code = Console.ReadLine();
                    Console.Write("Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Unit Price: ");
                    if (!double.TryParse(Console.ReadLine(), out double price) || price <= 0)
                        throw new ArgumentException("Unit price must be positive.");
                    Console.Write("Current Stock: ");
                    if (!int.TryParse(Console.ReadLine(), out int stock) || stock < 0)
                        throw new ArgumentException("Current stock must be non-negative.");
                    Console.Write("Min Stock: ");
                    if (!int.TryParse(Console.ReadLine(), out int minStock) || minStock < 0)
                        throw new ArgumentException("Min stock must be non-negative.");
                    Console.Write("Enter sales for last 7 days (comma separated): ");
                    var salesInput = Console.ReadLine().Split(',');
                    if (salesInput.Length != 7)
                        throw new ArgumentException("Must enter 7 sales values.");
                    var sales = salesInput.Select(s =>
                    {
                        if (!int.TryParse(s.Trim(), out int val) || val < 0)
                            throw new ArgumentException("Sales must be non-negative integers.");
                        return val;
                    }).ToList();

                    items.Add(new Item(code, name, price, stock, minStock, sales));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    i--; // retry this item
                }
            }

            var reorderList = items
                .Where(item => item.NeedsReorder())
                .OrderByDescending(item => item.UrgencyScore())
                .ToList();

            Console.WriteLine("\nReorder List (sorted by urgency):");
            foreach (var item in reorderList)
            {
                Console.WriteLine($"{item.Code} - {item.Name} | Stock: {item.CurrentStock} | Avg Sales/Day: {item.AverageSalesPerDay:F2} | Urgency: {item.UrgencyScore():F2}");
            }
        }
    }
}
