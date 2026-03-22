using System;
using OwnerSystem.Application.DTOs;
using OwnerSystem.Domain.Repositories;

namespace OwnerSystem.Application.UseCases;

public class FactoryGetAllUseCase
{
    private readonly IFactoryRepository _factoryRepository;

    public FactoryGetAllUseCase(IFactoryRepository factoryRepository)
    {
        _factoryRepository = factoryRepository;
    }

    public async Task<FactoryGetAll> ExecuteAsync()
    {
        var factories = await _factoryRepository.GetAllAsync();

        var factoryDtos = factories.Select(f => new FactoryGetById
        {
            Id = f.Id,
            Name = f.Name
        });

        return new FactoryGetAll
        {
            Factories = factoryDtos
        };
    }
}
