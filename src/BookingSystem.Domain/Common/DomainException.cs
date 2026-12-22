using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Domain.Common;

//TODO traducir en API 422 para violación de una regla de dominio
public sealed class DomainException( string message ) : Exception( message );