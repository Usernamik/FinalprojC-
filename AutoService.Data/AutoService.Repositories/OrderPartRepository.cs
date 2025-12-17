using System;
using System.Collections.Generic;
using System.Linq;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Repositories
{
    public class OrderPartRepository
    {
        private readonly AppDbContext _context;

        public OrderPartRepository()
        {
            _context = new AppDbContext();
        }

        public OrderPartRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IEnumerable<OrderPart> GetAll()
        {
            return _context.OrderParts
                .AsNoTracking()
                .ToList();
        }

        public OrderPart? GetById(int id)
        {
            return _context.OrderParts
                .AsNoTracking()
                .FirstOrDefault(op => op.OrderPartId == id);
        }

        public IEnumerable<OrderPart> GetByOrderId(int orderId)
        {
            return _context.OrderParts
                .AsNoTracking()
                .Where(op => op.OrderId == orderId)
                .ToList();
        }

        public OrderPart Add(OrderPart orderPart)
        {
            if (orderPart == null) throw new ArgumentNullException(nameof(orderPart));

            _context.OrderParts.Add(orderPart);
            _context.SaveChanges();
            return orderPart;
        }

        public void Update(OrderPart orderPart)
        {
            if (orderPart == null) throw new ArgumentNullException(nameof(orderPart));

            _context.OrderParts.Update(orderPart);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.OrderParts.Find(id);
            if (entity == null) return;

            _context.OrderParts.Remove(entity);
            _context.SaveChanges();
        }
    }
}
