using System.Collections.Generic;

namespace DevelopmentChallenge.Data.Classes
{
    public class TextoIngles : IProveedorTexto
    {
        private static readonly Dictionary<string, string> Textos = new Dictionary<string, string>
        {
            { "lista_vacia", "Empty list of shapes!" },
            { "encabezado",  "Shapes report" },
            { "formas",      "shapes" },
            { "perimetro",   "Perimeter" },
            { "cuadrado",    "Square" },
            { "cuadrados",   "Squares" },
            { "circulo",     "Circle" },
            { "circulos",    "Circles" },
            { "triangulo",   "Triangle" },
            { "triangulos",  "Triangles" },
            { "trapecio",    "Trapezoid" },
            { "trapecios",   "Trapezoids" }
        };

        public string ObtenerTexto(string clave) => Textos[clave];
    }
}
