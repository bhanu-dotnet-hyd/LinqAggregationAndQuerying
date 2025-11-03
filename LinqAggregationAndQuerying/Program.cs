using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqAggregationAndQuerying
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Sample data for people
            List<Person> people = new List<Person>
            {
                new Person { Id = 1, Name = "Alice", Age = 30, Email = "alice@example.com" },
                new Person { Id = 2, Name = "Bob", Age = 25, Email = string.Empty },
                new Person { Id = 3, Name = "Charlie", Age = 35, Email = "charlie@example.com" },
                new Person { Id = 4, Name = "Diana", Age = 40, Email = "diana@example.com" }
            };

            // Sample data for orders
            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 1, PersonId = 1, Amount = 100, OrderDate = new DateTime(2025, 1, 15) },
                new Order { OrderId = 2, PersonId = 2, Amount = 50, OrderDate = new DateTime(2025, 2, 20) },
                new Order { OrderId = 3, PersonId = 1, Amount = 75, OrderDate = new DateTime(2025, 3, 5) },
                new Order { OrderId = 4, PersonId = 3, Amount = 120, OrderDate = new DateTime(2025, 3, 15) },
                new Order { OrderId = 5, PersonId = 4, Amount = 200, OrderDate = new DateTime(2025, 4, 10) }
            };

            // === Aggregation: Total Orders and Amount per Person ===
            var personAggregateAmount = orders.GroupBy(o => o.PersonId)
                .Select(g => new
                {
                    PersonId = g.Key,
                    OrderCount = g.Count(),
                    TotalAmount = g.Sum(o => o.Amount)
                })
                .Join(people,
                      o => o.PersonId,
                      p => p.Id,
                      (o, p) => new
                      {
                          p.Name,
                          o.OrderCount,
                          o.TotalAmount
                      });

            Console.WriteLine("=== Total Orders and Amount per Person ===\n");
            foreach (var person in personAggregateAmount)
            {
                Console.WriteLine($"Name: {person.Name} | No.of Orders: {person.OrderCount} | Total Amount: {person.TotalAmount}");
            }

            // === Aggregation: Average Order Amount for Age > 30 ===
            var avgOrderAmountAboveAge30 = orders.Join(people,
                o => o.PersonId,
                p => p.Id,
                (o, p) => new { o.Amount, p.Age })
                .Where(o => o.Age > 30)
                .Average(o => o.Amount);

            Console.WriteLine("\n=== Average Order Amount for People Over 30 ===");
            Console.WriteLine($"Average order amount for people over 30: {avgOrderAmountAboveAge30}");

            // === Aggregation: Min, Max, Avg per Person ===
            var PersonAmountMinMaxAvg = orders.GroupBy(o => o.PersonId)
                .Select(g => new
                {
                    PersonId = g.Key,
                    MinAmount = g.Min(o => o.Amount),
                    MaxAmount = g.Max(o => o.Amount),
                    AvgAmount = g.Average(o => o.Amount),
                })
                .Join(people,
                      o => o.PersonId,
                      p => p.Id,
                      (o, p) => new
                      {
                          p.Name,
                          o.MinAmount,
                          o.MaxAmount,
                          o.AvgAmount
                      });

            Console.WriteLine("\n=== Min, Max, Avg Order Amount per Person ===");
            foreach (var person in PersonAmountMinMaxAvg)
            {
                Console.WriteLine($"Name: {person.Name} | Min Amount: {person.MinAmount} | Max Amount: {person.MaxAmount} | Avg Amount: {person.AvgAmount}");
            }

            // === Element Operator: Single Order on Specific Date ===
            var specificDate = new DateTime(2025, 3, 5);
            var orderOnDate = orders.SingleOrDefault(o => o.OrderDate == specificDate);

            Console.WriteLine("\n=== Order on Specific Date ===");
            if (orderOnDate != null)
                Console.WriteLine($"Order on {specificDate.ToShortDateString()}: Id={orderOnDate.OrderId}, Amount={orderOnDate.Amount}");
            else
                Console.WriteLine("No order found on that date.");

            // === Element Operator: First Order > 150 ===
            var firstBigOrder = orders.FirstOrDefault(o => o.Amount > 150);

            Console.WriteLine("\n=== First Order with Amount > 150 ===");
            if (firstBigOrder != null)
                Console.WriteLine($"First order > 150: Id={firstBigOrder.OrderId}, Amount={firstBigOrder.Amount}");
            else
                Console.WriteLine("No order with amount > 150 found.");

            // === Quantifier: All People Have Orders ===
            var allHaveOrders = people.All(p => orders.Any(o => o.PersonId == p.Id));
            Console.WriteLine("\n=== All People Have Orders? ===");
            Console.WriteLine("All people have placed at least one order: " + allHaveOrders);

            // === Quantifier: Any Order > 1000 ===
            var anyHugeOrder = orders.Any(o => o.Amount > 1000);
            Console.WriteLine("\n=== Any Order Greater Than 1000 ===");
            Console.WriteLine("Any order > 1000: " + anyHugeOrder);

            // === Collection Conversion: Orders by Person Name ===
            var ordersByName = orders
                .GroupBy(o => people.First(p => p.Id == o.PersonId).Name)
                .ToDictionary(g => g.Key, g => g.ToList());

            Console.WriteLine("\n=== Orders Grouped by Person Name ===");
            foreach (var personOrder in ordersByName)
            {
                Console.WriteLine($"Name: {personOrder.Key}, No.of Orders: {personOrder.Value.Count}");
            }
        }
    }
}
