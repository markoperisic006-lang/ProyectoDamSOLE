using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SoleDAMProyecto.Ventanas
{
    /// <summary>Pantalla de Dirección para marcar días festivos y días bloqueados en el calendario.</summary>
    public partial class CargarDiasFBWindow : Window
    {
        private DateTime _mesActual = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

        // Días que el usuario ha pulsado y sobre los que se aplicará la acción
        private readonly HashSet<DateTime> _seleccion = new HashSet<DateTime>();

        public CargarDiasFBWindow()
        {
            InitializeComponent();
            ActualizarBarraSeleccion();
            RenderizarCalendario();
        }

        private static SolidColorBrush Pincel(string hex)
        {
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)!);
        }

        // ---------------- Calendario ----------------

        /// <summary>Dibuja el mes: libres (verde), festivos (amarillo), bloqueados (rojo) y fines de semana (gris).</summary>
        private void RenderizarCalendario()
        {
            CalendarioDiasGrid.Children.Clear();

            string nombreMes = _mesActual.ToString("MMMM yyyy", new CultureInfo("es-ES"));
            MesActualLabel.Text = char.ToUpper(nombreMes[0]) + nombreMes.Substring(1);

            int primerDiaSemana = ((int)_mesActual.DayOfWeek + 6) % 7;   // la semana empieza en lunes
            DateTime fechaInicioGrid = _mesActual.AddDays(-primerDiaSemana);

            for (int i = 0; i < 42; i++)
            {
                DateTime fechaCelda = fechaInicioGrid.AddDays(i);
                bool esMesActual = fechaCelda.Month == _mesActual.Month;
                bool esFinDeSemana = fechaCelda.DayOfWeek == DayOfWeek.Saturday || fechaCelda.DayOfWeek == DayOfWeek.Sunday;
                bool esFestivo = DatosCalendario.Festivos.Contains(fechaCelda);
                bool esBloqueado = DatosCalendario.Bloqueados.Contains(fechaCelda);
                bool esSeleccionado = _seleccion.Contains(fechaCelda);

                // Los fines de semana y los días de otros meses no se pueden pulsar
                bool habilitado = esMesActual && !esFinDeSemana;

                Button btnDia = new Button
                {
                    Margin = new Thickness(2.5),
                    Cursor = habilitado ? System.Windows.Input.Cursors.Hand : System.Windows.Input.Cursors.Arrow,
                    IsEnabled = habilitado,
                    Tag = fechaCelda
                };

                Border bordeContenido = new Border
                {
                    CornerRadius = new CornerRadius(10),
                    BorderThickness = new Thickness(1.5)
                };

                StackPanel contenido = new StackPanel
                {
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Center
                };

                TextBlock txtNumero = new TextBlock
                {
                    Text = fechaCelda.Day.ToString(),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    FontSize = 18,
                    FontWeight = FontWeights.Bold
                };

                TextBlock txtSubtitulo = new TextBlock
                {
                    FontSize = 10.5,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 2, 0, 0)
                };

                string estadoActual = esFestivo ? "Festivo" : esBloqueado ? "Bloqueado" : "Libre";

                if (!esMesActual)
                {
                    bordeContenido.Background = Pincel("#0B0A14");
                    bordeContenido.BorderBrush = Brushes.Transparent;
                    txtNumero.Foreground = Pincel("#374151");
                }
                else if (esFinDeSemana)
                {
                    bordeContenido.Background = Pincel("#252730");
                    bordeContenido.BorderBrush = Pincel("#5E617A");
                    txtNumero.Foreground = Pincel("#9CA3AF");
                    txtSubtitulo.Text = "Fin semana";
                    txtSubtitulo.Foreground = Pincel("#7A7E96");
                }
                else if (esSeleccionado)
                {
                    // Seleccionado: fondo morado con borde amarillo; el subtítulo recuerda cómo estaba el día
                    bordeContenido.Background = Pincel("#312E81");
                    bordeContenido.BorderBrush = Pincel("#FFC107");
                    bordeContenido.BorderThickness = new Thickness(2.5);
                    txtNumero.Foreground = Brushes.White;
                    txtSubtitulo.Text = estadoActual;
                    txtSubtitulo.Foreground = Pincel("#E0E7FF");
                }
                else if (esFestivo)
                {
                    bordeContenido.Background = Pincel("#26200D");
                    bordeContenido.BorderBrush = Pincel("#EAB308");
                    txtNumero.Foreground = Pincel("#EAB308");
                    txtSubtitulo.Text = "Festivo";
                    txtSubtitulo.Foreground = Pincel("#EAB308");
                }
                else if (esBloqueado)
                {
                    bordeContenido.Background = Pincel("#261116");
                    bordeContenido.BorderBrush = Pincel("#E14040");
                    txtNumero.Foreground = Pincel("#E14040");
                    txtSubtitulo.Text = "Bloqueado";
                    txtSubtitulo.Foreground = Pincel("#E14040");
                }
                else
                {
                    bordeContenido.Background = Pincel("#161426");
                    bordeContenido.BorderBrush = Pincel("#22A060");
                    txtNumero.Foreground = Brushes.White;
                    txtSubtitulo.Text = "Libre";
                    txtSubtitulo.Foreground = Pincel("#22A060");
                }

                contenido.Children.Add(txtNumero);
                if (!string.IsNullOrEmpty(txtSubtitulo.Text))
                    contenido.Children.Add(txtSubtitulo);

                bordeContenido.Child = contenido;

                ControlTemplate template = new ControlTemplate(typeof(Button));
                template.VisualTree = new FrameworkElementFactory(typeof(ContentPresenter));
                btnDia.Template = template;
                btnDia.Content = bordeContenido;

                if (habilitado)
                    btnDia.Click += Dia_Click;

                CalendarioDiasGrid.Children.Add(btnDia);
            }
        }

        /// <summary>Pulsar un día lo añade a la selección; pulsarlo otra vez lo quita.</summary>
        private void Dia_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not DateTime fecha)
                return;

            fecha = fecha.Date;
            if (!_seleccion.Add(fecha))
                _seleccion.Remove(fecha);

            ActualizarBarraSeleccion();
            RenderizarCalendario();
        }

        /// <summary>Abre la ventana de rango y añade a la selección los días laborables elegidos.</summary>
        private void ElegirRangoBoto_Click(object sender, RoutedEventArgs e)
        {
            DateTime inicial = _seleccion.Count > 0 ? _seleccion.Min() : DateTime.Today;

            RangoDiaWindow ventanaRango = new RangoDiaWindow(inicial, "FECHAS A MARCAR")
            {
                Owner = this
            };
            ventanaRango.ShowDialog();

            if (!ventanaRango.Confirmado)
                return;

            DateTime inicio = ventanaRango.FechaInicio.Date;
            DateTime fin = ventanaRango.FechaFin.Date;
            if (fin < inicio)
                (inicio, fin) = (fin, inicio);

            for (DateTime dia = inicio; dia <= fin; dia = dia.AddDays(1))
            {
                bool esFinDeSemana = dia.DayOfWeek == DayOfWeek.Saturday || dia.DayOfWeek == DayOfWeek.Sunday;
                if (!esFinDeSemana)
                    _seleccion.Add(dia);
            }

            // Se muestra el mes donde empieza el rango para ver lo elegido
            _mesActual = new DateTime(inicio.Year, inicio.Month, 1);
            ActualizarBarraSeleccion();
            RenderizarCalendario();
        }

        // ---------------- Barra inferior ----------------

        /// <summary>Muestra los días elegidos y activa los botones solo si hay alguno.</summary>
        private void ActualizarBarraSeleccion()
        {
            bool hayDias = _seleccion.Count > 0;
            MarcarBloqueadoBoto.IsEnabled = hayDias;
            MarcarNoBloqueadoBoto.IsEnabled = hayDias;
            AnadirFestivoBoto.IsEnabled = hayDias;

            if (!hayDias)
            {
                DiasSeleccionadosInfoRun.Text = "Pulsa los días que quieras marcar o usa «Elegir rango».";
                return;
            }

            List<DateTime> fechas = _seleccion.OrderBy(d => d).ToList();
            string lista = string.Join(", ", fechas.Take(8).Select(d => d.ToString("dd/MM/yyyy")));
            if (fechas.Count > 8)
                lista += $" … (+{fechas.Count - 8} más)";

            DiasSeleccionadosInfoRun.Text = $"{lista} ({fechas.Count} {(fechas.Count == 1 ? "día" : "días")})";
        }

        /// <summary>Aplica una acción a todos los días elegidos, limpia la selección y avisa del resultado.</summary>
        private void AplicarSeleccion(Action<DateTime> accion, string resultado)
        {
            int cantidad = _seleccion.Count;

            foreach (DateTime dia in _seleccion)
                accion(dia);

            _seleccion.Clear();
            RenderizarCalendario();
            ActualizarBarraSeleccion();
            DiasSeleccionadosInfoRun.Text = $"Hecho: {cantidad} día(s) {resultado}.";
        }

        private void MarcarBloqueadoBoto_Click(object sender, RoutedEventArgs e)
        {
            AplicarSeleccion(d =>
            {
                DatosCalendario.Festivos.Remove(d);
                DatosCalendario.Bloqueados.Add(d);
            }, "marcado(s) como bloqueado(s)");
        }

        /// <summary>Deja los días libres: quita tanto el bloqueo como el festivo.</summary>
        private void MarcarNoBloqueadoBoto_Click(object sender, RoutedEventArgs e)
        {
            AplicarSeleccion(d =>
            {
                DatosCalendario.Festivos.Remove(d);
                DatosCalendario.Bloqueados.Remove(d);
            }, "liberado(s)");
        }

        private void AnadirFestivoBoto_Click(object sender, RoutedEventArgs e)
        {
            AplicarSeleccion(d =>
            {
                DatosCalendario.Bloqueados.Remove(d);
                DatosCalendario.Festivos.Add(d);
            }, "añadido(s) como festivo(s)");
        }

        // ---------------- Navegación ----------------

        private void MesAnteriorBoto_Click(object sender, RoutedEventArgs e)
        {
            _mesActual = _mesActual.AddMonths(-1);
            RenderizarCalendario();
        }

        private void MesSiguienteBoto_Click(object sender, RoutedEventArgs e)
        {
            _mesActual = _mesActual.AddMonths(1);
            RenderizarCalendario();
        }

        private void VolverInicioBoto_Click(object sender, RoutedEventArgs e)
        {
            HomeWindow home = new HomeWindow();
            home.Show();
            this.Close();
        }
    }
}
