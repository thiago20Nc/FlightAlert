using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightAlert.Domain.ValueObjects
{
    public class CurrencyCode
    {
        public string Value { get; }

        public CurrencyCode(string value)
        {
            Value = value;

            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("O código da moeda é obrigatório.");
            }

            if (value.Length != 3)
            {
                throw new ArgumentException("O código da moeda precisa ter 3 letras.");
            }

            Value = value.ToUpper();
        }

        public static CurrencyCode From(string value)
        {
            return new CurrencyCode(value);
        }

        public override string ToString() => Value;
    }
}
