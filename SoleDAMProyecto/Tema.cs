using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using SoleDAMProyecto.Servicios;

namespace SoleDAMProyecto
{
    /// <summary>
    /// Modo noche (el diseño original) y modo día. Todos los colores de las ventanas son recursos
    /// dinámicos "C_RRGGBB" definidos aquí: al cambiar de modo se sustituyen y las ventanas se repintan solas.
    /// El color oscuro original es la clave; el modo día se calcula a partir de él.
    /// </summary>
    public static class Tema
    {
        public static bool EsClaro { get; private set; }

        /// <summary>Se lanza tras cambiar de modo (las ventanas que dibujan en código se vuelven a pintar).</summary>
        public static event Action? TemaCambiado;

        private static readonly string[] Paleta =
        {
            "#000000",
            "#0B0A14",
            "#0E0D1A",
            "#0F0F18",
            "#12241D",
            "#151522",
            "#161426",
            "#191834",
            "#1A1A24",
            "#1B1830",
            "#1B192E",
            "#1B1A4A",
            "#1F1C36",
            "#22A060",
            "#252730",
            "#261116",
            "#26200D",
            "#262738",
            "#2A1520",
            "#2A2B3A",
            "#2B2680",
            "#312E81",
            "#363266",
            "#374151",
            "#3A2429",
            "#4C3F91",
            "#4F46E5",
            "#5E617A",
            "#6366F1",
            "#6B3FA0",
            "#6B7280",
            "#7A7E96",
            "#818CF8",
            "#9C5560",
            "#9CA3AF",
            "#A7F3D0",
            "#C7C9E8",
            "#C98790",
            "#D1D5DB",
            "#E0E7FF",
            "#E14040",
            "#E3A1AA",
            "#EAB308",
            "#EF4444",
            "#F87171",
            "#FCA5A5",
            "#FDE68A",
            "#FF9800",
            "#FFC107",
            "#FFFFFF"
        };

        // Colores que no salen bien con el cálculo automático
        private static readonly Dictionary<string, string> Excepciones = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["#0B0A14"] = "#F4F5FA",   // fondo de las ventanas
            ["#000000"] = "#F4F5FA",   // fondo del login
            ["#FFFFFF"] = "#111827"    // texto principal
        };

        public static void Inicializar()
        {
            EsClaro = Almacen.Actual.TemaClaro;
            Aplicar();
        }

        public static void Alternar()
        {
            EsClaro = !EsClaro;
            Almacen.Actual.TemaClaro = EsClaro;
            Almacen.Guardar();
            Aplicar();
            TemaCambiado?.Invoke();
        }

        private static void Aplicar()
        {
            ResourceDictionary recursos = Application.Current.Resources;
            foreach (string hex in Paleta)
                recursos["C_" + hex.Substring(1)] = new SolidColorBrush(Mapear(Convertir(hex)));

            // Texto principal (antes "White")
            recursos["C_Texto"] = new SolidColorBrush(Mapear(Colors.White));
        }

        /// <summary>Pincel para los controles que se dibujan en código: recibe el color del modo noche.</summary>
        public static SolidColorBrush Pincel(string hex) => new SolidColorBrush(Mapear(Convertir(hex)));

        /// <summary>Color del texto principal según el modo actual.</summary>
        public static SolidColorBrush Texto => new SolidColorBrush(Mapear(Colors.White));

        private static Color Convertir(string hex) => (Color)ColorConverter.ConvertFromString(hex);

        /// <summary>Devuelve el color tal cual en modo noche, o su equivalente en modo día.</summary>
        public static Color Mapear(Color c)
        {
            if (!EsClaro) return c;

            string hex = $"#{c.R:X2}{c.G:X2}{c.B:X2}";
            if (Excepciones.TryGetValue(hex, out string? fijo))
                return Convertir(fijo);

            RgbAHsl(c, out double h, out double s, out double l);

            // Colores vivos (verde, rojo, amarillo, morado...): se mantienen, un poco más oscuros para leerse sobre claro.
            // El resto (fondos y textos) invierte su luminosidad.
            if (s >= 0.45 && l >= 0.30 && l <= 0.75)
                l *= 0.88;
            else
            {
                l = 1 - l;
                s *= 0.6;
            }
            return HslARgb(h, s, l);
        }

        private static void RgbAHsl(Color c, out double h, out double s, out double l)
        {
            double r = c.R / 255.0, g = c.G / 255.0, b = c.B / 255.0;
            double max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b));
            l = (max + min) / 2;
            double d = max - min;
            if (d == 0) { h = 0; s = 0; return; }

            s = l > 0.5 ? d / (2 - max - min) : d / (max + min);
            if (max == r) h = ((g - b) / d + (g < b ? 6 : 0)) / 6;
            else if (max == g) h = ((b - r) / d + 2) / 6;
            else h = ((r - g) / d + 4) / 6;
        }

        private static Color HslARgb(double h, double s, double l)
        {
            double r, g, b;
            if (s == 0) r = g = b = l;
            else
            {
                double q = l < 0.5 ? l * (1 + s) : l + s - l * s;
                double p = 2 * l - q;
                r = Canal(p, q, h + 1.0 / 3);
                g = Canal(p, q, h);
                b = Canal(p, q, h - 1.0 / 3);
            }
            return Color.FromRgb((byte)Math.Round(r * 255), (byte)Math.Round(g * 255), (byte)Math.Round(b * 255));
        }

        private static double Canal(double p, double q, double t)
        {
            if (t < 0) t += 1;
            if (t > 1) t -= 1;
            if (t < 1.0 / 6) return p + (q - p) * 6 * t;
            if (t < 1.0 / 2) return q;
            if (t < 2.0 / 3) return p + (q - p) * (2.0 / 3 - t) * 6;
            return p;
        }
    }
}
