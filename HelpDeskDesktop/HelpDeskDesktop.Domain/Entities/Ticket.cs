using HelpDeskDesktop.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDeskDesktop.Domain.Entities;

public class Ticket
{
    public int Id { get; private set; }

    public string Title { get; private set; }

    public string Description { get; private set; }

    public TicketStatus Status { get; private set; }

    public TicketPriority Priority { get; private set; }

    public int CustomerId { get; private set; }

    public int? EmployeeId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? ClosedAt { get; private set; }

    public Customer Customer { get; private set; }

    public Employee? Employee { get; private set; }

    public Ticket(
        string title,
        string description,
        TicketPriority priority,
        int customerId)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(
                "El título es obligatorio.",
                nameof(title));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException(
                "La descripción es obligatoria.",
                nameof(description));
        }

        if (customerId <= 0)
        {
            throw new ArgumentException(
                "El cliente no es válido.",
                nameof(customerId));
        }

        Title = title;
        Description = description;
        Priority = priority;
        CustomerId = customerId;

        Status = TicketStatus.Open;
        CreatedAt = DateTime.Now;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="employeeId"></param>
    /// <exception cref="ArgumentException"></exception>
    public void AssignTo(int employeeId)
    {
        if (employeeId <= 0)
        {
            throw new ArgumentException(
                "El empleado no es válido.",
                nameof(employeeId));
        }

        EmployeeId = employeeId;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="priority"></param>
    public void ChangePriority(TicketPriority priority)
    {
        Priority = priority;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="status"></param>
    public void ChangeStatus(TicketStatus status)
    {
        Status = status;

        if (status == TicketStatus.Closed)
        {
            ClosedAt = DateTime.Now;
        }
        else
        {
            ClosedAt = null;
        }
    }

    private Ticket()
    {
        // Constructor utilizado por Entity Framework Core.
    }



}

