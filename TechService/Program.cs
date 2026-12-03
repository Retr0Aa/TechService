using System.Data;
using Microsoft.Extensions.Configuration;
using TechService.Data;
using TechService.Models;

namespace TechService;

internal class Program
{
    static void Main(string[] args)
    {
        TechServiceDbContext context = new TechServiceDbContext();
        
        DatabaseSeeder.SeedDatabase(context);
    }
}