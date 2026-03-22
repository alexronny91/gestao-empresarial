using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OwnerSystem.Domain.Repositories;
using OwnerSystem.Application.DTOs;
using OwnerSystem.Domain.Entities;

namespace OwnerSystem.Application.UseCases
{
    public class FactoryRegisterUseCase
    {
        private readonly IFactoryRepository _factoryRepository;

        public FactoryRegisterUseCase(IFactoryRepository factoryRepository)
        {
            _factoryRepository = factoryRepository;
        }

        public async Task<Guid> ExecuteAsync(FactoryRegisterInput input)
        {
            var factory = new Factory(input.Name);

            await _factoryRepository.AddAsync(factory);

            return factory.Id;
        }

    }
}