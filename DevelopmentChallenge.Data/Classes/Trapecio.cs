using System;

namespace DevelopmentChallenge.Data.Classes
{
    public class Trapecio : FormaGeometrica
    {
        private readonly decimal _baseMayor;
        private readonly decimal _baseMenor;
        private readonly decimal _lado;

        public Trapecio(decimal baseMayor, decimal baseMenor, decimal lado)
        {
            _baseMayor = baseMayor;
            _baseMenor = baseMenor;
            _lado = lado;
        }

        public override string TipoId => "trapecio";

        public override decimal CalcularArea()
        {
            decimal proyeccion = (_baseMayor - _baseMenor) / 2;
            decimal altura = (decimal)Math.Sqrt((double)(_lado * _lado - proyeccion * proyeccion));
            return (_baseMayor + _baseMenor) / 2 * altura;
        }

        public override decimal CalcularPerimetro() => _baseMayor + _baseMenor + 2 * _lado;
    }
}
