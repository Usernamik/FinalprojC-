using AutoService.Services.DTOs;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoService.Services.Services
{
    public class PaymentServices
    {
        public PaymentServices() { }

        public void Add(PaymentDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var entity = new Payment
                {
                    OrderId = dto.OrderId,
                    Amount = dto.Amount,
                    PaymentDate = dto.PaymentDate,
                    PaymentMethod = dto.PaymentMethod ?? string.Empty,
                    TransactionNumber = dto.TransactionNumber,
                    ReceivedByManagerId = dto.ReceivedByManagerId,
                    Notes = dto.Notes
                };
                context.Payments.Add(entity);
                context.SaveChanges();
            }
        }

        public void Update(PaymentDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var existing = context.Payments.Find(dto.Id);
                if (existing == null) return;
                existing.OrderId = dto.OrderId;
                existing.Amount = dto.Amount;
                existing.PaymentDate = dto.PaymentDate;
                existing.PaymentMethod = dto.PaymentMethod ?? string.Empty;
                existing.TransactionNumber = dto.TransactionNumber;
                existing.ReceivedByManagerId = dto.ReceivedByManagerId;
                existing.Notes = dto.Notes;
                context.Payments.Update(existing);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var context = new AppDbContext())
            {
                var entity = context.Payments.Find(id);
                if (entity == null) return;
                context.Payments.Remove(entity);
                context.SaveChanges();
            }
        }

        public List<PaymentDto> GetAll()
        {
            using (var context = new AppDbContext())
            {
                return context.Payments
                    .Select(p => new PaymentDto
                    {
                        Id = p.PaymentId,
                        OrderId = p.OrderId,
                        Amount = p.Amount,
                        PaymentDate = p.PaymentDate,
                        PaymentMethod = p.PaymentMethod,
                        TransactionNumber = p.TransactionNumber,
                        ReceivedByManagerId = p.ReceivedByManagerId,
                        Notes = p.Notes
                    })
                    .ToList();
            }
        }

        public PaymentDto? GetById(int id)
        {
            using (var context = new AppDbContext())
            {
                var p = context.Payments.FirstOrDefault(x => x.PaymentId == id);
                if (p == null) return null;
                return new PaymentDto
                {
                    Id = p.PaymentId,
                    OrderId = p.OrderId,
                    Amount = p.Amount,
                    PaymentDate = p.PaymentDate,
                    PaymentMethod = p.PaymentMethod,
                    TransactionNumber = p.TransactionNumber,
                    ReceivedByManagerId = p.ReceivedByManagerId,
                    Notes = p.Notes
                };
            }
        }
    }
}
