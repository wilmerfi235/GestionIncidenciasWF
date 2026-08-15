using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDeskDesktop.Domain.Entities;

public abstract class Person
{
    public int Id { get; protected set; }

    public string Name { get; protected set; }

    protected Person(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "El nombre es obligatorio.",
                nameof(name));
        }

        Name = name;
    }

    protected Person()
    {
        // Constructor utilizado por Entity Framework Core.
    }
}

