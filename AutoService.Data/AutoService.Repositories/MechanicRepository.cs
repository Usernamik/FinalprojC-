using System;
using System.Collections.Generic;
using System.Linq;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Repositories
{
    public class MechanicRepository
    {
        private readonly AppDbContext _context;

        public MechanicRepository()
        {
            _context = new AppDbContext();
        }

        public MechanicRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IEnumerable<Mechanic> GetAll()
        {
            return _context.Mechanics
                .AsNoTracking()
                .ToList();
        }

        public Mechanic? GetById(int id)
        {
            return _context.Mechanics
                .AsNoTracking()
                .FirstOrDefault(m => m.MechanicId == id);
        }

        public Mechanic Add(Mechanic mechanic)
        {
            if (mechanic == null) throw new ArgumentNullException(nameof(mechanic));

            _context.Mechanics.Add(mechanic);
            _context.SaveChanges();
            return mechanic;
        }

        public void Update(Mechanic mechanic)
        {
            if (mechanic == null) throw new ArgumentNullException(nameof(mechanic));

            _context.Mechanics.Update(mechanic);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.Mechanics.Find(id);
            if (entity == null) return;

            _context.Mechanics.Remove(entity);
            _context.SaveChanges();
        }
    }
}
