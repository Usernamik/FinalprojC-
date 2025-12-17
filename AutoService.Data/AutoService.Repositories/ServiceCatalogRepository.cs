using System;
using System.Collections.Generic;
using System.Linq;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Repositories
{
    public class ServiceCatalogRepository
    {
        private readonly AppDbContext _context;

        public ServiceCatalogRepository()
        {
            _context = new AppDbContext();
        }

        public ServiceCatalogRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IEnumerable<ServiceCatalog> GetAll()
        {
            return _context.ServiceCatalogs
                .AsNoTracking()
                .ToList();
        }

        public ServiceCatalog? GetById(int id)
        {
            return _context.ServiceCatalogs
                .AsNoTracking()
                .FirstOrDefault(s => s.ServiceId == id);
        }

        public ServiceCatalog Add(ServiceCatalog serviceCatalog)
        {
            if (serviceCatalog == null) throw new ArgumentNullException(nameof(serviceCatalog));

            _context.ServiceCatalogs.Add(serviceCatalog);
            _context.SaveChanges();
            return serviceCatalog;
        }

        public void Update(ServiceCatalog serviceCatalog)
        {
            if (serviceCatalog == null) throw new ArgumentNullException(nameof(serviceCatalog));

            _context.ServiceCatalogs.Update(serviceCatalog);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.ServiceCatalogs.Find(id);
            if (entity == null) return;

            _context.ServiceCatalogs.Remove(entity);
            _context.SaveChanges();
        }
    }
}
