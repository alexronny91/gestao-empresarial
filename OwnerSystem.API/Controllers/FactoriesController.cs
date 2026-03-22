using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using OwnerSystem.Application.DTOs;
using OwnerSystem.Application.UseCases;

namespace OwnerSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FactoriesController : ControllerBase
    {
        private readonly FactoryRegisterUseCase _factoryRegisterUseCase;
        private readonly FactoryGetAllUseCase _factoryGetAllUseCase;

        public FactoriesController(
            FactoryRegisterUseCase factoryRegisterUseCase,
            FactoryGetAllUseCase factoryGetAllUseCase)
        {
            _factoryRegisterUseCase = factoryRegisterUseCase;
            _factoryGetAllUseCase = factoryGetAllUseCase;
        }

        [HttpPost]
        public async Task<IActionResult> RegisterFactory([FromBody] FactoryRegisterInput input)
        {
            var generatedId = await _factoryRegisterUseCase.ExecuteAsync(input);

            return CreatedAtAction(nameof(Consult), new { id = generatedId }, new { Id = generatedId });
        }

        [HttpGet]
        public async Task<IActionResult> Consult()
        {
            var factories = await _factoryGetAllUseCase.ExecuteAsync();
            return Ok(factories);
        }
    }
}