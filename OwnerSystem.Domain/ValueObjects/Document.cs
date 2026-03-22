using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OwnerSystem.Domain.ValueObjects
{
    public class Document
    {
        public string Number { get; private set; }

        public Document(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                throw new ArgumentException("O número do documento não pode ser nulo ou vazio.");

            Number = number;
        }

    }
}