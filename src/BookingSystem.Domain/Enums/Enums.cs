using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Domain.Enums;

public enum ConfirmationMode
{
    Automatic, Manual
}

public enum DepositMode
{
    None, Fixed, Percentage, FullPrice
}

public enum EmployeeRole
{
    Manager, Worker
}

public enum AppointmentStatus
{
    Pending, Confirmed, Cancelled, Completed, NoShow, Expired
}

public enum OutboxMessageType
{
    SendReminder, ExpirePendingAppointment, SendConfirmation
}

public enum OutboxStatus
{
    Pending, Processing, Processed, Failed
}