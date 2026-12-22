using System;
using System.Collections.Generic;
using System.Text;
using BookingSystem.Domain.Common;
using BookingSystem.Domain.Enums;

namespace BookingSystem.Domain.Entities;
public class OutboxMessage : ITenantOwned
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public Guid BusinessId
    {
        get; set;
    }

    public OutboxMessageType Type
    {
        get; set;
    }

    public string Payload { get; set; } = "{}"; // jsonb en BD

    public DateTimeOffset ScheduledAt
    {
        get; set;
    }

    public OutboxStatus Status { get; set; } = OutboxStatus.Pending;

    public int Attempts
    {
        get; set;
    }

    public string? LastError
    {
        get; set;
    }

    public string? IdempotencyKey
    {
        get; set;
    }

    public DateTimeOffset? ProcessedAt
    {
        get; set;
    }
}