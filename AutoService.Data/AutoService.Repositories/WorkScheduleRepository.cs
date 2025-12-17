using System;
using System.Collections.Generic;
using System.Linq;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Repositories
{
    public class WorkScheduleRepository
    {
        private readonly AppDbContext _context;

        public WorkScheduleRepository()
        {
            _context = new AppDbContext();
        }

        public WorkScheduleRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IEnumerable<WorkSchedule> GetAll()
        {
            return _context.WorkSchedules
                .AsNoTracking()
                .ToList();
        }

        public WorkSchedule? GetById(int id)
        {
            return _context.WorkSchedules
                .AsNoTracking()
                .FirstOrDefault(ws => ws.WorkScheduleId == id);
        }

        public WorkSchedule Add(WorkSchedule workSchedule)
        {
            if (workSchedule == null) throw new ArgumentNullException(nameof(workSchedule));

            _context.WorkSchedules.Add(workSchedule);
            _context.SaveChanges();
            return workSchedule;
        }

        public void Update(WorkSchedule workSchedule)
        {
            if (workSchedule == null) throw new ArgumentNullException(nameof(workSchedule));

            _context.WorkSchedules.Update(workSchedule);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.WorkSchedules.Find(id);
            if (entity == null) return;

            _context.WorkSchedules.Remove(entity);
            _context.SaveChanges();
        }
    }
}
