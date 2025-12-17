
using System;
using System.Collections.Generic;
using System.Linq;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Repositories;
public class ClientCarRepository
{
    private readonly AppDbContext _context;

    public ClientCarRepository()
    {
        _context = new AppDbContext();
    }

    public ClientCarRepository(AppDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public IEnumerable<ClientCar> GetAll()
    {
        
        {
            return _context.ClientCars
                .AsNoTracking()
                .ToList();
        }
    }

    public ClientCar? GetById(int id)
    {
        return _context.ClientCars
            .AsNoTracking()
            .FirstOrDefault(cc => cc.ClientCarId == id);
    }

    public IEnumerable<ClientCar> GetByClientId(int clientId)
    {
        return _context.ClientCars
            .AsNoTracking()
            .Where(cc => cc.ClientId == clientId)
            .ToList();
    }

    public ClientCar Add(ClientCar clientCar)
    {
        if (clientCar == null) throw new ArgumentNullException(nameof(clientCar));

        _context.ClientCars.Add(clientCar);
        _context.SaveChanges();
        return clientCar;
    }

    public void Update(ClientCar clientCar)
    {
        if (clientCar == null) throw new ArgumentNullException(nameof(clientCar));

        _context.ClientCars.Update(clientCar);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = _context.ClientCars.Find(id);
        if (entity == null) return;

        _context.ClientCars.Remove(entity);
        _context.SaveChanges();
    }
}

