using System.Collections.Generic;

namespace DevelopmentChallenge.Data.Classes
{
    public class TextoItaliano : IProveedorTexto
    {
        private static readonly Dictionary<string, string> Textos = new Dictionary<string, string>
        {
            { "lista_vacia", "Lista vuota di forme!" },
            { "encabezado",  "Rapporto sulle forme" },
            { "formas",      "forme" },
            { "perimetro",   "Perimetro" },
            { "cuadrado",    "Quadrato" },
            { "cuadrados",   "Quadrati" },
            { "circulo",     "Cerchio" },
            { "circulos",    "Cerchi" },
            { "triangulo",   "Triangolo" },
            { "triangulos",  "Triangoli" },
            { "trapecio",    "Trapezio" },
            { "trapecios",   "Trapezi" }
        };

        public string ObtenerTexto(string clave) => Textos[clave];
    }
}
