using System;
using System.Collections.Generic;
using System.Linq;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Repositories
{
    public class GarageRepository
    {
        private readonly AppDbContext _context;

        public GarageRepository()
        {
            _context = new AppDbContext();
        }

        public GarageRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IEnumerable<Garage> GetAll()
        {
            return _context.Garages
                .AsNoTracking()
                .ToList();
        }

        public Garage? GetById(int id)
        {
            return _context.Garages
                .AsNoTracking()
                .FirstOrDefault(g => g.GarageId == id);
        }

        public Garage Add(Garage garage)
        {
            if (garage == null) throw new ArgumentNullException(nameof(garage));

            _context.Garages.Add(garage);
            _context.SaveChanges();
            return garage;
        }

        public void Update(Garage garage)
        {
            if (garage == null) throw new ArgumentNullException(nameof(garage));

            _context.Garages.Update(garage);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.Garages.Find(id);
            if (entity == null) return;

            _context.Garages.Remove(entity);
            _context.SaveChanges();
        }
    }
}
