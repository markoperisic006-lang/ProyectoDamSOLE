using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace SoleDAMProyecto.Servicios
{
    /// <summary>Datos del profesor tal y como los devuelve POST /api/login (la contraseña nunca viaja de vuelta).</summary>
    public class ProfesorApi
    {
        public string Dni { get; set; } = "";
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Apellidos { get; set; } = "";
        public int Cp { get; set; }
        public string Localidad { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Direccion { get; set; } = "";
        public string Cuerpo { get; set; } = "";
        public string Especialidad { get; set; } = "";
        public string Departamento { get; set; } = "";
    }

    /// <summary>Un bloqueo del calendario (GET /api/bloqueos): rango de fechas + tipo (FESTIVO / BLOQUEADO).</summary>
    public class BloqueoApi
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Tipo { get; set; } = "";
    }

    public class ApiException : Exception
    {
        public ApiException(string mensaje) : base(mensaje) { }
    }

    /// <summary>
    /// Cliente HTTP de la API (Proyecto2Dam). Solo hace PETICIONES a los endpoints que ya existen;
    /// la API no se modifica. Dirección por defecto http://localhost:8080 (cambiable con la
    /// variable de entorno SOLE_API_URL).
    /// </summary>
    public static class ApiCliente
    {
        public static string BaseUrl { get; } =
            (Environment.GetEnvironmentVariable("SOLE_API_URL") ?? "http://localhost:8080").TrimEnd('/');

        private static readonly HttpClient Http = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl + "/"),
            Timeout = TimeSpan.FromSeconds(10)
        };

        private static readonly JsonSerializerOptions Json = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        // ---------------- Login ----------------

        /// <summary>POST /api/login con {codigo, password}. Lanza ApiException con un mensaje listo para mostrar.</summary>
        public static async Task<ProfesorApi> LoginAsync(string codigo, string password)
        {
            try
            {
                using HttpResponseMessage resp = await Http.PostAsJsonAsync("api/login", new { codigo, password }, Json);
                if (!resp.IsSuccessStatusCode)
                    throw new ApiException(await LeerErrorAsync(resp));

                ProfesorApi? profesor = await resp.Content.ReadFromJsonAsync<ProfesorApi>(Json);
                if (profesor == null || string.IsNullOrWhiteSpace(profesor.Dni))
                    throw new ApiException("La API devolvió una respuesta vacía.");
                return profesor;
            }
            catch (Exception ex) when (ex is not ApiException)
            {
                throw new ApiException(Mensaje(ex));
            }
        }

        // ---------------- Profesorado ----------------

        /// <summary>GET /api/profesores (la contraseña nunca viaja).</summary>
        public static async Task<List<ProfesorApi>> ListarProfesoresAsync()
        {
            try
            {
                using HttpResponseMessage resp = await Http.GetAsync("api/profesores");
                if (!resp.IsSuccessStatusCode)
                    throw new ApiException(await LeerErrorAsync(resp));

                return await resp.Content.ReadFromJsonAsync<List<ProfesorApi>>(Json) ?? new List<ProfesorApi>();
            }
            catch (Exception ex) when (ex is not ApiException)
            {
                throw new ApiException(Mensaje(ex));
            }
        }

        // ---------------- Bloqueos del calendario ----------------

        /// <summary>GET /api/bloqueos</summary>
        public static async Task<List<BloqueoApi>> ListarBloqueosAsync()
        {
            try
            {
                using HttpResponseMessage resp = await Http.GetAsync("api/bloqueos");
                if (!resp.IsSuccessStatusCode)
                    throw new ApiException(await LeerErrorAsync(resp));

                using JsonDocument doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
                List<BloqueoApi> lista = new List<BloqueoApi>();
                foreach (JsonElement e in doc.RootElement.EnumerateArray())
                {
                    lista.Add(new BloqueoApi
                    {
                        FechaInicio = LeerFecha(e.GetProperty("fechaInicio")),
                        FechaFin = LeerFecha(e.GetProperty("fechaFin")),
                        Tipo = e.TryGetProperty("tipo", out JsonElement t) && t.ValueKind == JsonValueKind.String
                            ? t.GetString() ?? "" : ""
                    });
                }
                return lista;
            }
            catch (Exception ex) when (ex is not ApiException)
            {
                throw new ApiException(Mensaje(ex));
            }
        }

        /// <summary>POST /api/bloqueos/rango?inicio=..&amp;fin=..&amp;tipo=..  (un solo día = inicio == fin)</summary>
        public static Task BloquearRangoAsync(DateTime inicio, DateTime fin, string tipo) =>
            EnviarAsync(HttpMethod.Post,
                $"api/bloqueos/rango?inicio={Fecha(inicio)}&fin={Fecha(fin)}&tipo={Uri.EscapeDataString(tipo)}");

        /// <summary>DELETE /api/bloqueos/rango?inicio=..&amp;fin=..  (la API recorta o parte los bloqueos que se solapen)</summary>
        public static Task DesbloquearRangoAsync(DateTime inicio, DateTime fin) =>
            EnviarAsync(HttpMethod.Delete, $"api/bloqueos/rango?inicio={Fecha(inicio)}&fin={Fecha(fin)}");

        // ---------------- Auxiliares ----------------

        private static async Task EnviarAsync(HttpMethod metodo, string url)
        {
            try
            {
                using HttpRequestMessage peticion = new HttpRequestMessage(metodo, url);
                using HttpResponseMessage resp = await Http.SendAsync(peticion);
                if (!resp.IsSuccessStatusCode)
                    throw new ApiException(await LeerErrorAsync(resp));
            }
            catch (Exception ex) when (ex is not ApiException)
            {
                throw new ApiException(Mensaje(ex));
            }
        }

        private static string Fecha(DateTime d) => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        /// <summary>Acepta tanto "2026-12-25" como [2026,12,25].</summary>
        private static DateTime LeerFecha(JsonElement e)
        {
            if (e.ValueKind == JsonValueKind.Array)
            {
                int[] p = new int[3];
                int i = 0;
                foreach (JsonElement n in e.EnumerateArray())
                {
                    if (i < 3) p[i++] = n.GetInt32();
                }
                return new DateTime(p[0], p[1], p[2]);
            }
            return DateTime.ParseExact(e.GetString()!.Substring(0, 10), "yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        /// <summary>La API responde los errores como {"error": "mensaje"}.</summary>
        private static async Task<string> LeerErrorAsync(HttpResponseMessage resp)
        {
            try
            {
                using JsonDocument doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
                if (doc.RootElement.ValueKind == JsonValueKind.Object &&
                    doc.RootElement.TryGetProperty("error", out JsonElement err) &&
                    err.ValueKind == JsonValueKind.String)
                    return err.GetString() ?? $"Error {(int)resp.StatusCode}";
            }
            catch
            {
                // cuerpo vacío o no JSON: se usa el código HTTP
            }
            return $"Error {(int)resp.StatusCode} de la API.";
        }

        /// <summary>Mensaje legible para cualquier excepción de red o de la API.</summary>
        public static string Mensaje(Exception ex)
        {
            return ex switch
            {
                ApiException => ex.Message,
                HttpRequestException => $"No se puede conectar con la API ({BaseUrl}). ¿Está arrancada?",
                TaskCanceledException => $"La API ({BaseUrl}) no responde (tiempo agotado).",
                _ => "Error inesperado: " + ex.Message
            };
        }
    }
}
