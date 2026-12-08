using ECommerceSalesEngine.Models;

namespace ECommerceSalesEngine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },

                new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },

                new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },

                new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },

                new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },

                new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
            };
            Console.WriteLine("Business Insights Using Linq");
            Console.WriteLine("=================================");
            var highValueOrders = orders.Where(o => o.TotalAmount > 1000);
            Console.WriteLine("High-Value Orders ( > $1000 ):");
            Console.WriteLine(string.Join("\n", highValueOrders.Select(o => $"- {o.CustomerName}: ${o.TotalAmount}")));

            var deliveredOrders = orders.Where(o => o.IsDelivered);
            Console.WriteLine("Delivered Orders:");
            Console.WriteLine(string.Join("\n", deliveredOrders.Select(o => $"- {o.CustomerName}: ${o.TotalAmount}")));

            var customerName = orders.Select(o => o.CustomerName);
            Console.WriteLine("Customer Names:");
            Console.WriteLine(string.Join("\n", customerName));

            decimal totalSales = orders.Sum(o => o.TotalAmount);
            Console.WriteLine($"Total Sales: ${totalSales}");

            var sortedOrders = orders.OrderByDescending(o => o.TotalAmount);
            Console.WriteLine("Orders Sorted by Total Amount (Descending):");
            Console.WriteLine(string.Join("\n", sortedOrders.Select(o => $"- {o.CustomerName}: ${o.TotalAmount}")));

        }
    }
}
