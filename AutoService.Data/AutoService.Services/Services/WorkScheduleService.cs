using AutoService.Services.DTOs;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoService.Services.Services
{
    public class WorkScheduleService
    {
        public WorkScheduleService() { }

        public void Add(WorkScheduleDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var entity = new WorkSchedule
                {
                    ManagerId = dto.ManagerId,
                    MechanicId = dto.MechanicId,
                    Date = dto.Date,
                    ShiftStart = dto.ShiftStart,
                    ShiftEnd = dto.ShiftEnd,
                    IsDayOff = dto.IsDayOff,
                    Notes = dto.Notes
                };
                context.WorkSchedules.Add(entity);
                context.SaveChanges();
            }
        }

        public void Update(WorkScheduleDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var existing = context.WorkSchedules.Find(dto.Id);
                if (existing == null) return;
                existing.ManagerId = dto.ManagerId;
                existing.MechanicId = dto.MechanicId;
                existing.Date = dto.Date;
                existing.ShiftStart = dto.ShiftStart;
                existing.ShiftEnd = dto.ShiftEnd;
                existing.IsDayOff = dto.IsDayOff;
                existing.Notes = dto.Notes;
                context.WorkSchedules.Update(existing);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var context = new AppDbContext())
            {
                var entity = context.WorkSchedules.Find(id);
                if (entity == null) return;
                context.WorkSchedules.Remove(entity);
                context.SaveChanges();
            }
        }

        public List<WorkScheduleDto> GetAll()
        {
            using (var context = new AppDbContext())
            {
                return context.WorkSchedules
                    .Select(w => new WorkScheduleDto
                    {
                        Id = w.WorkScheduleId,
                        ManagerId = w.ManagerId,
                        MechanicId = w.MechanicId,
                        Date = w.Date,
                        ShiftStart = w.ShiftStart,
                        ShiftEnd = w.ShiftEnd,
                        IsDayOff = w.IsDayOff,
                        Notes = w.Notes
                    })
                    .ToList();
            }
        }

        public WorkScheduleDto? GetById(int id)
        {
            using (var context = new AppDbContext())
            {
                var w = context.WorkSchedules.FirstOrDefault(x => x.WorkScheduleId == id);
                if (w == null) return null;
                return new WorkScheduleDto
                {
                    Id = w.WorkScheduleId,
                    ManagerId = w.ManagerId,
                    MechanicId = w.MechanicId,
                    Date = w.Date,
                    ShiftStart = w.ShiftStart,
                    ShiftEnd = w.ShiftEnd,
                    IsDayOff = w.IsDayOff,
                    Notes = w.Notes
                };
            }
        }
    }
}
