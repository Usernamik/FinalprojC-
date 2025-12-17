using AutoService.Services.DTOs;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoService.Services.Services
{
    public class ServiceCatalogServices
    {
        public ServiceCatalogServices() { }

        public void Add(ServiceCatalogDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var entity = new ServiceCatalog
                {
                    ServiceCode = dto.ServiceCode ?? string.Empty,
                    Name = dto.Name ?? string.Empty,
                    Category = dto.Category ?? string.Empty,
                    Description = dto.Description,
                    StandardDurationMinutes = dto.StandardDurationMinutes,
                    BasePrice = dto.BasePrice,
                    IsActive = dto.IsActive
                };
                context.ServiceCatalogs.Add(entity);
                context.SaveChanges();
            }
        }

        public void Update(ServiceCatalogDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var existing = context.ServiceCatalogs.Find(dto.Id);
                if (existing == null) return;
                existing.ServiceCode = dto.ServiceCode ?? string.Empty;
                existing.Name = dto.Name ?? string.Empty;
                existing.Category = dto.Category ?? string.Empty;
                existing.Description = dto.Description;
                existing.StandardDurationMinutes = dto.StandardDurationMinutes;
                existing.BasePrice = dto.BasePrice;
                existing.IsActive = dto.IsActive;
                context.ServiceCatalogs.Update(existing);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var context = new AppDbContext())
            {
                var entity = context.ServiceCatalogs.Find(id);
                if (entity == null) return;
                context.ServiceCatalogs.Remove(entity);
                context.SaveChanges();
            }
        }

        public List<ServiceCatalogDto> GetAll()
        {
            using (var context = new AppDbContext())
            {
                return context.ServiceCatalogs
                    .Select(s => new ServiceCatalogDto
                    {
                        Id = s.ServiceId,
                        ServiceCode = s.ServiceCode,
                        Name = s.Name,
                        Category = s.Category,
                        Description = s.Description,
                        StandardDurationMinutes = s.StandardDurationMinutes,
                        BasePrice = s.BasePrice,
                        IsActive = s.IsActive
                    })
                    .ToList();
            }
        }

        public ServiceCatalogDto? GetById(int id)
        {
            using (var context = new AppDbContext())
            {
                var s = context.ServiceCatalogs.FirstOrDefault(x => x.ServiceId == id);
                if (s == null) return null;
                return new ServiceCatalogDto
                {
                    Id = s.ServiceId,
                    ServiceCode = s.ServiceCode,
                    Name = s.Name,
                    Category = s.Category,
                    Description = s.Description,
                    StandardDurationMinutes = s.StandardDurationMinutes,
                    BasePrice = s.BasePrice,
                    IsActive = s.IsActive
                };
            }
        }
    }
}
