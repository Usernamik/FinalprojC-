using System;
using System.Collections.Generic;
using System.Linq;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Repositories
{
    public class ExpenseRepository
    {
        private readonly AppDbContext _context;

        public ExpenseRepository()
        {
            _context = new AppDbContext();
        }

        public ExpenseRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IEnumerable<Expense> GetAll()
        {
            return _context.Expenses
                .AsNoTracking()
                .ToList();
        }

        public Expense? GetById(int id)
        {
            return _context.Expenses
                .AsNoTracking()
                .FirstOrDefault(e => e.ExpenseId == id);
        }

        public Expense Add(Expense expense)
        {
            if (expense == null) throw new ArgumentNullException(nameof(expense));

            _context.Expenses.Add(expense);
            _context.SaveChanges();
            return expense;
        }

        public void Update(Expense expense)
        {
            if (expense == null) throw new ArgumentNullException(nameof(expense));

            _context.Expenses.Update(expense);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.Expenses.Find(id);
            if (entity == null) return;

            _context.Expenses.Remove(entity);
            _context.SaveChanges();
        }
    }
}
