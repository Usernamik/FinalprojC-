using AutoService.Services.DTOs;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoService.Services.Services
{
    public class ExpenseServices
    {
        public ExpenseServices() { }

        public void Add(ExpenseDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using var context = new AppDbContext();
            var entity = new Expense
            {
                ExpenseDate = dto.ExpenseDate,
                Category = dto.Category ?? string.Empty,
                Amount = dto.Amount,
                Description = dto.Description ?? string.Empty,
                SupplierId = dto.SupplierId,
                DocumentNumber = dto.DocumentNumber,
                CreatedByManagerId = dto.CreatedByManagerId
            };
            context.Expenses.Add(entity);
            context.SaveChanges();
        }

        public void Update(ExpenseDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using var context = new AppDbContext();
            var existing = context.Expenses.Find(dto.Id);
            if (existing == null) return;
            existing.ExpenseDate = dto.ExpenseDate;
            existing.Category = dto.Category ?? string.Empty;
            existing.Amount = dto.Amount;
            existing.Description = dto.Description ?? string.Empty;
            existing.SupplierId = dto.SupplierId;
            existing.DocumentNumber = dto.DocumentNumber;
            existing.CreatedByManagerId = dto.CreatedByManagerId;
            context.Expenses.Update(existing);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            using var context = new AppDbContext();
            var entity = context.Expenses.Find(id);
            if (entity == null) return;
            context.Expenses.Remove(entity);
            context.SaveChanges();
        }

        public IEnumerable<ExpenseDto> GetAll()
        {
            using var context = new AppDbContext();
            return context.Expenses.AsNoTracking()
                .Select(e => new ExpenseDto
                {
                    Id = e.ExpenseId,
                    ExpenseDate = e.ExpenseDate,
                    Category = e.Category,
                    Amount = e.Amount,
                    Description = e.Description,
                    SupplierId = e.SupplierId,
                    DocumentNumber = e.DocumentNumber,
                    CreatedByManagerId = e.CreatedByManagerId
                })
                .ToList();
        }

        public ExpenseDto? GetById(int id)
        {
            using var context = new AppDbContext();
            var e = context.Expenses.AsNoTracking().FirstOrDefault(x => x.ExpenseId == id);
            if (e == null) return null;
            return new ExpenseDto
            {
                Id = e.ExpenseId,
                ExpenseDate = e.ExpenseDate,
                Category = e.Category,
                Amount = e.Amount,
                Description = e.Description,
                SupplierId = e.SupplierId,
                DocumentNumber = e.DocumentNumber,
                CreatedByManagerId = e.CreatedByManagerId
            };
        }
    }
}
