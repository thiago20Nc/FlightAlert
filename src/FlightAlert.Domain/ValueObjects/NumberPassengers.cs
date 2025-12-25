using FlightAlert.Domain.Enums;
using FlightAlert.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightSentinel.Domain.ValueObjects
{
    public class NumberPassengers
    {
        public int Adult { get;}
        public int Child { get; }
        public int Infant { get; }

        public NumberPassengers(int adult, int child, int infant)
        {
            Adult = adult;
            Child = child;
            Infant = infant;

            if ((child < 0) || (infant < 0))
                throw new DomainException("Você deve informar a quantidade.");

            if (adult < 1)
                throw new DomainException("Deve haver ao menos 1 passageiro adulto.");
        }

        public int Total => Adult + Child + Infant;

        public override string ToString() =>
            $"Adultos: {Adult}, Crianças: {Child}, Bebês: {Infant}";
    }
}
