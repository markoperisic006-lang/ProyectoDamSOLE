using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SoleDAMProyecto.Servicios
{
    /// <summary>Lo que se guarda en el equipo: preferencia de tema y solicitudes de días.</summary>
    public class DatosLocales
    {
        public bool TemaClaro { get; set; }
        public List<SolicitudProfesor> Solicitudes { get; set; } = new List<SolicitudProfesor>();
    }

    /// <summary>
    /// Guardado local en %AppData%\SoleDAMProyecto\datos.json.
    /// La API actual no tiene endpoints para las solicitudes (la entidad MoscosoSolicitudes no tiene
    /// controller), así que se guardan aquí para que no se pierdan al cerrar la aplicación.
    /// </summary>
    public static class Almacen
    {
        private static readonly string Ruta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SoleDAMProyecto", "datos.json");

        private static readonly JsonSerializerOptions Opciones = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        private static DatosLocales? _actual;

        public static DatosLocales Actual => _actual ??= Cargar();

        private static DatosLocales Cargar()
        {
            try
            {
                if (File.Exists(Ruta))
                    return JsonSerializer.Deserialize<DatosLocales>(File.ReadAllText(Ruta), Opciones) ?? new DatosLocales();
            }
            catch
            {
                // archivo dañado: se empieza de cero
            }
            return new DatosLocales();
        }

        public static void Guardar()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Ruta)!);
                File.WriteAllText(Ruta, JsonSerializer.Serialize(Actual, Opciones));
            }
            catch
            {
                // si no se puede escribir, la app sigue funcionando con los datos en memoria
            }
        }
    }
}
