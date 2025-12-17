using System;
using System.Collections.Generic;
using System.Linq;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Repositories
{
    public class ReportRepository
    {
        private readonly AppDbContext _context;

        public ReportRepository()
        {
            _context = new AppDbContext();
        }

        public ReportRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IEnumerable<Report> GetAll()
        {
            return _context.Reports
                .AsNoTracking()
                .ToList();
        }

        public Report? GetById(int id)
        {
            return _context.Reports
                .AsNoTracking()
                .FirstOrDefault(r => r.ReportId == id);
        }

        public Report Add(Report report)
        {
            if (report == null) throw new ArgumentNullException(nameof(report));

            _context.Reports.Add(report);
            _context.SaveChanges();
            return report;
        }

        public void Update(Report report)
        {
            if (report == null) throw new ArgumentNullException(nameof(report));

            _context.Reports.Update(report);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.Reports.Find(id);
            if (entity == null) return;

            _context.Reports.Remove(entity);
            _context.SaveChanges();
        }
    }
}
