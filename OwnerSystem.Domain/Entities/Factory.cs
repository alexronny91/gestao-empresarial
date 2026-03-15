using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OwnerSystem.Domain.Entities
{
    public class Factory
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public bool Active { get; private set; }

        public Factory(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("O nome da fábrica é obrigatório.");

            Id = Guid.NewGuid();
            Name = name;
            Active = true;
        }

        public void UpdateName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("O nome da fábrica é obrigatório.");

            Name = newName;
        }

        public void Deactivate()
        {
            Active = false;
        }
    }
}