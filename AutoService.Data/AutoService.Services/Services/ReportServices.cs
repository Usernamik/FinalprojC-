using AutoService.Services.DTOs;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoService.Services.Services
{
    public class ReportServices
    {
        public ReportServices() { }

        public void Add(ReportDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using var context = new AppDbContext();
            var entity = new Report
            {
                ReportType = dto.ReportType ?? string.Empty,
                Title = dto.Title ?? string.Empty,
                PeriodStart = dto.PeriodStart,
                PeriodEnd = dto.PeriodEnd,
                DataJson = dto.DataJson ?? string.Empty,
                FilePath = dto.FilePath,
                CreatedByManagerId = dto.CreatedByManagerId,
                CreatedAt = dto.CreatedAt
            };
            context.Reports.Add(entity);
            context.SaveChanges();
        }

        public void Update(ReportDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using var context = new AppDbContext();
            var existing = context.Reports.Find(dto.Id);
            if (existing == null) return;
            existing.ReportType = dto.ReportType ?? string.Empty;
            existing.Title = dto.Title ?? string.Empty;
            existing.PeriodStart = dto.PeriodStart;
            existing.PeriodEnd = dto.PeriodEnd;
            existing.DataJson = dto.DataJson ?? string.Empty;
            existing.FilePath = dto.FilePath;
            existing.CreatedByManagerId = dto.CreatedByManagerId;
            existing.CreatedAt = dto.CreatedAt;
            context.Reports.Update(existing);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            using var context = new AppDbContext();
            var entity = context.Reports.Find(id);
            if (entity == null) return;
            context.Reports.Remove(entity);
            context.SaveChanges();
        }

        public IEnumerable<ReportDto> GetAll()
        {
            using var context = new AppDbContext();
            return context.Reports.AsNoTracking()
                .Select(r => new ReportDto
                {
                    Id = r.ReportId,
                    ReportType = r.ReportType,
                    Title = r.Title,
                    PeriodStart = r.PeriodStart,
                    PeriodEnd = r.PeriodEnd,
                    DataJson = r.DataJson,
                    FilePath = r.FilePath,
                    CreatedByManagerId = r.CreatedByManagerId,
                    CreatedAt = r.CreatedAt
                })
                .ToList();
        }

        public ReportDto? GetById(int id)
        {
            using var context = new AppDbContext();
            var r = context.Reports.AsNoTracking().FirstOrDefault(x => x.ReportId == id);
            if (r == null) return null;
            return new ReportDto
            {
                Id = r.ReportId,
                ReportType = r.ReportType,
                Title = r.Title,
                PeriodStart = r.PeriodStart,
                PeriodEnd = r.PeriodEnd,
                DataJson = r.DataJson,
                FilePath = r.FilePath,
                CreatedByManagerId = r.CreatedByManagerId,
                CreatedAt = r.CreatedAt
            };
        }
    }
}
