using System;
using System.Collections.Generic;
using System.Linq;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Repositories
{
    public class PaymentRepository
    {
        private readonly AppDbContext _context;

        public PaymentRepository()
        {
            _context = new AppDbContext();
        }

        public PaymentRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IEnumerable<Payment> GetAll()
        {
            return _context.Payments
                .AsNoTracking()
                .ToList();
        }

        public Payment? GetById(int id)
        {
            return _context.Payments
                .AsNoTracking()
                .FirstOrDefault(p => p.PaymentId == id);
        }

        public IEnumerable<Payment> GetByOrderId(int orderId)
        {
            return _context.Payments
                .AsNoTracking()
                .Where(p => p.OrderId == orderId)
                .ToList();
        }

        public Payment Add(Payment payment)
        {
            if (payment == null) throw new ArgumentNullException(nameof(payment));

            _context.Payments.Add(payment);
            _context.SaveChanges();
            return payment;
        }

        public void Update(Payment payment)
        {
            if (payment == null) throw new ArgumentNullException(nameof(payment));

            _context.Payments.Update(payment);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.Payments.Find(id);
            if (entity == null) return;

            _context.Payments.Remove(entity);
            _context.SaveChanges();
        }
    }
}
