using AutoService.Services.DTOs;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoService.Services.Services
{
    public class ManagerServices
    {
        public ManagerServices() { }

        public void Add(ManagerDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var entity = new Manager
                {
                    FullName = dto.FullName ?? string.Empty,
                    Phone = dto.Phone ?? string.Empty,
                    Email = dto.Email ?? string.Empty,
                    PasswordHash = dto.PasswordHash ?? string.Empty,
                    Role = dto.Role ?? string.Empty,
                    IsActive = dto.IsActive,
                    CreatedAt = dto.CreatedAt
                };
                context.Managers.Add(entity);
                context.SaveChanges();
            }
        }

        public void Update(ManagerDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var existing = context.Managers.Find(dto.Id);
                if (existing == null) return;
                existing.FullName = dto.FullName ?? string.Empty;
                existing.Phone = dto.Phone ?? string.Empty;
                existing.Email = dto.Email ?? string.Empty;
                existing.PasswordHash = dto.PasswordHash ?? string.Empty;
                existing.Role = dto.Role ?? string.Empty;
                existing.IsActive = dto.IsActive;
                existing.CreatedAt = dto.CreatedAt;
                context.Managers.Update(existing);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var context = new AppDbContext())
            {
                var entity = context.Managers.Find(id);
                if (entity == null) return;
                context.Managers.Remove(entity);
                context.SaveChanges();
            }
        }

        public List<ManagerDto> GetAll()
        {
            using (var context = new AppDbContext())
            {
                return context.Managers
                    .Select(m => new ManagerDto
                    {
                        Id = m.ManagerId,
                        FullName = m.FullName,
                        Phone = m.Phone,
                        Email = m.Email,
                        PasswordHash = m.PasswordHash,
                        Role = m.Role,
                        IsActive = m.IsActive,
                        CreatedAt = m.CreatedAt
                    })
                    .ToList();
            }
        }

        public ManagerDto? GetById(int id)
        {
            using (var context = new AppDbContext())
            {
                var m = context.Managers.FirstOrDefault(x => x.ManagerId == id);
                if (m == null) return null;
                return new ManagerDto
                {
                    Id = m.ManagerId,
                    FullName = m.FullName,
                    Phone = m.Phone,
                    Email = m.Email,
                    PasswordHash = m.PasswordHash,
                    Role = m.Role,
                    IsActive = m.IsActive,
                    CreatedAt = m.CreatedAt
                };
            }
        }
    }
}
