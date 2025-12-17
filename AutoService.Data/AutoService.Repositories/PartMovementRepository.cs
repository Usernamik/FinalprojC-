using System;
using System.Collections.Generic;
using System.Linq;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Repositories
{
    public class PartMovementRepository
    {
        private readonly AppDbContext _context;

        public PartMovementRepository()
        {
            _context = new AppDbContext();
        }

        public PartMovementRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IEnumerable<PartMovement> GetAll()
        {
            return _context.PartMovements
                .AsNoTracking()
                .ToList();
        }

        public PartMovement? GetById(int id)
        {
            return _context.PartMovements
                .AsNoTracking()
                .FirstOrDefault(pm => pm.PartMovementId == id);
        }

        public IEnumerable<PartMovement> GetByPartId(int partId)
        {
            return _context.PartMovements
                .AsNoTracking()
                .Where(pm => pm.PartId == partId)
                .ToList();
        }

        public PartMovement Add(PartMovement partMovement)
        {
            if (partMovement == null) throw new ArgumentNullException(nameof(partMovement));

            _context.PartMovements.Add(partMovement);
            _context.SaveChanges();
            return partMovement;
        }

        public void Update(PartMovement partMovement)
        {
            if (partMovement == null) throw new ArgumentNullException(nameof(partMovement));

            _context.PartMovements.Update(partMovement);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.PartMovements.Find(id);
            if (entity == null) return;

            _context.PartMovements.Remove(entity);
            _context.SaveChanges();
        }
    }
}
