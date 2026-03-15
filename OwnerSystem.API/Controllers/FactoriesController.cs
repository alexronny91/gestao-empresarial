using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using OwnerSystem.Application.DTOs;
using OwnerSystem.Application.UseCases;
using OwnerSystem.Domain.Repositories;

namespace OwnerSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FactoriesController : ControllerBase
    {
        private readonly FactoryRegisterUseCase _factoryRegisterUseCase;
        private readonly IFactoryRepository _factoryRepository;

        public FactoriesController(
            FactoryRegisterUseCase factoryRegisterUseCase,
            IFactoryRepository factoryRepository)
        {
            _factoryRegisterUseCase = factoryRegisterUseCase;
            _factoryRepository = factoryRepository;
        }

        [HttpPost]
        public async Task<IActionResult> RegisterFactory([FromBody] FactoryRegisterInput input)
        {
            var idGerado = await _factoryRegisterUseCase.ExecuteAsync(input);

            return CreatedAtAction(nameof(Consult), new { id = idGerado }, new { Id = idGerado });
        }

        [HttpGet]
        public async Task<IActionResult> Consult()
        {
            var factories = await _factoryRepository.GetAllAsync();
            return Ok(factories);
        }
    }
}