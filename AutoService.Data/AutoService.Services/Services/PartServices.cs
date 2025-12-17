using AutoService.Services.DTOs;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoService.Services.Services
{
    public class PartServices
    {
        public PartServices() { }

        public void Add(PartDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var entity = new Part
                {
                    PartCode = dto.PartCode ?? string.Empty,
                    Name = dto.Name ?? string.Empty,
                    Category = dto.Category ?? string.Empty,
                    Unit = dto.Unit ?? string.Empty,
                    QuantityInStock = dto.QuantityInStock,
                    MinQuantity = dto.MinQuantity,
                    PurchasePrice = dto.PurchasePrice,
                    RetailPrice = dto.RetailPrice,
                    SupplierId = dto.SupplierId,
                    Location = dto.Location
                };
                context.Parts.Add(entity);
                context.SaveChanges();
            }
        }

        public void Update(PartDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var existing = context.Parts.Find(dto.Id);
                if (existing == null) return;
                existing.PartCode = dto.PartCode ?? string.Empty;
                existing.Name = dto.Name ?? string.Empty;
                existing.Category = dto.Category ?? string.Empty;
                existing.Unit = dto.Unit ?? string.Empty;
                existing.QuantityInStock = dto.QuantityInStock;
                existing.MinQuantity = dto.MinQuantity;
                existing.PurchasePrice = dto.PurchasePrice;
                existing.RetailPrice = dto.RetailPrice;
                existing.SupplierId = dto.SupplierId;
                existing.Location = dto.Location;
                context.Parts.Update(existing);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var context = new AppDbContext())
            {
                var entity = context.Parts.Find(id);
                if (entity == null) return;
                context.Parts.Remove(entity);
                context.SaveChanges();
            }
        }

        public List<PartDto> GetAll()
        {
            using (var context = new AppDbContext())
            {
                return context.Parts
                    .Select(p => new PartDto
                    {
                        Id = p.PartId,
                        PartCode = p.PartCode,
                        Name = p.Name,
                        Category = p.Category,
                        Unit = p.Unit,
                        QuantityInStock = p.QuantityInStock,
                        MinQuantity = p.MinQuantity,
                        PurchasePrice = p.PurchasePrice,
                        RetailPrice = p.RetailPrice,
                        SupplierId = p.SupplierId,
                        Location = p.Location
                    })
                    .ToList();
            }
        }

        public PartDto? GetById(int id)
        {
            using (var context = new AppDbContext())
            {
                var p = context.Parts.FirstOrDefault(x => x.PartId == id);
                if (p == null) return null;
                return new PartDto
                {
                    Id = p.PartId,
                    PartCode = p.PartCode,
                    Name = p.Name,
                    Category = p.Category,
                    Unit = p.Unit,
                    QuantityInStock = p.QuantityInStock,
                    MinQuantity = p.MinQuantity,
                    PurchasePrice = p.PurchasePrice,
                    RetailPrice = p.RetailPrice,
                    SupplierId = p.SupplierId,
                    Location = p.Location
                };
            }
        }
    }
}
