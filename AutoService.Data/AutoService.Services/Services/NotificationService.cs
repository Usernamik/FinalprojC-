using AutoService.Services.DTOs;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoService.Services.Services
{
    public class NotificationService
    {
        public NotificationService() { }

        public void Add(NotificationDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var entity = new Notification
                {
                    Title = dto.Title ?? string.Empty,
                    Message = dto.Message ?? string.Empty,
                    CreatedAt = dto.CreatedAt,
                    IsRead = dto.IsRead
                };
                context.Notifications.Add(entity);
                context.SaveChanges();
            }
        }

        public void Update(NotificationDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var existing = context.Notifications.Find(dto.Id);
                if (existing == null) return;
                existing.Title = dto.Title ?? string.Empty;
                existing.Message = dto.Message ?? string.Empty;
                existing.CreatedAt = dto.CreatedAt;
                existing.IsRead = dto.IsRead;
                context.Notifications.Update(existing);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var context = new AppDbContext())
            {
                var entity = context.Notifications.Find(id);
                if (entity == null) return;
                context.Notifications.Remove(entity);
                context.SaveChanges();
            }
        }

        public List<NotificationDto> GetAll()
        {
            using (var context = new AppDbContext())
            {
                return context.Notifications
                    .Select(n => new NotificationDto
                    {
                        Id = n.NotificationId,
                        Title = n.Title,
                        Message = n.Message,
                        CreatedAt = n.CreatedAt,
                        IsRead = n.IsRead
                    })
                    .ToList();
            }
        }

        public NotificationDto? GetById(int id)
        {
            using (var context = new AppDbContext())
            {
                var n = context.Notifications.FirstOrDefault(x => x.NotificationId == id);
                if (n == null) return null;
                return new NotificationDto
                {
                    Id = n.NotificationId,
                    Title = n.Title,
                    Message = n.Message,
                    CreatedAt = n.CreatedAt,
                    IsRead = n.IsRead
                };
            }
        }
    }
}
