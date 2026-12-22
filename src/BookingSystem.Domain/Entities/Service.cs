using System;
using System.Collections.Generic;
using System.Text;
using BookingSystem.Domain.Common;

namespace BookingSystem.Domain.Entities;

public class Service : ITenantOwned
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid BusinessId
    {
        get; set;
    }
    public string Name { get; set; } = null!;
    public int DurationMinutes
    {
        get; set;
    }
    public decimal Price
    {
        get; set;
    }
    public bool IsActive { get; set; } = true; // se desactiva, no se borra

    public List<EmployeeService> EmployeeServices { get; set; } = [];
}
