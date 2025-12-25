using FlightAlert.Domain.Entities;
using FlightAlert.Domain.ValueObjects;
using FlightSentinel.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightAlert.Domain.Interfaces
{
    public interface IFligthAPI
    {
        Task<PriceAlert> GetLowestPriceAsync(CheckPrice check);
    }
}
