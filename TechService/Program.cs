using TechService.Data;

namespace TechService;

internal class Program
{
    static void Main(string[] args)
    {
        TechServiceDbContext context = new TechServiceDbContext();

        //DatabaseSeeder.SeedDatabase(context);
        //DatabaseSeeder.SeedEmails(context);
        //DatabaseSeeder.UpdateRequiredPhoneNumbers(context);
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Tech Service");
        Console.WriteLine();
        Console.ResetColor();

        // Customers and their devices
        Console.WriteLine("Customers and their devices:");
        var customers = context.Customers
            .Select(c => new
            {
                c.FullName,
                c.Phone,
                Devices = c.Devices.Select(d => new
                {
                    d.Brand,
                    d.Model,
                    d.SerialNumber
                }).ToList()
            })
            .ToList();

        foreach (var customer in customers)
        {
            Console.WriteLine($"\tCustomer: {customer.FullName}");
            Console.WriteLine($"\tPhone: {customer.Phone ?? "None"}");

            foreach (var device in customer.Devices)
            {
                Console.WriteLine($"\t{device.Brand} {device.Model}");
                Console.WriteLine($"\t\tSerial: {device.SerialNumber ?? "None"}");
            }
        }
        //
        
        // Unfinished Orders
        Console.WriteLine("Unfinished orders:");
        var unfinishedOrders = context.RepairOrders
            .Where(ro => !ro.IsCompleted)
            .Select(ro => new
            {
                CustomerName = ro.Device.Customer.FullName,
                ro.Device.Brand,
                ro.Device.Model,
                ro.ReportedProblem,
                ro.CreatedOn
            })
            .ToList();

        foreach (var order in unfinishedOrders)
        {
            Console.WriteLine($"\tCustomer: {order.CustomerName}");
            Console.WriteLine($"\tDevice: {order.Brand} {order.Model}");
            Console.WriteLine($"\tProblem: {order.ReportedProblem}");
            Console.WriteLine($"\tDate: {order.CreatedOn}");
            Console.WriteLine();
        }
        //
        
        // Activities and full price
        Console.WriteLine("Activities and full price:");
        var orders = context.RepairOrders
            .Select(ro => new
            {
                ro.Id,
                ro.ReportedProblem,
                Tasks = ro.RepairTasks.Select(t => new
                {
                    t.Description,
                    t.Price
                }).ToList(),
                TotalPrice = ro.RepairTasks.Sum(t => t.Price)
            })
            .ToList();

        foreach (var order in orders)
        {
            Console.WriteLine($"\tOrder ID: {order.Id}");
            Console.WriteLine($"\tProblem: {order.ReportedProblem}");

            foreach (var task in order.Tasks)
            {
                Console.WriteLine($"\t\t{task.Description} - {task.Price:F2}");
            }

            Console.WriteLine($"\tTotal: {order.TotalPrice:F2}");
            Console.WriteLine();
        }
        //
        
        // History of Lenovo ThinkPad T480
        Console.WriteLine("History of Lenovo ThinkPad T480:");
        var history = context.RepairOrders
            .Where(ro =>
                ro.Device.Brand == "Lenovo" &&
                ro.Device.Model == "ThinkPad T480" &&
                ro.Device.SerialNumber == "LT480-001")
            .Select(ro => new
            {
                ro.Id,
                ro.ReportedProblem,
                ro.CreatedOn,
                ro.IsCompleted,
                Tasks = ro.RepairTasks.Select(t => new
                {
                    t.Description,
                    t.Price
                }).ToList(),
                TotalPrice = ro.RepairTasks.Sum(t => t.Price)
            })
            .ToList();

        foreach (var order in history)
        {
            Console.WriteLine($"\tOrder ID: {order.Id}");
            Console.WriteLine($"\tProblem: {order.ReportedProblem}");
            Console.WriteLine($"\tDate: {order.CreatedOn}");
            Console.WriteLine($"\tCompleted: {order.IsCompleted}");

            foreach (var task in order.Tasks)
            {
                Console.WriteLine($"\t\t{task.Description} - {task.Price:F2}");
            }

            Console.WriteLine($"\tTotal: {order.TotalPrice:F2}");
            Console.WriteLine();
        }
    }
}