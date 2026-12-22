using System;
using System.Collections.Generic;
using System.Text;
using BookingSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingSystem.Infrastructure.Persistence.Configurations;

// Nombres de tabla y columna en snake_case (UseSnakeCaseNamingConvention en el DI).
// Los enums se guardan como texto: el EXCLUDE posterior filtra con status IN ('Pending','Confirmed').

internal sealed class BusinessConfiguration : IEntityTypeConfiguration<Business>
{
    public void Configure( EntityTypeBuilder<Business> b )
    {
        b.ToTable( "businesses" );
        b.HasKey( x => x.Id );
        b.Property( x => x.Id ).ValueGeneratedNever();
        b.Property( x => x.Name ).HasMaxLength( 200 ).IsRequired();
        b.Property( x => x.Slug ).HasMaxLength( 100 ).IsRequired();
        b.HasIndex( x => x.Slug ).IsUnique();
        b.Property( x => x.TimeZone ).HasMaxLength( 64 ).IsRequired();
        b.Property( x => x.CurrencyCode ).HasMaxLength( 3 ).IsRequired();
        b.Property( x => x.ConfirmationMode ).HasConversion<string>().HasMaxLength( 20 );
        b.Property( x => x.DepositMode ).HasConversion<string>().HasMaxLength( 20 );
        b.Property( x => x.DepositValue ).HasPrecision( 12, 2 );
    }
}

internal sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure( EntityTypeBuilder<Employee> b )
    {
        b.ToTable( "employees" );
        b.HasKey( x => x.Id );
        b.Property( x => x.Id ).ValueGeneratedNever();
        b.Property( x => x.Name ).HasMaxLength( 200 ).IsRequired();
        b.Property( x => x.Email ).HasMaxLength( 320 ).IsRequired();
        b.Property( x => x.Role ).HasConversion<string>().HasMaxLength( 20 );
        b.HasIndex( x => x.BusinessId );
        b.HasAlternateKey( x => new { x.BusinessId, x.Id } );
        b.HasOne<Business>().WithMany().HasForeignKey( x => x.BusinessId ).OnDelete( DeleteBehavior.Restrict );
    }
}

internal sealed class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure( EntityTypeBuilder<Service> b )
    {
        b.ToTable( "services" );
        b.HasKey( x => x.Id );
        b.Property( x => x.Id ).ValueGeneratedNever();
        b.Property( x => x.Name ).HasMaxLength( 200 ).IsRequired();
        b.Property( x => x.Price ).HasPrecision( 12, 2 );
        b.HasIndex( x => x.BusinessId );
        b.HasAlternateKey( x => new { x.BusinessId, x.Id } );
        b.HasOne<Business>().WithMany().HasForeignKey( x => x.BusinessId ).OnDelete( DeleteBehavior.Restrict );
    }
}

internal sealed class EmployeeServiceConfiguration : IEntityTypeConfiguration<EmployeeService>
{
    public void Configure( EntityTypeBuilder<EmployeeService> b )
    {
        b.ToTable( "employee_services" );
        b.HasKey( x => new { x.EmployeeId, x.ServiceId } );
        b.HasIndex( x => x.ServiceId );
        b.HasIndex( x => x.BusinessId );
        b.HasOne<Business>().WithMany().HasForeignKey( x => x.BusinessId ).OnDelete( DeleteBehavior.Restrict );

        b.HasOne( x => x.Employee ).WithMany( e => e.EmployeeServices ).HasForeignKey( x => new { x.BusinessId, x.EmployeeId } )
            .HasPrincipalKey( e => new { e.BusinessId, e.Id } ).OnDelete( DeleteBehavior.Restrict );
        b.HasOne( x => x.Service ).WithMany( s => s.EmployeeServices ).HasForeignKey( x => new { x.BusinessId, x.ServiceId } )
            .HasPrincipalKey( s => new { s.BusinessId, s.Id } ).OnDelete( DeleteBehavior.Restrict );
    }
}

internal sealed class WorkingHourConfiguration : IEntityTypeConfiguration<WorkingHour>
{
    public void Configure( EntityTypeBuilder<WorkingHour> b )
    {
        b.ToTable( "working_hours" );
        b.HasKey( x => x.Id );
        b.Property( x => x.Id ).ValueGeneratedNever();
        b.Property( x => x.DayOfWeek ).HasConversion<string>().HasMaxLength( 10 );
        b.HasIndex( x => new { x.EmployeeId, x.DayOfWeek } );
        b.HasIndex( x => x.BusinessId );
        b.HasOne<Business>().WithMany().HasForeignKey( x => x.BusinessId ).OnDelete( DeleteBehavior.Restrict );
        b.HasOne( x => x.Employee ).WithMany( e => e.WorkingHours ).HasForeignKey( x => new { x.BusinessId, x.EmployeeId } )
            .HasPrincipalKey( e => new { e.BusinessId, e.Id } ).OnDelete( DeleteBehavior.Restrict );
    }
}

internal sealed class TimeOffConfiguration : IEntityTypeConfiguration<TimeOff>
{
    public void Configure( EntityTypeBuilder<TimeOff> b )
    {
        b.ToTable( "time_off" );
        b.HasKey( x => x.Id );
        b.Property( x => x.Id ).ValueGeneratedNever();
        b.Property( x => x.Reason ).HasMaxLength( 500 );
        b.HasIndex( x => new { x.EmployeeId, x.StartsAt } );
        b.HasIndex( x => x.BusinessId );
        b.HasOne<Business>().WithMany().HasForeignKey( x => x.BusinessId ).OnDelete( DeleteBehavior.Restrict );
        b.HasOne( x => x.Employee ).WithMany( e => e.TimeOffs ).HasForeignKey( x => new { x.BusinessId, x.EmployeeId } )
            .HasPrincipalKey( e => new { e.BusinessId, e.Id } ).OnDelete( DeleteBehavior.Restrict );
    }
}

internal sealed class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure( EntityTypeBuilder<Appointment> b )
    {
        b.ToTable( "appointments" );
        b.HasKey( x => x.Id );
        b.Property( x => x.Id ).ValueGeneratedNever();

        b.Property( x => x.Status ).HasConversion<string>().HasMaxLength( 20 );
        b.Property( x => x.ServiceName ).HasMaxLength( 200 ).IsRequired();
        b.Property( x => x.ServicePrice ).HasPrecision( 12, 2 );
        b.Property( x => x.DepositAmount ).HasPrecision( 12, 2 );
        b.Property( x => x.PaymentReference ).HasMaxLength( 200 );
        b.Property( x => x.CustomerNote ).HasMaxLength( 1000 );
        b.Property( x => x.CustomerName ).HasMaxLength( 200 ).IsRequired();
        b.Property( x => x.CustomerEmail ).HasMaxLength( 320 ).IsRequired();
        b.Property( x => x.CustomerPhone ).HasMaxLength( 40 ).IsRequired();

        // Concurrencia optimista (confirmar vs. cancelar a la vez) con la columna de sistema xmin.
        // [Verificar] que la migración generada NO intente crear la columna xmin.
        b.Property<uint>( "xmin" )
            .HasColumnName( "xmin" )
            .HasColumnType( "xid" )
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();

        b.HasIndex( x => new { x.EmployeeId, x.StartsAt } );
        b.HasIndex( x => new { x.BusinessId, x.StartsAt } );

        b.HasOne<Business>().WithMany().HasForeignKey( x => x.BusinessId ).OnDelete( DeleteBehavior.Restrict );
        b.HasOne( x => x.Employee ).WithMany().HasForeignKey( x => new { x.BusinessId, x.EmployeeId } )
            .HasPrincipalKey( e => new { e.BusinessId, e.Id } ).OnDelete( DeleteBehavior.Restrict );
        b.HasOne( x => x.Service ).WithMany().HasForeignKey( x => new { x.BusinessId, x.ServiceId } )
            .HasPrincipalKey( s => new { s.BusinessId, s.Id } ).OnDelete( DeleteBehavior.Restrict );
    }
}

internal sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure( EntityTypeBuilder<OutboxMessage> b )
    {
        b.ToTable( "outbox" );
        b.HasKey( x => x.Id );
        b.Property( x => x.Id ).ValueGeneratedNever();
        b.Property( x => x.Type ).HasConversion<string>().HasMaxLength( 40 );
        b.Property( x => x.Status ).HasConversion<string>().HasMaxLength( 20 );
        b.Property( x => x.Payload ).HasColumnType( "jsonb" ).IsRequired();
        b.Property( x => x.LastError ).HasMaxLength( 2000 );
        b.Property( x => x.IdempotencyKey ).HasMaxLength( 200 );

        // Consulta del worker: pendientes ordenados por fecha programada.
        b.HasIndex( x => new { x.Status, x.ScheduledAt } );
        b.HasIndex( x => new { x.BusinessId, x.IdempotencyKey } )
            .IsUnique()
            .HasFilter( "idempotency_key IS NOT NULL" );

        b.HasOne<Business>().WithMany().HasForeignKey( x => x.BusinessId ).OnDelete( DeleteBehavior.Restrict );
    }
}
