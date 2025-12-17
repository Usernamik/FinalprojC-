using AutoService.Services.DTOs;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoService.Services.Services
{
    public class ClientService
    {
        public ClientService() { }

        public void Add(ClientDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var entity = new Client
                {
                    FullName = dto.FullName ?? string.Empty,
                    Phone = dto.Phone ?? string.Empty,
                    Email = dto.Email,
                    Address = dto.Address,
                    RegistrationDate = dto.RegistrationDate,
                    Notes = dto.Notes,
                    DiscountPercent = dto.DiscountPercent
                };
                context.Clients.Add(entity);
                context.SaveChanges();
            }
        }

        public void Update(ClientDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            using (var context = new AppDbContext())
            {
                var existing = context.Clients.Find(dto.Id);
                if (existing == null) return;
                existing.FullName = dto.FullName ?? string.Empty;
                existing.Phone = dto.Phone ?? string.Empty;
                existing.Email = dto.Email;
                existing.Address = dto.Address;
                existing.RegistrationDate = dto.RegistrationDate;
                existing.Notes = dto.Notes;
                existing.DiscountPercent = dto.DiscountPercent;
                context.Clients.Update(existing);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var context = new AppDbContext())
            {
                var entity = context.Clients.Find(id);
                if (entity == null) return;
                context.Clients.Remove(entity);
                context.SaveChanges();
            }
        }

        public List<ClientDto> GetAll()
        {
            using (var context = new AppDbContext())
            {
                return context.Clients
                    .Select(c => new ClientDto
                    {
                        Id = c.ClientId,
                        FullName = c.FullName,
                        Phone = c.Phone,
                        Email = c.Email,
                        Address = c.Address,
                        RegistrationDate = c.RegistrationDate,
                        Notes = c.Notes,
                        DiscountPercent = c.DiscountPercent
                    })
                    .ToList();
            }
        }

        public ClientDto? GetById(int id)
        {
            using (var context = new AppDbContext())
            {
                var c = context.Clients.FirstOrDefault(x => x.ClientId == id);
                if (c == null) return null;
                return new ClientDto
                {
                    Id = c.ClientId,
                    FullName = c.FullName,
                    Phone = c.Phone,
                    Email = c.Email,
                    Address = c.Address,
                    RegistrationDate = c.RegistrationDate,
                    Notes = c.Notes,
                    DiscountPercent = c.DiscountPercent
                };
            }
        }
    }
}
