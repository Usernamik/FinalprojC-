using System;
using System.Collections.Generic;
using System.Linq;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Repositories
{
    public class OrderServiceRepository
    {
        private readonly AppDbContext _context;

        public OrderServiceRepository()
        {
            _context = new AppDbContext();
        }

        public OrderServiceRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IEnumerable<OrderService> GetAll()
        {
            return _context.OrderServices
                .AsNoTracking()
                .ToList();
        }

        public OrderService? GetById(int id)
        {
            return _context.OrderServices
                .AsNoTracking()
                .FirstOrDefault(os => os.OrderServiceId == id);
        }

        public IEnumerable<OrderService> GetByOrderId(int orderId)
        {
            return _context.OrderServices
                .AsNoTracking()
                .Where(os => os.OrderId == orderId)
                .ToList();
        }

        public OrderService Add(OrderService orderService)
        {
            if (orderService == null) throw new ArgumentNullException(nameof(orderService));

            _context.OrderServices.Add(orderService);
            _context.SaveChanges();
            return orderService;
        }

        public void Update(OrderService orderService)
        {
            if (orderService == null) throw new ArgumentNullException(nameof(orderService));

            _context.OrderServices.Update(orderService);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.OrderServices.Find(id);
            if (entity == null) return;

            _context.OrderServices.Remove(entity);
            _context.SaveChanges();
        }
    }
}
