using System;
using System.Collections.Generic;
using System.Text;
using BookingSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<Business> Businesses
    {
        get;
    }
    DbSet<Employee> Employees
    {
        get;
    }
    DbSet<Service> Services
    {
        get;
    }
    DbSet<EmployeeService> EmployeeServices
    {
        get;
    }
    DbSet<WorkingHour> WorkingHours
    {
        get;
    }
    DbSet<TimeOff> TimeOffs
    {
        get;
    }
    DbSet<Appointment> Appointments
    {
        get;
    }
    DbSet<OutboxMessage> OutboxMessages
    {
        get;
    }

    Task<int> SaveChangesAsync( CancellationToken cancellationToken = default );
}
