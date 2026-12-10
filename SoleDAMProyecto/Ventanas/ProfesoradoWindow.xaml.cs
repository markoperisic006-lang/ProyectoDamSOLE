using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using SoleDAMProyecto.Servicios;

namespace SoleDAMProyecto.Ventanas
{
    /// <summary>Listado de todo el profesorado registrado (se pide a la API: GET /api/profesores). Solo para Dirección.</summary>
    public partial class ProfesoradoWindow : Window
    {
        // Columnas de la tabla: título, ancho y valor que muestran
        private static readonly (string Titulo, double Ancho, Func<ProfesorApi, string> Valor)[] Columnas =
        {
            ("CÓDIGO",       90,  p => p.Codigo),
            ("NOMBRE",       140, p => p.Nombre),
            ("APELLIDOS",    190, p => p.Apellidos),
            ("DNI",          105, p => p.Dni),
            ("DEPARTAMENTO", 150, p => p.Departamento),
            ("CUERPO",       130, p => p.Cuerpo),
            ("ESPECIALIDAD", 150, p => p.Especialidad),
            ("TELÉFONO",     105, p => p.Telefono),
            ("LOCALIDAD",    120, p => p.Localidad)
        };

        private List<ProfesorApi> _profesores = new List<ProfesorApi>();

        public ProfesoradoWindow()
        {
            InitializeComponent();
            UsuarioNombreLabel.Text = Sesion.NombreCompleto + " · Dirección";
            CabeceraTabla.Child = CrearFila(Columnas.Select(c => c.Titulo).ToArray(), true);
            Loaded += async (_, _) => await CargarAsync();
        }

        private async Task CargarAsync()
        {
            EstadoLabel.Text = "Cargando profesorado...";
            try
            {
                _profesores = (await ApiCliente.ListarProfesoresAsync())
                    .OrderBy(p => p.Apellidos).ThenBy(p => p.Nombre).ToList();
                EstadoLabel.Text = "";
            }
            catch (Exception ex)
            {
                EstadoLabel.Text = ApiCliente.Mensaje(ex);
            }
            Renderizar();
        }

        private void Renderizar()
        {
            FilasPanel.Children.Clear();

            string filtro = Normalizar(BuscarCaja.Text);
            List<ProfesorApi> lista = _profesores.Where(p =>
                filtro.Length == 0 ||
                Normalizar(string.Join(" ", Columnas.Select(c => c.Valor(p)))).Contains(filtro)).ToList();

            foreach (ProfesorApi p in lista)
            {
                Border fila = new Border { Margin = new Thickness(0, 0, 0, 6), Padding = new Thickness(14, 10, 14, 10), CornerRadius = new CornerRadius(10), BorderThickness = new Thickness(1.5) };
                fila.SetResourceReference(Border.BackgroundProperty, "C_161426");
                fila.SetResourceReference(Border.BorderBrushProperty, "C_2A2B3A");
                fila.Child = CrearFila(Columnas.Select(c => c.Valor(p)).ToArray(), false);
                FilasPanel.Children.Add(fila);
            }

            ResumenLabel.Text = _profesores.Count == 0
                ? "Todos los profesores registrados"
                : $"{lista.Count} de {_profesores.Count} profesor(es)";

            if (_profesores.Count > 0 && lista.Count == 0)
                EstadoLabel.Text = "Ningún profesor coincide con la búsqueda.";
            else if (_profesores.Count == 0 && string.IsNullOrEmpty(EstadoLabel.Text))
                EstadoLabel.Text = "Todavía no hay profesores registrados.";
            else if (lista.Count > 0)
                EstadoLabel.Text = "";
        }

        /// <summary>Una fila de la tabla (o su cabecera) con las columnas alineadas.</summary>
        private static Grid CrearFila(string[] textos, bool esCabecera)
        {
            Grid g = new Grid();
            for (int i = 0; i < Columnas.Length; i++)
            {
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Columnas[i].Ancho) });

                TextBlock t = new TextBlock
                {
                    Text = string.IsNullOrWhiteSpace(textos[i]) ? "-" : textos[i],
                    FontSize = esCabecera ? 12 : 14,
                    FontWeight = esCabecera ? FontWeights.Bold : FontWeights.SemiBold,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    Margin = new Thickness(0, 0, 10, 0),
                    VerticalAlignment = VerticalAlignment.Center
                };
                t.SetResourceReference(TextBlock.ForegroundProperty, esCabecera ? "C_9CA3AF" : "C_Texto");
                Grid.SetColumn(t, i);
                g.Children.Add(t);
            }
            return g;
        }

        /// <summary>Minúsculas y sin tildes para que buscar "garcia" encuentre "García".</summary>
        private static string Normalizar(string s)
        {
            string d = (s ?? "").Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            return new string(d.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
        }

        private void BuscarCaja_TextChanged(object sender, TextChangedEventArgs e)
        {
            Renderizar();
        }

        private void VolverInicioBoto_Click(object sender, RoutedEventArgs e)
        {
            HomeWindow home = new HomeWindow();
            home.Show();
            this.Close();
        }
    }
}
