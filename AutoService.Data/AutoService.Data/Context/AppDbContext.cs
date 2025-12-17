using AutoService.Data.Extension;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;

namespace AutoServicePro.Core.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() { }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Client> Clients => Set<Client>();
        public DbSet<ClientCar> ClientCars => Set<ClientCar>();
        public DbSet<Manager> Managers => Set<Manager>();
        public DbSet<Mechanic> Mechanics => Set<Mechanic>();
        public DbSet<Garage> Garages => Set<Garage>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<ServiceCatalog> ServiceCatalogs => Set<ServiceCatalog>();
        public DbSet<OrderService> OrderServices => Set<OrderService>();
        public DbSet<Part> Parts => Set<Part>();
        public DbSet<OrderPart> OrderParts => Set<OrderPart>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<PartMovement> PartMovements => Set<PartMovement>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Expense> Expenses => Set<Expense>();
        public DbSet<WorkSchedule> WorkSchedules => Set<WorkSchedule>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<Report> Reports => Set<Report>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=AutoServiceProDbv1;Trusted_Connection=True;MultipleActiveResultSets=true;";
                optionsBuilder.UseSqlServer(connectionString);
            }
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ConfigureModels();

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Order)
                .WithMany(o => o.Payments)
                .HasForeignKey(p => p.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.ReceivedByManager)
                .WithMany()
                .HasForeignKey(p => p.ReceivedByManagerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Client)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.ClientCar)
                .WithMany(cc => cc.Orders)
                .HasForeignKey(o => o.ClientCarId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Manager)
                .WithMany(m => m.CreatedOrders)
                .HasForeignKey(o => o.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Garage)
                .WithMany(g => g.Orders)
                .HasForeignKey(o => o.GarageId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Mechanic)
                .WithMany(me => me.AssignedOrders)
                .HasForeignKey(o => o.MechanicId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}