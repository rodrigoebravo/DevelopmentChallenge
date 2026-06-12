using System.Collections.Generic;

namespace DevelopmentChallenge.Data.Classes
{
    public class TextoCastellano : IProveedorTexto
    {
        private static readonly Dictionary<string, string> Textos = new Dictionary<string, string>
        {
            { "lista_vacia", "Lista vacía de formas!" },
            { "encabezado",  "Reporte de Formas" },
            { "formas",      "formas" },
            { "perimetro",   "Perimetro" },
            { "cuadrado",    "Cuadrado" },
            { "cuadrados",   "Cuadrados" },
            { "circulo",     "Círculo" },
            { "circulos",    "Círculos" },
            { "triangulo",   "Triángulo" },
            { "triangulos",  "Triángulos" },
            { "trapecio",    "Trapecio" },
            { "trapecios",   "Trapecios" }
        };

        public string ObtenerTexto(string clave) => Textos[clave];
    }
}
