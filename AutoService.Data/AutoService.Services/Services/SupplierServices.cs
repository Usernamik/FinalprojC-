using AutoService.Services.DTOs;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoService.Services.Services
{
    public class SupplierServices
    {
        public SupplierServices() { }

        public void Add(SupplierDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var entity = new Supplier
                {
                    Name = dto.Name ?? string.Empty,
                    ContactPerson = dto.ContactPerson,
                    Phone = dto.Phone ?? string.Empty,
                    Email = dto.Email,
                    Address = dto.Address,
                    PaymentTerms = dto.PaymentTerms
                };
                context.Suppliers.Add(entity);
                context.SaveChanges();
            }
        }

        public void Update(SupplierDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var existing = context.Suppliers.Find(dto.Id);
                if (existing == null) return;
                existing.Name = dto.Name ?? string.Empty;
                existing.ContactPerson = dto.ContactPerson;
                existing.Phone = dto.Phone ?? string.Empty;
                existing.Email = dto.Email;
                existing.Address = dto.Address;
                existing.PaymentTerms = dto.PaymentTerms;
                context.Suppliers.Update(existing);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var context = new AppDbContext())
            {
                var entity = context.Suppliers.Find(id);
                if (entity == null) return;
                context.Suppliers.Remove(entity);
                context.SaveChanges();
            }
        }

        public List<SupplierDto> GetAll()
        {
            using (var context = new AppDbContext())
            {
                return context.Suppliers
                    .Select(s => new SupplierDto
                    {
                        Id = s.SupplierId,
                        Name = s.Name,
                        ContactPerson = s.ContactPerson,
                        Phone = s.Phone,
                        Email = s.Email,
                        Address = s.Address,
                        PaymentTerms = s.PaymentTerms
                    })
                    .ToList();
            }
        }

        public SupplierDto? GetById(int id)
        {
            using (var context = new AppDbContext())
            {
                var s = context.Suppliers.FirstOrDefault(x => x.SupplierId == id);
                if (s == null) return null;
                return new SupplierDto
                {
                    Id = s.SupplierId,
                    Name = s.Name,
                    ContactPerson = s.ContactPerson,
                    Phone = s.Phone,
                    Email = s.Email,
                    Address = s.Address,
                    PaymentTerms = s.PaymentTerms
                };
            }
        }
    }
}
