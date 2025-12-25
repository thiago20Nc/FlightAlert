using FlightAlert.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightSentinel.Domain.ValueObjects
{
    public class CabinClass
    {
        public CabinClassType Value { get;}

        public CabinClass(CabinClassType value)
        {
            Value = value;

            if(!Enum.IsDefined(typeof(CabinClassType), value))
            {
                throw new ArgumentException("Esse tipo de cabine é inválido.");
            }

            if(value == null) 
            { 
                throw new ArgumentException("O tipo de cabine é obrigatório.");
            }
        }

        public override string ToString() => $"{Value}";
    }
}
