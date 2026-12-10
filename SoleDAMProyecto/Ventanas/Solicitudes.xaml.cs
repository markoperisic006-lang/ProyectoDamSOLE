using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SoleDAMProyecto.Servicios;

namespace SoleDAMProyecto.Ventanas
{
    public partial class Solicitudes : Window
    {
        private class SolicitudItem
        {
            public DateTime Fecha { get; set; }
            public string Estado { get; set; } = "";
            public string Motivo { get; set; } = "-";
        }

        /// <summary>Solo las solicitudes que ha hecho el usuario que ha entrado (da igual que sea profesor o director).</summary>
        private List<SolicitudItem> ObtenerMisSolicitudes()
        {
            return DatosCalendario.SolicitudesDe(Sesion.Dni).Select(s => new SolicitudItem
            {
                Fecha = s.Fecha,
                Estado = s.Estado.ToString(),
                Motivo = string.IsNullOrWhiteSpace(s.Motivo) ? "-" : s.Motivo
            }).ToList();
        }

        public Solicitudes()
        {
            InitializeComponent();
            UsuarioNombreLabel.Text = Sesion.NombreCompleto;
            RenderizarSolicitudes();

            Tema.TemaCambiado += RenderizarSolicitudes;
            Closed += (_, _) => Tema.TemaCambiado -= RenderizarSolicitudes;
        }

        private void Filtro_Changed(object sender, RoutedEventArgs e)
        {
            if (!IsLoaded)
                return;

            RenderizarSolicitudes();
        }

        private void RenderizarSolicitudes()
        {
            ListaSolicitudesPanel.Children.Clear();

            bool verAprobadas = ChkAprobadas.IsChecked == true;
            bool verPendientes = ChkPendientes.IsChecked == true;
            bool verRechazadas = ChkRechazadas.IsChecked == true;

            var filtradas = ObtenerMisSolicitudes().Where(s =>
            {
                if (s.Estado == "Aprobada" && !verAprobadas) return false;
                if (s.Estado == "Pendiente" && !verPendientes) return false;
                if (s.Estado == "Rechazada" && !verRechazadas) return false;
                return true;
            }).ToList();

            ResumenSolicitudesLabel.Text = filtradas.Count == 1
                ? "Mostrando 1 solicitud"
                : $"Mostrando {filtradas.Count} de tus solicitudes";

            if (filtradas.Count == 0)
            {
                Border vacio = new Border
                {
                    Background = Tema.Pincel("#151522"),
                    BorderBrush = Tema.Pincel("#262738"),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(10),
                    Padding = new Thickness(18, 16, 18, 16)
                };
                vacio.Child = new TextBlock
                {
                    Text = "No tienes solicitudes que coincidan con los filtros seleccionados.",
                    Foreground = Tema.Pincel("#9CA3AF"),
                    FontSize = 14
                };
                ListaSolicitudesPanel.Children.Add(vacio);
                return;
            }

            foreach (var item in filtradas)
            {
                string colorHex = item.Estado switch
                {
                    "Aprobada" => "#22A060",
                    "Rechazada" => "#E14040",
                    _ => "#EAB308"
                };

                Brush colorEstado = Tema.Pincel(colorHex);

                Border fila = new Border
                {
                    Background = Tema.Pincel("#151522"),
                    BorderBrush = Tema.Pincel("#262738"),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(10),
                    Padding = new Thickness(18, 12, 18, 12),
                    Margin = new Thickness(0, 0, 0, 10)
                };

                Grid grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(190) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                TextBlock txtFecha = new TextBlock
                {
                    Text = item.Fecha.ToString("d/M/yyyy"),
                    Foreground = Tema.Texto,
                    FontSize = 15,
                    FontWeight = FontWeights.SemiBold,
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetColumn(txtFecha, 0);

                StackPanel panelEstado = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    VerticalAlignment = VerticalAlignment.Center
                };
                panelEstado.Children.Add(new Border
                {
                    Width = 13,
                    Height = 13,
                    CornerRadius = new CornerRadius(7),
                    Background = colorEstado,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 10, 0)
                });
                panelEstado.Children.Add(new TextBlock
                {
                    Text = item.Estado,
                    Foreground = colorEstado,
                    FontSize = 14.5,
                    FontWeight = FontWeights.Bold,
                    VerticalAlignment = VerticalAlignment.Center
                });
                Grid.SetColumn(panelEstado, 1);

                TextBlock txtMotivo = new TextBlock
                {
                    Text = string.IsNullOrWhiteSpace(item.Motivo) ? "-" : item.Motivo,
                    Foreground = Tema.Pincel("#D1D5DB"),
                    FontSize = 14.5,
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetColumn(txtMotivo, 2);

                grid.Children.Add(txtFecha);
                grid.Children.Add(panelEstado);
                grid.Children.Add(txtMotivo);

                fila.Child = grid;
                ListaSolicitudesPanel.Children.Add(fila);
            }
        }

        private void VolverInicioBoto_Click(object sender, RoutedEventArgs e)
        {
            HomeWindow home = new HomeWindow();
            home.Show();
            this.Close();
        }
    }
}
