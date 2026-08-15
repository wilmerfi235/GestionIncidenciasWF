using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDeskDesktop.Domain.Entities;

public class Employee: Person
{
    public string Department { get; private set; }

    public Employee(string name, string department)
       : base(name)
    {
        if (string.IsNullOrWhiteSpace(department))
        {
            throw new ArgumentException(
                "El departamento es obligatorio.",
                nameof(department));
        }

        Department = department;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="department"></param>
    /// <exception cref="ArgumentException"></exception>
    public void ChangeDepartment(string department)
    {
        if (string.IsNullOrWhiteSpace(department))
        {
            throw new ArgumentException(
                "El departamento es obligatorio.",
                nameof(department));
        }

        Department = department;
    }

    private Employee()
    {
        // Constructor utilizado por Entity Framework Core.
    }
}

