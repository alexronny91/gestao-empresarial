using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OwnerSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace OwnerSystem.Infrastructure.Data
{
    public class OwnerDbContext : DbContext
    {
        public OwnerDbContext(DbContextOptions<OwnerDbContext> options) : base(options)
        {

        }

        public DbSet<Factory> Factories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }
    }
}