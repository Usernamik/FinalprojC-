using AutoService.Services.DTOs;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoService.Services.Services
{
    public class GarageServices
    {
        public GarageServices() { }

        public void Add(GarageDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var entity = new Garage
                {
                    Name = dto.Name ?? string.Empty,
                    Description = dto.Description,
                    Equipment = dto.Equipment,
                    IsAvailable = dto.IsAvailable,
                    MaxCarsPerDay = dto.MaxCarsPerDay
                };
                context.Garages.Add(entity);
                context.SaveChanges();
            }
        }

        public void Update(GarageDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var existing = context.Garages.Find(dto.Id);
                if (existing == null) return;
                existing.Name = dto.Name ?? string.Empty;
                existing.Description = dto.Description;
                existing.Equipment = dto.Equipment;
                existing.IsAvailable = dto.IsAvailable;
                existing.MaxCarsPerDay = dto.MaxCarsPerDay;
                context.Garages.Update(existing);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var context = new AppDbContext())
            {
                var entity = context.Garages.Find(id);
                if (entity == null) return;
                context.Garages.Remove(entity);
                context.SaveChanges();
            }
        }

        public List<GarageDto> GetAll()
        {
            using (var context = new AppDbContext())
            {
                return context.Garages
                    .Select(g => new GarageDto
                    {
                        Id = g.GarageId,
                        Name = g.Name,
                        Description = g.Description,
                        Equipment = g.Equipment,
                        IsAvailable = g.IsAvailable,
                        MaxCarsPerDay = g.MaxCarsPerDay
                    })
                    .ToList();
            }
        }

        public GarageDto? GetById(int id)
        {
            using (var context = new AppDbContext())
            {
                var g = context.Garages.FirstOrDefault(x => x.GarageId == id);
                if (g == null) return null;
                return new GarageDto
                {
                    Id = g.GarageId,
                    Name = g.Name,
                    Description = g.Description,
                    Equipment = g.Equipment,
                    IsAvailable = g.IsAvailable,
                    MaxCarsPerDay = g.MaxCarsPerDay
                };
            }
        }
    }
}
