using System;
using System.Collections.Generic;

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
        public string Nombre { get; set; } = "";
        public DateTime Fecha { get; set; }
        public EstadoSolicitud Estado { get; set; } = EstadoSolicitud.Pendiente;

        /// <summary>Motivo del rechazo (vacío si la solicitud no está rechazada).</summary>
        public string Motivo { get; set; } = "";
    }

    /// <summary>
    /// Datos en memoria compartidos entre las ventanas: así lo que se marca en
    /// "Cargar días F/B" o en "Aprobar solicitudes" se conserva al cambiar de pantalla.
    /// </summary>
    public static class DatosCalendario
    {
        /// <summary>Días festivos (se pintan en amarillo).</summary>
        public static HashSet<DateTime> Festivos { get; } = new HashSet<DateTime>();

        /// <summary>Días bloqueados por Dirección (se pintan en rojo).</summary>
        public static HashSet<DateTime> Bloqueados { get; } = new HashSet<DateTime>();

        /// <summary>Solicitudes de todo el profesorado (datos de ejemplo).</summary>
        public static List<SolicitudProfesor> Solicitudes { get; } = new List<SolicitudProfesor>
        {
            new SolicitudProfesor { Nombre = "Ana García",   Fecha = new DateTime(2026, 11, 23), Estado = EstadoSolicitud.Pendiente },
            new SolicitudProfesor { Nombre = "Luis Pérez",   Fecha = new DateTime(2026, 11, 23), Estado = EstadoSolicitud.Pendiente },
            new SolicitudProfesor { Nombre = "María López",  Fecha = new DateTime(2026, 11, 24), Estado = EstadoSolicitud.Aprobada },
            new SolicitudProfesor { Nombre = "Carlos Ruiz",  Fecha = new DateTime(2026, 11, 25), Estado = EstadoSolicitud.Pendiente },
            new SolicitudProfesor { Nombre = "Laura Martín", Fecha = new DateTime(2026, 11, 26), Estado = EstadoSolicitud.Rechazada, Motivo = "Coincide con evaluación trimestral" },
            new SolicitudProfesor { Nombre = "Pedro Sanz",   Fecha = new DateTime(2026, 11, 27), Estado = EstadoSolicitud.Pendiente },
            new SolicitudProfesor { Nombre = "Sara Gil",     Fecha = new DateTime(2026, 11, 30), Estado = EstadoSolicitud.Aprobada },
            new SolicitudProfesor { Nombre = "Javier Mora",  Fecha = new DateTime(2026, 12, 2),  Estado = EstadoSolicitud.Pendiente }
        };
    }
}
