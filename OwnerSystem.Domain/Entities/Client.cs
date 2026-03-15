using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OwnerSystem.Domain.ValueObjects;

namespace OwnerSystem.Domain.Entities
{
    public class Client
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public Document Number { get; private set; }
        public Guid FactoryId { get; private set; }
        public bool Active { get; private set; }

        public Client(string name, Document number, Guid factoryId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("O nome do cliente é obrigatório.");

            if (factoryId == Guid.Empty)
                throw new ArgumentException("O cliente deve estar obrigatoriamente associado a uma fábrica.");

            Id = Guid.NewGuid();
            Name = name;
            Number = number;
            FactoryId = factoryId;
            Active = true;
        }

        public void Deactivate()
        {
            Active = false;
        }
    }
}