using System;
using System.Collections.Generic;
using System.Linq;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Repositories
{
    public class ClientRepository
    {
        private readonly AppDbContext _context;

        public ClientRepository()
        {
            _context = new AppDbContext();
        }

        public ClientRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IEnumerable<Client> GetAll()
        {
            return _context.Clients
                .AsNoTracking()
                .ToList();
        }

        public Client? GetById(int id)
        {
            return _context.Clients
                .AsNoTracking()
                .FirstOrDefault(c => c.ClientId == id);
        }

        public Client Add(Client client)
        {
            if (client == null) throw new ArgumentNullException(nameof(client));

            _context.Clients.Add(client);
            _context.SaveChanges();
            return client;
        }

        public void Update(Client client)
        {
            if (client == null) throw new ArgumentNullException(nameof(client));

            _context.Clients.Update(client);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.Clients.Find(id);
            if (entity == null) return;

            _context.Clients.Remove(entity);
            _context.SaveChanges();
        }
    }
}
