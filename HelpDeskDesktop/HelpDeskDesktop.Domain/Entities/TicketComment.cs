using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDeskDesktop.Domain.Entities;

public class TicketComment
{
    public int Id { get; private set; }

    public int TicketId { get; private set; }

    public int EmployeeId { get; private set; }

    public string Content { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public Ticket Ticket { get; private set; }

    public Employee Employee { get; private set; }

    private TicketComment()
    {
        // Constructor utilizado por Entity Framework Core.
    }

    public TicketComment(
        int ticketId,
        int employeeId,
        string content)
    {
        if (ticketId <= 0)
        {
            throw new ArgumentException(
                "El ticket no es válido.",
                nameof(ticketId));
        }

        if (employeeId <= 0)
        {
            throw new ArgumentException(
                "El empleado no es válido.",
                nameof(employeeId));
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException(
                "El comentario es obligatorio.",
                nameof(content));
        }

        TicketId = ticketId;
        EmployeeId = employeeId;
        Content = content;
        CreatedAt = DateTime.Now;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="content"></param>
    /// <exception cref="ArgumentException"></exception>
    public void Edit(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException(
                "El comentario es obligatorio.",
                nameof(content));
        }

        Content = content;
    }


}

