using System;
using System.Collections.Generic;
using System.Text;
using BookingSystem.Domain.Common;
using BookingSystem.Domain.Enums;

namespace BookingSystem.Domain.Entities;

public class Appointment : ITenantOwned
{
    private Appointment()
    {
    } // EF Core

    public Guid Id
    {
        get; private set;
    }

    public Guid BusinessId
    {
        get; private set;
    }

    public Guid EmployeeId
    {
        get; private set;
    }

    public Guid ServiceId
    {
        get; private set;
    }

    public DateTimeOffset StartsAt
    {
        get; private set;
    }

    public DateTimeOffset EndsAt
    {
        get; private set;
    }

    public AppointmentStatus Status
    {
        get; private set;
    }

    public string ServiceName { get; private set; } = null!;

    public int ServiceDurationMinutes
    {
        get; private set;
    }

    public decimal ServicePrice
    {
        get; private set;
    }

    public decimal DepositAmount
    {
        get; private set;
    }

    public string? PaymentReference
    {
        get; private set;
    }
    public string? CustomerNote
    {
        get; private set;
    }

    public string CustomerName { get; private set; } = null!;

    public string CustomerEmail { get; private set; } = null!;

    public string CustomerPhone { get; private set; } = null!;

    // si usuario autenticado se guarda
    public Guid? CustomerUserId
    {
        get; private set;
    }

    public DateTimeOffset? ExpiresAt
    {
        get; private set;
    }

    public DateTimeOffset CreatedAt
    {
        get; private set;
    }

    public DateTimeOffset UpdatedAt
    {
        get; private set;
    }

    public Employee Employee { get; private set; } = null!;

    public Service Service { get; private set; } = null!;

    public static Appointment Create( Business business, Employee employee, Service service, DateTimeOffset startsAt,
        string customerName, string customerEmail, string customerPhone, Guid? customerUserId, string? customerNote,
        string? paymentReference, DateTimeOffset now )
    {
        if ( employee.BusinessId != business.Id || service.BusinessId != business.Id )
            throw new DomainException( "El empleado y el servicio deben pertenecer al negocio." );
        if ( !business.IsActive || !employee.IsActive || !service.IsActive )
            throw new DomainException( "El negocio, el empleado y el servicio deben estar activos." );
        if ( service.DurationMinutes <= 0 )
            throw new DomainException( "El servicio no tiene una duración válida." );
        if ( business.RequiresPaymentReference && string.IsNullOrWhiteSpace( paymentReference ) )
            throw new DomainException( "Este negocio exige una referencia de pago." );

        var manual = business.ConfirmationMode == ConfirmationMode.Manual;

        return new Appointment
        {
            Id = Guid.CreateVersion7(),
            BusinessId = business.Id,
            EmployeeId = employee.Id,
            ServiceId = service.Id,
            StartsAt = startsAt,
            EndsAt = startsAt.AddMinutes( service.DurationMinutes ),
            Status = manual ? AppointmentStatus.Pending : AppointmentStatus.Confirmed,
            ServiceName = service.Name,
            ServiceDurationMinutes = service.DurationMinutes,
            ServicePrice = service.Price,
            DepositAmount = business.CalculateDeposit( service.Price ),
            PaymentReference = paymentReference,
            CustomerNote = customerNote,
            CustomerName = customerName,
            CustomerEmail = customerEmail,
            CustomerPhone = customerPhone,
            CustomerUserId = customerUserId,
            ExpiresAt = manual ? now.AddHours( business.PendingExpirationHours ) : null,
            CreatedAt = now,
            UpdatedAt = now
        };
    }

    public void Confirm( DateTimeOffset now )
    {
        Require( Status == AppointmentStatus.Pending, nameof( Confirm ) );
        Status = AppointmentStatus.Confirmed;
        ExpiresAt = null;
        UpdatedAt = now;
    }

    public void Cancel( DateTimeOffset now )
    {
        Require( Status is AppointmentStatus.Pending or AppointmentStatus.Confirmed, nameof( Cancel ) );
        Status = AppointmentStatus.Cancelled;
        ExpiresAt = null;
        UpdatedAt = now;
    }

    public void Complete( DateTimeOffset now )
    {
        Require( Status == AppointmentStatus.Confirmed, nameof( Complete ) );
        Status = AppointmentStatus.Completed;
        UpdatedAt = now;
    }

    public void MarkNoShow( DateTimeOffset now )
    {
        Require( Status == AppointmentStatus.Confirmed, nameof( MarkNoShow ) );
        Status = AppointmentStatus.NoShow;
        UpdatedAt = now;
    }

    public void Expire( DateTimeOffset now )
    {
        Require( Status == AppointmentStatus.Pending, nameof( Expire ) );
        Status = AppointmentStatus.Expired;
        UpdatedAt = now;
    }

    public void SetPaymentReference( string reference, DateTimeOffset now )
    {
        Require( Status == AppointmentStatus.Pending, nameof( SetPaymentReference ) );
        PaymentReference = reference;
        UpdatedAt = now;
    }

    private void Require( bool condition, string action )
    {
        if ( !condition )
            throw new DomainException( $"No se puede ejecutar '{action}' sobre una cita en estado {Status}." );
    }
}
