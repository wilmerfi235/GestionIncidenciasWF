using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDeskDesktop.Domain.Entities;

public class Customer: Person
{
    public string Email { get; private set; }

    public Customer(string name, string email)
      : base(name)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException(
                "El email es obligatorio.",
                nameof(email));
        }

        Email = email;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="email"></param>
    /// <exception cref="ArgumentException"></exception>
    public void ChangeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException(
                "El email es obligatorio.",
                nameof(email));
        }

        Email = email;
    }


    private Customer()
    {
        // Constructor utilizado por Entity Framework Core.
    }
}

