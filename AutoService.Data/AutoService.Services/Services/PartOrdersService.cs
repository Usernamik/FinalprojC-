using AutoService.Services.DTOs;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoService.Services.Services
{
    public class PartOrdersService
    {
        public PartOrdersService() { }

        public void Add(PartOrderDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var entity = new OrderPart
                {
                    OrderId = dto.OrderId,
                    PartId = dto.PartId,
                    Quantity = dto.Quantity,
                    UnitPrice = dto.UnitPrice
                };
                context.OrderParts.Add(entity);
                context.SaveChanges();
            }
        }

        public void Update(PartOrderDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var existing = context.OrderParts.Find(dto.Id);
                if (existing == null) return;
                existing.OrderId = dto.OrderId;
                existing.PartId = dto.PartId;
                existing.Quantity = dto.Quantity;
                existing.UnitPrice = dto.UnitPrice;
                context.OrderParts.Update(existing);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var context = new AppDbContext())
            {
                var entity = context.OrderParts.Find(id);
                if (entity == null) return;
                context.OrderParts.Remove(entity);
                context.SaveChanges();
            }
        }

        public List<PartOrderDto> GetAll()
        {
            using (var context = new AppDbContext())
            {
                return context.OrderParts
                    .Select(op => new PartOrderDto
                    {
                        Id = op.OrderPartId,
                        OrderId = op.OrderId,
                        PartId = op.PartId,
                        Quantity = op.Quantity,
                        UnitPrice = op.UnitPrice
                    })
                    .ToList();
            }
        }

        public PartOrderDto? GetById(int id)
        {
            using (var context = new AppDbContext())
            {
                var op = context.OrderParts.FirstOrDefault(x => x.OrderPartId == id);
                if (op == null) return null;
                return new PartOrderDto
                {
                    Id = op.OrderPartId,
                    OrderId = op.OrderId,
                    PartId = op.PartId,
                    Quantity = op.Quantity,
                    UnitPrice = op.UnitPrice
                };
            }
        }
    }
}
