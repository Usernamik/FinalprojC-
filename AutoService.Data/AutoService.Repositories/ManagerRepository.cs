using System;
using System.Collections.Generic;
using System.Linq;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Repositories
{
    public class ManagerRepository
    {
        private readonly AppDbContext _context;

        public ManagerRepository()
        {
            _context = new AppDbContext();
        }

        public ManagerRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IEnumerable<Manager> GetAll()
        {
            return _context.Managers
                .AsNoTracking()
                .ToList();
        }

        public Manager? GetById(int id)
        {
            return _context.Managers
                .AsNoTracking()
                .FirstOrDefault(m => m.ManagerId == id);
        }

        public Manager Add(Manager manager)
        {
            if (manager == null) throw new ArgumentNullException(nameof(manager));

            _context.Managers.Add(manager);
            _context.SaveChanges();
            return manager;
        }

        public void Update(Manager manager)
        {
            if (manager == null) throw new ArgumentNullException(nameof(manager));

            _context.Managers.Update(manager);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.Managers.Find(id);
            if (entity == null) return;

            _context.Managers.Remove(entity);
            _context.SaveChanges();
        }
    }
}
