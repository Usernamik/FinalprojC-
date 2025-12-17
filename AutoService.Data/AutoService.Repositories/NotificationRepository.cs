using System;
using System.Collections.Generic;
using System.Linq;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Repositories
{
    public class NotificationRepository
    {
        private readonly AppDbContext _context;

        public NotificationRepository()
        {
            _context = new AppDbContext();
        }

        public NotificationRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IEnumerable<Notification> GetAll()
        {
            return _context.Notifications
                .AsNoTracking()
                .ToList();
        }

        public Notification? GetById(int id)
        {
            return _context.Notifications
                .AsNoTracking()
                .FirstOrDefault(n => n.NotificationId == id);
        }

        public Notification Add(Notification notification)
        {
            if (notification == null) throw new ArgumentNullException(nameof(notification));

            _context.Notifications.Add(notification);
            _context.SaveChanges();
            return notification;
        }

        public void Update(Notification notification)
        {
            if (notification == null) throw new ArgumentNullException(nameof(notification));

            _context.Notifications.Update(notification);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.Notifications.Find(id);
            if (entity == null) return;

            _context.Notifications.Remove(entity);
            _context.SaveChanges();
        }
    }
}
