using AutoService.Repositories;
using AutoService.Services.DTOs;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoService.Services.Services
{
    public class ClientCarServices
    {
        public ClientCarServices()
        {
        }

        public void Add(ClientCarDto clientCar)
        {
            if (clientCar == null) throw new ArgumentNullException(nameof(clientCar));

            using (var context = new AppDbContext())
            {
                var entity = new ClientCar
                {
                    ClientId = clientCar.ClientId,
                    Brand = clientCar.Brand ?? string.Empty,
                    Model = clientCar.Model ?? string.Empty,
                    Year = clientCar.Year,
                    LicensePlate = clientCar.LicensePlate ?? string.Empty,
                    VIN = clientCar.VIN,
                    Color = clientCar.Color,
                    Mileage = clientCar.Mileage,
                    NextMaintenanceDate = clientCar.NextMaintenanceDate,
                    Notes = clientCar.Notes
                };

                context.ClientCars.Add(entity);
                context.SaveChanges();
            }
        }

        public void Update(ClientCarDto clientCar)
        {
            if (clientCar == null) throw new ArgumentNullException(nameof(clientCar));

            using (var context = new AppDbContext())
            {
                var existing = context.ClientCars.Find(clientCar.Id);
                if (existing == null) return;

                existing.ClientId = clientCar.ClientId;
                existing.Brand = clientCar.Brand ?? string.Empty;
                existing.Model = clientCar.Model ?? string.Empty;
                existing.Year = clientCar.Year;
                existing.LicensePlate = clientCar.LicensePlate ?? string.Empty;
                existing.VIN = clientCar.VIN;
                existing.Color = clientCar.Color;
                existing.Mileage = clientCar.Mileage;
                existing.NextMaintenanceDate = clientCar.NextMaintenanceDate;
                existing.Notes = clientCar.Notes;

                context.ClientCars.Update(existing);
                context.SaveChanges();
            }
        }

        public void Delete(int clientCarId)
        {
            using (var context = new AppDbContext())
            {
                var entity = context.ClientCars.Find(clientCarId);
                if (entity != null)
                {
                    context.ClientCars.Remove(entity);
                    context.SaveChanges();
                }
            }
        }

        public List<ClientCarDto> GetAll()
        {
            using (var context = new AppDbContext())
            {
                return context.ClientCars
                    .Select(cc => new ClientCarDto
                    {
                        Id = cc.ClientCarId,
                        ClientId = cc.ClientId,
                        Brand = cc.Brand,
                        Model = cc.Model,
                        Year = cc.Year,
                        LicensePlate = cc.LicensePlate,
                        VIN = cc.VIN,
                        Color = cc.Color,
                        Mileage = cc.Mileage,
                        NextMaintenanceDate = cc.NextMaintenanceDate,
                        Notes = cc.Notes
                    })
                    .ToList();
            }
        }

        public ClientCarDto? GetById(int id)
        {
            using (var context = new AppDbContext())
            {
                var cc = context.ClientCars
                    .FirstOrDefault(x => x.ClientCarId == id);

                if (cc == null) return null;

                return new ClientCarDto
                {
                    Id = cc.ClientCarId,
                    ClientId = cc.ClientId,
                    Brand = cc.Brand,
                    Model = cc.Model,
                    Year = cc.Year,
                    LicensePlate = cc.LicensePlate,
                    VIN = cc.VIN,
                    Color = cc.Color,
                    Mileage = cc.Mileage,
                    NextMaintenanceDate = cc.NextMaintenanceDate,
                    Notes = cc.Notes
                };
            }
        }

        public void AssignClient(int clientCarId, int clientId)
        {
            using (var context = new AppDbContext())
            {
                var car = context.ClientCars.Find(clientCarId);
                var client = context.Clients.Find(clientId);
                if (car != null && client != null)
                {
                    car.ClientId = clientId;
                    context.SaveChanges();
                }
            }
        }

        public void UnassignClient(int clientCarId)
        {
            using (var context = new AppDbContext())
            {
                var car = context.ClientCars.Find(clientCarId);
                if (car != null)
                {
                    car.ClientId = 0;
                    context.SaveChanges();
                }
            }
        }
    }
}
