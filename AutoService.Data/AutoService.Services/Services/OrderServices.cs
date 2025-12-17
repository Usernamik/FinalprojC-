using AutoService.Services.DTOs;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoService.Services.Services
{
    public class OrderServices
    {
        public OrderServices() { }

        public void Add(OrderDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var entity = new Order
                {
                    OrderNumber = dto.OrderNumber ?? string.Empty,
                    ClientId = dto.ClientId,
                    ClientCarId = dto.ClientCarId,
                    ManagerId = dto.ManagerId,
                    GarageId = dto.GarageId,
                    MechanicId = dto.MechanicId,
                    Status = dto.Status ?? string.Empty,
                    CreatedAt = dto.CreatedAt,
                    PlannedStart = dto.PlannedStart,
                    ActualStart = dto.ActualStart,
                    ActualEnd = dto.ActualEnd,
                    TotalAmount = dto.TotalAmount,
                    PaidAmount = dto.PaidAmount,
                    DiscountAmount = dto.DiscountAmount,
                    Notes = dto.Notes
                };
                context.Orders.Add(entity);
                context.SaveChanges();
            }
        }

        public void Update(OrderDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var existing = context.Orders.Find(dto.Id);
                if (existing == null) return;
                existing.OrderNumber = dto.OrderNumber ?? string.Empty;
                existing.ClientId = dto.ClientId;
                existing.ClientCarId = dto.ClientCarId;
                existing.ManagerId = dto.ManagerId;
                existing.GarageId = dto.GarageId;
                existing.MechanicId = dto.MechanicId;
                existing.Status = dto.Status ?? string.Empty;
                existing.CreatedAt = dto.CreatedAt;
                existing.PlannedStart = dto.PlannedStart;
                existing.ActualStart = dto.ActualStart;
                existing.ActualEnd = dto.ActualEnd;
                existing.TotalAmount = dto.TotalAmount;
                existing.PaidAmount = dto.PaidAmount;
                existing.DiscountAmount = dto.DiscountAmount;
                existing.Notes = dto.Notes;
                context.Orders.Update(existing);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var context = new AppDbContext())
            {
                var entity = context.Orders.Find(id);
                if (entity == null) return;
                context.Orders.Remove(entity);
                context.SaveChanges();
            }
        }

        public List<OrderDto> GetAll()
        {
            using (var context = new AppDbContext())
            {
                return context.Orders
                    .Select(o => new OrderDto
                    {
                        Id = o.OrderId,
                        OrderNumber = o.OrderNumber,
                        ClientId = o.ClientId,
                        ClientCarId = o.ClientCarId,
                        ManagerId = o.ManagerId,
                        GarageId = o.GarageId,
                        MechanicId = o.MechanicId,
                        Status = o.Status,
                        CreatedAt = o.CreatedAt,
                        PlannedStart = o.PlannedStart,
                        ActualStart = o.ActualStart,
                        ActualEnd = o.ActualEnd,
                        TotalAmount = o.TotalAmount,
                        PaidAmount = o.PaidAmount,
                        DiscountAmount = o.DiscountAmount,
                        Notes = o.Notes
                    })
                    .ToList();
            }
        }

        public OrderDto? GetById(int id)
        {
            using (var context = new AppDbContext())
            {
                var o = context.Orders.FirstOrDefault(x => x.OrderId == id);
                if (o == null) return null;
                return new OrderDto
                {
                    Id = o.OrderId,
                    OrderNumber = o.OrderNumber,
                    ClientId = o.ClientId,
                    ClientCarId = o.ClientCarId,
                    ManagerId = o.ManagerId,
                    GarageId = o.GarageId,
                    MechanicId = o.MechanicId,
                    Status = o.Status,
                    CreatedAt = o.CreatedAt,
                    PlannedStart = o.PlannedStart,
                    ActualStart = o.ActualStart,
                    ActualEnd = o.ActualEnd,
                    TotalAmount = o.TotalAmount,
                    PaidAmount = o.PaidAmount,
                    DiscountAmount = o.DiscountAmount,
                    Notes = o.Notes
                };
            }
        }
    }
}
