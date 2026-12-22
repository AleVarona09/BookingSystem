using System;
using System.Collections.Generic;
using System.Text;
using BookingSystem.Domain.Common;

namespace BookingSystem.Domain.Entities;

public class EmployeeService : ITenantOwned
{
    public Guid BusinessId
    {
        get; set;
    }

    public Guid EmployeeId
    {
        get; set;
    }

    public Guid ServiceId
    {
        get; set;
    }

    public Employee Employee { get; set; } = null!;

    public Service Service { get; set; } = null!;
}
