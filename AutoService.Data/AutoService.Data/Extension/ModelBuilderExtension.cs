using System;
using System.Collections.Generic;
using System.Text;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Data.Extension
{
    public static class ModelBuilderExtension
    {
        public static void ConfigureModels(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.PaidAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.DiscountAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Client>()
                .Property(c => c.DiscountPercent)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Part>()
                .Property(p => p.QuantityInStock)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Part>()
                .Property(p => p.MinQuantity)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Part>()
                .Property(p => p.PurchasePrice)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Part>()
                .Property(p => p.RetailPrice)
                .HasPrecision(10, 2);

            modelBuilder.Entity<ServiceCatalog>()
                .Property(s => s.BasePrice)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Expense>()
                .Property(e => e.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PartMovement>()
                .Property(pm => pm.Quantity)
                .HasPrecision(10, 2);
        }
    }
}
