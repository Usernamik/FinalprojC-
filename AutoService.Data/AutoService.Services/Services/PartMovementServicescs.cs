using AutoService.Services.DTOs;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoService.Services.Services
{
    public class PartMovementServicescs
    {
        public PartMovementServicescs() { }

        public void Add(PartMovementDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var entity = new PartMovement
                {
                    PartId = dto.PartId,
                    Quantity = dto.Quantity,
                    MovementType = dto.MovementType,
                    OrderId = dto.OrderId,
                    ManagerId = dto.ManagerId,
                    MovementDate = dto.MovementDate,
                    Notes = dto.Notes
                };
                context.PartMovements.Add(entity);
                context.SaveChanges();
            }
        }

        public void Update(PartMovementDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var existing = context.PartMovements.Find(dto.Id);
                if (existing == null) return;
                existing.PartId = dto.PartId;
                existing.Quantity = dto.Quantity;
                existing.MovementType = dto.MovementType;
                existing.OrderId = dto.OrderId;
                existing.ManagerId = dto.ManagerId;
                existing.MovementDate = dto.MovementDate;
                existing.Notes = dto.Notes;
                context.PartMovements.Update(existing);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var context = new AppDbContext())
            {
                var entity = context.PartMovements.Find(id);
                if (entity == null) return;
                context.PartMovements.Remove(entity);
                context.SaveChanges();
            }
        }

        public List<PartMovementDto> GetAll()
        {
            using (var context = new AppDbContext())
            {
                return context.PartMovements
                    .Select(pm => new PartMovementDto
                    {
                        Id = pm.PartMovementId,
                        PartId = pm.PartId,
                        Quantity = pm.Quantity,
                        MovementType = pm.MovementType,
                        OrderId = pm.OrderId,
                        ManagerId = pm.ManagerId,
                        MovementDate = pm.MovementDate,
                        Notes = pm.Notes
                    })
                    .ToList();
            }
        }

        public PartMovementDto? GetById(int id)
        {
            using (var context = new AppDbContext())
            {
                var pm = context.PartMovements.FirstOrDefault(x => x.PartMovementId == id);
                if (pm == null) return null;
                return new PartMovementDto
                {
                    Id = pm.PartMovementId,
                    PartId = pm.PartId,
                    Quantity = pm.Quantity,
                    MovementType = pm.MovementType,
                    OrderId = pm.OrderId,
                    ManagerId = pm.ManagerId,
                    MovementDate = pm.MovementDate,
                    Notes = pm.Notes
                };
            }
        }
    }
}
