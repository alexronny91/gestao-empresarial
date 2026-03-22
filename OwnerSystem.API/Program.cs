using Microsoft.EntityFrameworkCore;
using OwnerSystem.Application.UseCases;
using OwnerSystem.Domain.Repositories;
using OwnerSystem.Infrastructure.Data;
using OwnerSystem.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<OwnerDbContext>(options =>
    options.UseSqlite("Data Source=OwnerSystem.db"));

builder.Services.AddScoped<IFactoryRepository, FactoryRepository>();

builder.Services.AddScoped<FactoryRegisterUseCase>();
builder.Services.AddScoped<FactoryGetAllUseCase>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
