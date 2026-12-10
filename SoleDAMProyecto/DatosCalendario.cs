using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SoleDAMProyecto.Servicios;

namespace SoleDAMProyecto
{
    /// <summary>Estados posibles de una solicitud de días.</summary>
    public enum EstadoSolicitud
    {
        Pendiente,
        Aprobada,
        Rechazada
    }

    /// <summary>Solicitud de un profesor para un día concreto.</summary>
    public class SolicitudProfesor
    {
        /// <summary>DNI de quien la pidió (sirve para que cada uno vea solo las suyas).</summary>
        public string Dni { get; set; } = "";
        public string Nombre { get; set; } = "";
        public DateTime Fecha { get; set; }
        public EstadoSolicitud Estado { get; set; } = EstadoSolicitud.Pendiente;

        /// <summary>Motivo del rechazo (vacío si la solicitud no está rechazada).</summary>
        public string Motivo { get; set; } = "";
    }

    /// <summary>
    /// Datos compartidos entre las ventanas. Festivos y bloqueados vienen de la API (/api/bloqueos);
    /// las solicitudes se guardan en local porque la API no tiene endpoints para ellas.
    /// </summary>
    public static class DatosCalendario
    {
        public const string TipoFestivo = "FESTIVO";
        public const string TipoBloqueado = "BLOQUEADO";

        /// <summary>Días festivos (se pintan en amarillo).</summary>
        public static HashSet<DateTime> Festivos { get; } = new HashSet<DateTime>();

        /// <summary>Días bloqueados por Dirección (se pintan en rojo).</summary>
        public static HashSet<DateTime> Bloqueados { get; } = new HashSet<DateTime>();

        /// <summary>Solicitudes de todo el profesorado.</summary>
        public static List<SolicitudProfesor> Solicitudes => Almacen.Actual.Solicitudes;

        /// <summary>Solo las solicitudes de un profesor (lo que ve en "Solicitudes").</summary>
        public static List<SolicitudProfesor> SolicitudesDe(string dni) =>
            Solicitudes.Where(s => s.Dni == dni).OrderBy(s => s.Fecha).ToList();

        /// <summary>
        /// Crea una solicitud pendiente por cada día. Si el usuario ya tiene una solicitud
        /// pendiente o aprobada para ese día no se repite. Devuelve cuántas se crearon.
        /// </summary>
        public static int AnadirSolicitudes(IEnumerable<DateTime> fechas, string dni, string nombre)
        {
            int creadas = 0;
            foreach (DateTime f in fechas.Select(d => d.Date).Distinct())
            {
                bool yaPedida = Solicitudes.Any(s => s.Dni == dni && s.Fecha.Date == f &&
                                                     s.Estado != EstadoSolicitud.Rechazada);
                if (yaPedida) continue;

                Solicitudes.Add(new SolicitudProfesor { Dni = dni, Nombre = nombre, Fecha = f });
                creadas++;
            }
            if (creadas > 0) Guardar();
            return creadas;
        }

        public static void Guardar() => Almacen.Guardar();

        /// <summary>Lee los bloqueos de la API y rellena Festivos y Bloqueados. Devuelve un mensaje si falla.</summary>
        public static async Task<string?> CargarCalendarioAsync()
        {
            try
            {
                List<BloqueoApi> bloqueos = await ApiCliente.ListarBloqueosAsync();

                Festivos.Clear();
                Bloqueados.Clear();
                foreach (BloqueoApi b in bloqueos)
                {
                    HashSet<DateTime> destino =
                        string.Equals(b.Tipo, TipoFestivo, StringComparison.OrdinalIgnoreCase) ? Festivos : Bloqueados;

                    for (DateTime d = b.FechaInicio.Date; d <= b.FechaFin.Date; d = d.AddDays(1))
                        destino.Add(d);
                }
                return null;
            }
            catch (Exception ex)
            {
                return ApiCliente.Mensaje(ex);
            }
        }

        /// <summary>Agrupa fechas en rangos de días consecutivos para hacer menos peticiones a la API.</summary>
        public static List<(DateTime Inicio, DateTime Fin)> AgruparRangos(IEnumerable<DateTime> dias)
        {
            List<(DateTime, DateTime)> rangos = new List<(DateTime, DateTime)>();
            DateTime? inicio = null, anterior = null;

            foreach (DateTime d in dias.Select(x => x.Date).Distinct().OrderBy(x => x))
            {
                if (inicio == null) { inicio = anterior = d; continue; }
                if (d == anterior!.Value.AddDays(1)) { anterior = d; continue; }
                rangos.Add((inicio.Value, anterior.Value));
                inicio = anterior = d;
            }
            if (inicio != null) rangos.Add((inicio.Value, anterior!.Value));
            return rangos;
        }
    }
}
