using System;
using System.Globalization;
using System.Linq;
using System.Text;

namespace SoleDAMProyecto.Servicios
{
    /// <summary>Usuario que ha iniciado sesión (lo que devolvió la API en el login).</summary>
    public static class Sesion
    {
        public static ProfesorApi? Profesor { get; private set; }

        public static bool EsDirector { get; private set; }

        public static string Dni => Profesor?.Dni ?? "";

        public static string NombreCompleto 
        {
            get
            {
                if (Profesor == null) return "";
                string n = $"{Profesor.Nombre} {Profesor.Apellidos}".Trim();
                return n.Length > 0 ? n : Profesor.Codigo;
            }
        }

        public static void Iniciar(ProfesorApi profesor)
        {
            Profesor = profesor;
            EsDirector = DeterminarDirector(profesor);
        }

        public static void Cerrar()
        {
            Profesor = null;
            EsDirector = false;
        }

        /// <summary>
        /// La API NO tiene un campo "rol": el tipo de usuario se deduce de los datos del profesor en la
        /// base de datos. Es DIRECTOR si en "cuerpo", "especialidad" o "departamento" aparece la palabra
        /// "director/a" o "dirección" (sin importar mayúsculas ni tildes); en cualquier otro caso es PROFESOR.
        /// Si en tu base de datos el director se marca de otra forma, solo hay que cambiar este método.
        /// </summary>
        private static bool DeterminarDirector(ProfesorApi p)
        {
            string texto = Normalizar($"{p.Cuerpo} {p.Especialidad} {p.Departamento}");
            return texto.Contains("director") || texto.Contains("direccion");
        }

        private static string Normalizar(string s)
        {
            string descompuesto = s.ToLowerInvariant().Normalize(NormalizationForm.FormD);
            return new string(descompuesto
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                .ToArray());
        }
    }
}
