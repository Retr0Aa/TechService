using Microsoft.Extensions.Configuration;
namespace TechService;

internal class Program
{
    static void Main(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Environment.CurrentDirectory)
            .AddJsonFile("appsettings.json")
            .Build();

        var connectionString = config
            .GetConnectionString("DefaultConnection");

        Console.WriteLine(connectionString);
    }
}