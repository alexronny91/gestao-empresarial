using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OwnerSystem.Domain.Entities;
using OwnerSystem.Domain.Repositories;
using OwnerSystem.Infrastructure.Data;

namespace OwnerSystem.Infrastructure.Repositories
{
    public class FactoryRepository : IFactoryRepository
    {
        private readonly OwnerDbContext _context;

        public FactoryRepository(OwnerDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Factory factory)
        {
            await _context.Factories.AddAsync(factory);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Factory>> GetAllAsync()
        {
            return await _context.Factories
                                 .AsNoTracking()
                                 .ToListAsync();
        }
    }
}