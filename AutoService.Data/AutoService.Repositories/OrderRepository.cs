using System;
using System.Collections.Generic;
using System.Linq;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Repositories
{
    public class OrderRepository
    {
        private readonly AppDbContext _context;

        public OrderRepository()
        {
            _context = new AppDbContext();
        }

        public OrderRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IEnumerable<Order> GetAll()
        {
            return _context.Orders
                .AsNoTracking()
                .ToList();
        }

        public Order? GetById(int id)
        {
            return _context.Orders
                .AsNoTracking()
                .FirstOrDefault(o => o.OrderId == id);
        }

        public IEnumerable<Order> GetByClientId(int clientId)
        {
            return _context.Orders
                .AsNoTracking()
                .Where(o => o.ClientId == clientId)
                .ToList();
        }

        public Order Add(Order order)
        {
            if (order == null) throw new ArgumentNullException(nameof(order));

            _context.Orders.Add(order);
            _context.SaveChanges();
            return order;
        }

        public void Update(Order order)
        {
            if (order == null) throw new ArgumentNullException(nameof(order));

            _context.Orders.Update(order);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.Orders.Find(id);
            if (entity == null) return;

            _context.Orders.Remove(entity);
            _context.SaveChanges();
        }
    }
}
