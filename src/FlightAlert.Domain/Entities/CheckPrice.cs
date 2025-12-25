using FlightAlert.Domain.Enums;
using FlightAlert.Domain.ValueObjects;
using FlightSentinel.Domain.ValueObjects;

namespace FlightAlert.Domain.Entities
{
    public class CheckPrice
    {
        public AirportCode OriginAirport { get; private set; }
        public AirportCode DestinationAirport { get; private set; }

        public DateTime OriginDate { get; private set; }
        public DateTime ReturnDate { get; private set; }

        public decimal MaxPrice { get; private set; }
        public AlertStatus Status { get; private set; }

        public NumberPassengers Passengers { get; set; }
        public CabinClass CabinClass { get; set; }
        public CurrencyCode CurrencyCode { get; set; }
    }
}
