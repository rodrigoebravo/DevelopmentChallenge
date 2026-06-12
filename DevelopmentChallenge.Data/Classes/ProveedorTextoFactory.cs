using System;
using System.Collections.Generic;

namespace DevelopmentChallenge.Data.Classes
{
    public static class ProveedorTextoFactory
    {
        private static readonly Dictionary<int, IProveedorTexto> Proveedores = new Dictionary<int, IProveedorTexto>
        {
            { FormaGeometrica.Castellano, new TextoCastellano() },
            { FormaGeometrica.Ingles,     new TextoIngles() },
            { FormaGeometrica.Italiano,   new TextoItaliano() }
        };

        public static void Registrar(int codigo, IProveedorTexto proveedor)
        {
            Proveedores[codigo] = proveedor;
        }

        public static IProveedorTexto Crear(int idioma)
        {
            IProveedorTexto proveedor;
            if (!Proveedores.TryGetValue(idioma, out proveedor))
                throw new ArgumentOutOfRangeException("idioma", "Idioma no soportado");
            return proveedor;
        }
    }
}
