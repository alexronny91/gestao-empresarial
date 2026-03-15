using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OwnerSystem.Domain.Repositories
{
    public interface IFactoryRepository
    {
        Task AddAsync(Entities.Factory factory);

        Task<IEnumerable<Entities.Factory>> GetAllAsync();
    }
}