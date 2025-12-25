using FlightAlert.Domain.Exceptions;

namespace FlightAlert.Domain.ValueObjects
{
    public class AirportCode
    {
        public string Value { get; }

        public AirportCode(string value)
        {
            if (string.IsNullOrEmpty(value)) 
            { 
                throw new DomainException("O código do aeroporto é obrigatório.");
            }

            if (value.Length != 3) 
            {
                throw new DomainException("O código do aeroporto precisa ter 3 letras.");
            }

            Value = value.ToUpper();
        }

        public static AirportCode From(string value)
        {
            return new AirportCode(value);
        }

        public override string ToString() => Value;
    }
}
