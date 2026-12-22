using System;
using System.Collections.Generic;
using System.Text;
using BookingSystem.Domain.Common;

namespace BookingSystem.Domain.Entities;

public class WorkingHour : ITenantOwned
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

    public DayOfWeek DayOfWeek
    {
        get; set;
    }

    public TimeOnly StartTime
    {
        get; set;
    }

    public TimeOnly EndTime
    {
        get; set;
    }

    public Employee Employee { get; set; } = null!;
}
