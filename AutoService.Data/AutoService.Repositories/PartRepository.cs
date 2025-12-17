using System;
using System.Collections.Generic;
using System.Linq;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Repositories
{
    public class PartRepository
    {
        private readonly AppDbContext _context;

        public PartRepository()
        {
            _context = new AppDbContext();
        }

        public PartRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IEnumerable<Part> GetAll()
        {
            return _context.Parts
                .AsNoTracking()
                .ToList();
        }

        public Part? GetById(int id)
        {
            return _context.Parts
                .AsNoTracking()
                .FirstOrDefault(p => p.PartId == id);
        }

        public Part Add(Part part)
        {
            if (part == null) throw new ArgumentNullException(nameof(part));

            _context.Parts.Add(part);
            _context.SaveChanges();
            return part;
        }

        public void Update(Part part)
        {
            if (part == null) throw new ArgumentNullException(nameof(part));

            _context.Parts.Update(part);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.Parts.Find(id);
            if (entity == null) return;

            _context.Parts.Remove(entity);
            _context.SaveChanges();
        }
    }
}
