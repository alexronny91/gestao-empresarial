using System;

namespace OwnerSystem.Application.DTOs;

public class FactoryGetAll
{
    public IEnumerable<FactoryGetById> Factories { get; set; }
}
