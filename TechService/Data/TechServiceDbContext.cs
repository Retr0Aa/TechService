using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TechService.Models;

namespace TechService.Data;

public class TechServiceDbContext : DbContext
{
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Device> Devices { get; set; }
    public DbSet<RepairOrder> RepairOrders { get; set; }
    public DbSet<RepairTask> RepairTasks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();

        string connectionString = configuration
            .GetConnectionString("DefaultConnection")!;

        optionsBuilder.UseSqlServer(connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().ToTable("Customers");
        modelBuilder.Entity<Device>().ToTable("Devices");
        modelBuilder.Entity<RepairOrder>().ToTable("RepairOrders");
        modelBuilder.Entity<RepairTask>().ToTable("RepairTasks");

        modelBuilder.Entity<RepairTask>()
            .Property(rt => rt.Price)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Device>()
            .HasOne(d => d.Customer)
            .WithMany(c => c.Devices)
            .HasForeignKey(d => d.CustomerId);

        modelBuilder.Entity<RepairOrder>()
            .HasOne(ro => ro.Device)
            .WithMany(d => d.RepairOrders)
            .HasForeignKey(ro => ro.DeviceId);

        modelBuilder.Entity<RepairTask>()
            .HasOne(rt => rt.RepairOrder)
            .WithMany(ro => ro.RepairTasks)
            .HasForeignKey(rt => rt.RepairOrderId);
    }
}