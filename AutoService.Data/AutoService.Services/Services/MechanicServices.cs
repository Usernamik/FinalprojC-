using AutoService.Services.DTOs;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoService.Services.Services
{
    public class MechanicServices
    {
        public MechanicServices() { }

        public void Add(MechanicDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var entity = new Mechanic
                {
                    FullName = dto.FullName ?? string.Empty,
                    Phone = dto.Phone ?? string.Empty,
                    Email = dto.Email,
                    Specialization = dto.Specialization ?? string.Empty,
                    Qualification = dto.Qualification ?? string.Empty,
                    HourlyRate = dto.HourlyRate,
                    IsActive = dto.IsActive,
                    HireDate = dto.HireDate,
                    Notes = dto.Notes
                };
                context.Mechanics.Add(entity);
                context.SaveChanges();
            }
        }

        public void Update(MechanicDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var existing = context.Mechanics.Find(dto.Id);
                if (existing == null) return;
                existing.FullName = dto.FullName ?? string.Empty;
                existing.Phone = dto.Phone ?? string.Empty;
                existing.Email = dto.Email;
                existing.Specialization = dto.Specialization ?? string.Empty;
                existing.Qualification = dto.Qualification ?? string.Empty;
                existing.HourlyRate = dto.HourlyRate;
                existing.IsActive = dto.IsActive;
                existing.HireDate = dto.HireDate;
                existing.Notes = dto.Notes;
                context.Mechanics.Update(existing);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var context = new AppDbContext())
            {
                var entity = context.Mechanics.Find(id);
                if (entity == null) return;
                context.Mechanics.Remove(entity);
                context.SaveChanges();
            }
        }

        public List<MechanicDto> GetAll()
        {
            using (var context = new AppDbContext())
            {
                return context.Mechanics
                    .Select(m => new MechanicDto
                    {
                        Id = m.MechanicId,
                        FullName = m.FullName,
                        Phone = m.Phone,
                        Email = m.Email,
                        Specialization = m.Specialization,
                        Qualification = m.Qualification,
                        HourlyRate = m.HourlyRate,
                        IsActive = m.IsActive,
                        HireDate = m.HireDate,
                        Notes = m.Notes
                    })
                    .ToList();
            }
        }

        public MechanicDto? GetById(int id)
        {
            using (var context = new AppDbContext())
            {
                var m = context.Mechanics.FirstOrDefault(x => x.MechanicId == id);
                if (m == null) return null;
                return new MechanicDto
                {
                    Id = m.MechanicId,
                    FullName = m.FullName,
                    Phone = m.Phone,
                    Email = m.Email,
                    Specialization = m.Specialization,
                    Qualification = m.Qualification,
                    HourlyRate = m.HourlyRate,
                    IsActive = m.IsActive,
                    HireDate = m.HireDate,
                    Notes = m.Notes
                };
            }
        }
    }
}
