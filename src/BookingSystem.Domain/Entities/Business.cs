using System;
using System.Collections.Generic;
using System.Text;
using BookingSystem.Domain.Enums;

namespace BookingSystem.Domain.Entities;

public class Business
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public string Name { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string TimeZone { get; set; } = null!;      // IANA, p. ej. "Europe/Madrid"

    public string CurrencyCode { get; set; } = null!;  // ISO 4217, p. ej. "EUR"

    public ConfirmationMode ConfirmationMode { get; set; } = ConfirmationMode.Automatic;

    public bool RequiresPaymentReference
    {
        get; set;
    }

    public DepositMode DepositMode { get; set; } = DepositMode.None;

    public decimal? DepositValue
    {
        get; set;
    }

    // pudiera ser configurables por negocio.
    public int PendingExpirationHours { get; set; } = 24;
    public int ReminderHoursBefore { get; set; } = 24;

    public bool IsActive { get; set; } = true;

    // calcular anticipo
    public decimal CalculateDeposit( decimal servicePrice ) => DepositMode switch
    {
        DepositMode.None => 0m,
        DepositMode.Fixed => Math.Min( DepositValue ?? 0m, servicePrice ),
        DepositMode.Percentage => Math.Round( servicePrice * ( DepositValue ?? 0m ) / 100m, 2 ),
        DepositMode.FullPrice => servicePrice,
        _ => 0m
    };


}
