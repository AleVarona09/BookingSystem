using System;
using System.Collections.Generic;
using System.Text;
using BookingSystem.Domain.Common;

namespace BookingSystem.Domain.Entities;

public class TimeOff : ITenantOwned
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public Guid BusinessId
    {
        get; set;
    }

    public Guid EmployeeId
    {
        get; set;
    }

    public DateTimeOffset StartsAt
    {
        get; set;
    }

    public DateTimeOffset EndsAt
    {
        get; set;
    }

    public string? Reason
    {
        get; set;
    }

    public Employee Employee { get; set; } = null!;
}
