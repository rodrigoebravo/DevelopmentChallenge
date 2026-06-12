using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DevelopmentChallenge.Data.Classes
{
    public abstract class FormaGeometrica
    {
        public const int Castellano = 1;
        public const int Ingles = 2;
        public const int Italiano = 3;

        public abstract string TipoId { get; }
        public abstract decimal CalcularArea();
        public abstract decimal CalcularPerimetro();

        public virtual string ObtenerNombre(int cantidad, IProveedorTexto proveedor)
            => proveedor.ObtenerTexto(cantidad == 1 ? TipoId : TipoId + "s");

        public static string Imprimir(List<FormaGeometrica> formas, int idioma)
        {
            var proveedor = ProveedorTextoFactory.Crear(idioma);
            var sb = new StringBuilder();

            if (!formas.Any())
            {
                sb.Append($"<h1>{proveedor.ObtenerTexto("lista_vacia")}</h1>");
            }
            else
            {
                sb.Append($"<h1>{proveedor.ObtenerTexto("encabezado")}</h1>");

                var totalFormas = 0;
                var totalArea = 0m;
                var totalPerimetro = 0m;

                foreach (var grupo in formas.GroupBy(f => f.TipoId))
                {
                    var cantidad = grupo.Count();
                    var area = grupo.Sum(f => f.CalcularArea());
                    var perimetro = grupo.Sum(f => f.CalcularPerimetro());
                    var nombre = grupo.First().ObtenerNombre(cantidad, proveedor);

                    sb.Append($"{cantidad} {nombre} | Area {area:#.##} | {proveedor.ObtenerTexto("perimetro")} {perimetro:#.##} <br/>");

                    totalFormas += cantidad;
                    totalArea += area;
                    totalPerimetro += perimetro;
                }

                sb.Append("TOTAL:<br/>");
                sb.Append($"{totalFormas} {proveedor.ObtenerTexto("formas")} ");
                sb.Append($"{proveedor.ObtenerTexto("perimetro")} {totalPerimetro:#.##} ");
                sb.Append($"Area {totalArea:#.##}");
            }

            return sb.ToString();
        }
    }
}
