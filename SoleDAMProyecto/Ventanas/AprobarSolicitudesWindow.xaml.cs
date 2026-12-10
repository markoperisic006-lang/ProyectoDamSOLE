using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SoleDAMProyecto.Servicios;

namespace SoleDAMProyecto.Ventanas
{
    /// <summary>Pantalla de Dirección para aprobar o rechazar las solicitudes del profesorado.</summary>
    public partial class AprobarSolicitudesWindow : Window
    {
        public AprobarSolicitudesWindow()
        {
            InitializeComponent();
            UsuarioNombreLabel.Text = Sesion.NombreCompleto + " · Dirección";
            RenderizarSolicitudes();

            Tema.TemaCambiado += RenderizarSolicitudes;
            Closed += (_, _) => Tema.TemaCambiado -= RenderizarSolicitudes;
        }

        private static SolidColorBrush Pincel(string hex)
        {
            return Tema.Pincel(hex);
        }

        // ---------------- Filtros ----------------

        /// <summary>Se repite la lista cada vez que cambia un filtro de estado.</summary>
        private void Filtro_Changed(object sender, RoutedEventArgs e)
        {
            if (!IsLoaded)
                return;

            RenderizarSolicitudes();
        }

        private void BuscarNombreText_TextChanged(object sender, TextChangedEventArgs e)
        {
            BuscarHintLabel.Visibility = BuscarNombreText.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;

            if (!IsLoaded)
                return;

            RenderizarSolicitudes();
        }

        private void FiltroDia_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded)
                return;

            RenderizarSolicitudes();
        }

        private void LimpiarDiaBoto_Click(object sender, RoutedEventArgs e)
        {
            FiltroDiaPicker.SelectedDate = null;
        }

        // ---------------- Lista ----------------

        /// <summary>Dibuja las solicitudes que cumplen los filtros, con sus botones de acción.</summary>
        private void RenderizarSolicitudes()
        {
            ListaSolicitudesPanel.Children.Clear();

            bool verAprobadas = ChkAprobadas.IsChecked == true;
            bool verPendientes = ChkPendientes.IsChecked == true;
            bool verRechazadas = ChkRechazadas.IsChecked == true;
            string texto = BuscarNombreText.Text.Trim();
            DateTime? dia = FiltroDiaPicker.SelectedDate?.Date;

            var filtradas = DatosCalendario.Solicitudes.Where(s =>
            {
                if (s.Estado == EstadoSolicitud.Aprobada && !verAprobadas) return false;
                if (s.Estado == EstadoSolicitud.Pendiente && !verPendientes) return false;
                if (s.Estado == EstadoSolicitud.Rechazada && !verRechazadas) return false;
                if (dia.HasValue && s.Fecha.Date != dia.Value) return false;

                // Busca el nombre sin distinguir mayúsculas ni tildes
                if (texto.Length > 0 &&
                    CultureInfo.CurrentCulture.CompareInfo.IndexOf(s.Nombre, texto,
                        CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) < 0)
                    return false;

                return true;
            }).OrderBy(s => s.Fecha).ThenBy(s => s.Nombre).ToList();

            int total = DatosCalendario.Solicitudes.Count;
            int pendientes = DatosCalendario.Solicitudes.Count(s => s.Estado == EstadoSolicitud.Pendiente);
            ResumenLabel.Text = $"Mostrando {filtradas.Count} de {total} · {pendientes} pendiente(s) de revisar";

            if (filtradas.Count == 0)
            {
                Border vacio = new Border
                {
                    Background = Pincel("#151522"),
                    BorderBrush = Pincel("#262738"),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(10),
                    Padding = new Thickness(18, 16, 18, 16)
                };
                vacio.Child = new TextBlock
                {
                    Text = "No hay solicitudes que coincidan con los filtros seleccionados.",
                    Foreground = Pincel("#9CA3AF"),
                    FontSize = 14
                };
                ListaSolicitudesPanel.Children.Add(vacio);
                return;
            }

            foreach (SolicitudProfesor item in filtradas)
                ListaSolicitudesPanel.Children.Add(CrearFila(item));
        }

        /// <summary>Crea la fila de una solicitud: nombre, fecha, estado, motivo y botones.</summary>
        private Border CrearFila(SolicitudProfesor item)
        {
            var (simbolo, textoEstado, colorHex) = item.Estado switch
            {
                EstadoSolicitud.Aprobada => ("✓", "Aprobada", "#22A060"),
                EstadoSolicitud.Rechazada => ("✗", "Rechazada", "#E14040"),
                _ => ("?", "Pendiente", "#EAB308")
            };
            Brush colorEstado = Pincel(colorHex);

            Border fila = new Border
            {
                Background = Pincel("#151522"),
                BorderBrush = Pincel("#262738"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(18, 10, 18, 10),
                Margin = new Thickness(0, 0, 0, 10)
            };

            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(230) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(160) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(250) });

            TextBlock txtNombre = new TextBlock
            {
                Text = item.Nombre,
                Foreground = Tema.Texto,
                FontSize = 15,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(txtNombre, 0);

            TextBlock txtFecha = new TextBlock
            {
                Text = item.Fecha.ToString("d/M/yyyy"),
                Foreground = Pincel("#D1D5DB"),
                FontSize = 15,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(txtFecha, 1);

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
                Text = $"{simbolo} {textoEstado}",
                Foreground = colorEstado,
                FontSize = 14.5,
                FontWeight = FontWeights.Bold,
                VerticalAlignment = VerticalAlignment.Center
            });
            Grid.SetColumn(panelEstado, 2);

            TextBlock txtMotivo = new TextBlock
            {
                Text = string.IsNullOrWhiteSpace(item.Motivo) ? "-" : item.Motivo,
                Foreground = Pincel("#D1D5DB"),
                FontSize = 14.5,
                TextTrimming = TextTrimming.CharacterEllipsis,
                ToolTip = string.IsNullOrWhiteSpace(item.Motivo) ? null : item.Motivo,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 14, 0)
            };
            Grid.SetColumn(txtMotivo, 3);

            // Botones según el estado: una pendiente se aprueba o rechaza,
            // una aprobada solo se puede rechazar y una rechazada solo se puede aprobar.
            StackPanel acciones = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center
            };
            if (item.Estado != EstadoSolicitud.Aprobada)
                acciones.Children.Add(CrearBotonAccion("✓ Aprobar", "BotonAprobar", item, Aprobar_Click));
            if (item.Estado != EstadoSolicitud.Rechazada)
                acciones.Children.Add(CrearBotonAccion("✗ Rechazar", "BotonRechazar", item, Rechazar_Click));
            Grid.SetColumn(acciones, 4);

            grid.Children.Add(txtNombre);
            grid.Children.Add(txtFecha);
            grid.Children.Add(panelEstado);
            grid.Children.Add(txtMotivo);
            grid.Children.Add(acciones);

            fila.Child = grid;
            return fila;
        }

        private Button CrearBotonAccion(string texto, string estilo, SolicitudProfesor item, RoutedEventHandler manejador)
        {
            Button boton = new Button
            {
                Content = texto,
                Style = (Style)FindResource(estilo),
                Tag = item,
                Height = 34,
                MinWidth = 108,
                Padding = new Thickness(12, 0, 12, 0),
                Margin = new Thickness(8, 0, 0, 0)
            };
            boton.Click += manejador;
            return boton;
        }

        // ---------------- Acciones ----------------

        /// <summary>Aprueba la solicitud y borra el motivo de rechazo si lo tenía.</summary>
        private void Aprobar_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button boton || boton.Tag is not SolicitudProfesor solicitud)
                return;

            solicitud.Estado = EstadoSolicitud.Aprobada;
            solicitud.Motivo = "";
            DatosCalendario.Guardar();
            RenderizarSolicitudes();
        }

        /// <summary>Pide el motivo en una ventana y, si se confirma con VALE, rechaza la solicitud.</summary>
        private void Rechazar_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button boton || boton.Tag is not SolicitudProfesor solicitud)
                return;

            MotivoRechazoWindow ventanaMotivo = new MotivoRechazoWindow(solicitud.Nombre, solicitud.Fecha)
            {
                Owner = this
            };
            ventanaMotivo.ShowDialog();

            if (!ventanaMotivo.Confirmado)
                return;

            solicitud.Estado = EstadoSolicitud.Rechazada;
            solicitud.Motivo = ventanaMotivo.Motivo;
            DatosCalendario.Guardar();
            RenderizarSolicitudes();
        }

        private void VolverInicioBoto_Click(object sender, RoutedEventArgs e)
        {
            HomeWindow home = new HomeWindow();
            home.Show();
            this.Close();
        }
    }
}
