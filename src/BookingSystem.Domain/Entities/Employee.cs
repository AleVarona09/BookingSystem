using System;
using System.Collections.Generic;
using System.Text;
using BookingSystem.Domain.Common;
using BookingSystem.Domain.Enums;

namespace BookingSystem.Domain.Entities;

public class Employee : ITenantOwned
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public Guid BusinessId
    {
        get; set;
    }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public EmployeeRole Role { get; set; } = EmployeeRole.Worker;

    public bool IsActive { get; set; } = true;

    public List<EmployeeService> EmployeeServices { get; set; } = [];

    public List<WorkingHour> WorkingHours { get; set; } = [];

    public List<TimeOff> TimeOffs { get; set; } = [];
}

