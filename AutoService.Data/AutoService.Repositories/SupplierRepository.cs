using System;
using System.Collections.Generic;
using System.Linq;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Repositories
{
    public class SupplierRepository
    {
        private readonly AppDbContext _context;

        public SupplierRepository()
        {
            _context = new AppDbContext();
        }

        public SupplierRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IEnumerable<Supplier> GetAll()
        {
            return _context.Suppliers
                .AsNoTracking()
                .ToList();
        }

        public Supplier? GetById(int id)
        {
            return _context.Suppliers
                .AsNoTracking()
                .FirstOrDefault(s => s.SupplierId == id);
        }

        public Supplier Add(Supplier supplier)
        {
            if (supplier == null) throw new ArgumentNullException(nameof(supplier));

            _context.Suppliers.Add(supplier);
            _context.SaveChanges();
            return supplier;
        }

        public void Update(Supplier supplier)
        {
            if (supplier == null) throw new ArgumentNullException(nameof(supplier));

            _context.Suppliers.Update(supplier);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.Suppliers.Find(id);
            if (entity == null) return;

            _context.Suppliers.Remove(entity);
            _context.SaveChanges();
        }
    }
}
