using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SoleDAMProyecto.Ventanas
{
    public partial class SeleccionarDias : Window
    {
        private enum ModoLeyenda
        {
            Libre,
            Ocupado,
            Festivo
        }

        private DateTime _mesActual = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        private ModoLeyenda _modoActivo = ModoLeyenda.Libre;

        private readonly HashSet<DateTime> _diasSeleccionados = new HashSet<DateTime>();
        private readonly HashSet<DateTime> _diasOcupados = new HashSet<DateTime>();
        private readonly HashSet<DateTime> _diasFestivos = new HashSet<DateTime>();

        public SeleccionarDias()
        {
            InitializeComponent();
            // Días cargados por Dirección en "Cargar días F/B": festivos y bloqueados (se ven como Ocupado)
            foreach (DateTime festivo in DatosCalendario.Festivos)
                _diasFestivos.Add(festivo);
            foreach (DateTime bloqueado in DatosCalendario.Bloqueados)
                _diasOcupados.Add(bloqueado);

            ActualizarResaltadoLeyenda();
            RenderizarCalendario();
        }

        private void ActualizarResaltadoLeyenda()
        {
            Brush bordeActivo = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC107"));
            Brush bordeInactivo = Brushes.Transparent;

            LeyendaLibreBoto.BorderBrush = _modoActivo == ModoLeyenda.Libre ? bordeActivo : bordeInactivo;
            LeyendaOcupadoBoto.BorderBrush = _modoActivo == ModoLeyenda.Ocupado ? bordeActivo : bordeInactivo;
            LeyendaFestivoBoto.BorderBrush = _modoActivo == ModoLeyenda.Festivo ? bordeActivo : bordeInactivo;
        }

        private void LeyendaLibreBoto_Click(object sender, RoutedEventArgs e)
        {
            _modoActivo = ModoLeyenda.Libre;
            ActualizarResaltadoLeyenda();
            DiasSeleccionadosInfoLabel.Text = "Modo *Libre: pulsa un día para elegirlo o marcar un rango.";
        }

        private void LeyendaOcupadoBoto_Click(object sender, RoutedEventArgs e)
        {
            _modoActivo = ModoLeyenda.Ocupado;
            ActualizarResaltadoLeyenda();
            DiasSeleccionadosInfoLabel.Text = "Modo Ocupado: pulsa un día para marcarlo como Ocupado.";
        }

        private void LeyendaFestivoBoto_Click(object sender, RoutedEventArgs e)
        {
            _modoActivo = ModoLeyenda.Festivo;
            ActualizarResaltadoLeyenda();
            DiasSeleccionadosInfoLabel.Text = "Modo Festivo: pulsa un día para marcarlo como Festivo.";
        }

        private void RenderizarCalendario()
        {
            CalendarioDiasGrid.Children.Clear();
            CultureInfo cultura = new CultureInfo("es-ES");
            string nombreMes = _mesActual.ToString("MMMM yyyy", cultura);
            MesActualLabel.Text = char.ToUpper(nombreMes[0]) + nombreMes.Substring(1);

            int primerDiaSemana = ((int)_mesActual.DayOfWeek + 6) % 7;
            DateTime fechaInicioGrid = _mesActual.AddDays(-primerDiaSemana);

            for (int i = 0; i < 42; i++)
            {
                DateTime fechaCelda = fechaInicioGrid.AddDays(i);
                bool esMesActual = fechaCelda.Month == _mesActual.Month;
                bool esFinDeSemana = fechaCelda.DayOfWeek == DayOfWeek.Saturday || fechaCelda.DayOfWeek == DayOfWeek.Sunday;
                bool esOcupado = _diasOcupados.Contains(fechaCelda);
                bool esFestivo = _diasFestivos.Contains(fechaCelda);
                bool esSeleccionado = _diasSeleccionados.Contains(fechaCelda);

                bool habilitado = esMesActual && !esFinDeSemana;

                Button btnDia = new Button
                {
                    Margin = new Thickness(2.5),
                    Cursor = habilitado ? Cursors.Hand : Cursors.Arrow,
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

                if (!esMesActual)
                {
                    bordeContenido.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0B0A14"));
                    bordeContenido.BorderBrush = Brushes.Transparent;
                    txtNumero.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#374151"));
                }
                else if (esFinDeSemana)
                {
                    bordeContenido.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#252730"));
                    bordeContenido.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#5E617A"));
                    txtNumero.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#9CA3AF"));
                    txtSubtitulo.Text = "Fin semana";
                    txtSubtitulo.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#7A7E96"));
                }
                else if (esFestivo)
                {
                    bordeContenido.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#26200D"));
                    bordeContenido.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EAB308"));
                    txtNumero.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EAB308"));
                    txtSubtitulo.Text = "Festivo";
                    txtSubtitulo.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EAB308"));
                }
                else if (esOcupado)
                {
                    bordeContenido.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#261116"));
                    bordeContenido.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E14040"));
                    txtNumero.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E14040"));
                    txtSubtitulo.Text = "Ocupado";
                    txtSubtitulo.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E14040"));
                }
                else if (esSeleccionado)
                {
                    bordeContenido.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4F46E5"));
                    bordeContenido.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC107"));
                    txtNumero.Foreground = Brushes.White;
                    txtSubtitulo.Text = "Seleccionado";
                    txtSubtitulo.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC107"));
                }
                else
                {
                    bordeContenido.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#161426"));
                    bordeContenido.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#22A060"));
                    txtNumero.Foreground = Brushes.White;
                    txtSubtitulo.Text = "Libre";
                    txtSubtitulo.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#22A060"));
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
                {
                    btnDia.Click += Dia_Click;
                }

                CalendarioDiasGrid.Children.Add(btnDia);
            }
        }

        private void Dia_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not DateTime fecha)
                return;

            fecha = fecha.Date;

            if (_modoActivo == ModoLeyenda.Ocupado)
            {
                _diasSeleccionados.Remove(fecha);
                _diasFestivos.Remove(fecha);
                if (!_diasOcupados.Add(fecha))
                    _diasOcupados.Remove(fecha);

                ActualizarBarraSeleccion();
                RenderizarCalendario();
                return;
            }

            if (_modoActivo == ModoLeyenda.Festivo)
            {
                _diasSeleccionados.Remove(fecha);
                _diasOcupados.Remove(fecha);
                if (!_diasFestivos.Add(fecha))
                    _diasFestivos.Remove(fecha);

                ActualizarBarraSeleccion();
                RenderizarCalendario();
                return;
            }

            RangoDiaWindow ventanaRango = new RangoDiaWindow(fecha)
            {
                Owner = this
            };

            ventanaRango.ShowDialog();

            if (!ventanaRango.Confirmado)
                return;

            DateTime inicio = ventanaRango.FechaInicio.Date;
            DateTime fin = ventanaRango.FechaFin.Date;
            if (fin < inicio)
            {
                (inicio, fin) = (fin, inicio);
            }

            for (DateTime dia = inicio; dia <= fin; dia = dia.AddDays(1))
            {
                bool esFinDeSemana = dia.DayOfWeek == DayOfWeek.Saturday || dia.DayOfWeek == DayOfWeek.Sunday;
                if (!esFinDeSemana && !_diasOcupados.Contains(dia) && !_diasFestivos.Contains(dia))
                {
                    _diasSeleccionados.Add(dia);
                }
            }

            ActualizarBarraSeleccion();
            RenderizarCalendario();
        }

        private void ActualizarBarraSeleccion()
        {
            if (_diasSeleccionados.Count == 0)
            {
                DiasSeleccionadosInfoLabel.Text = "Pulsa un día libre para elegir solo ese día o un rango.";
                ConfirmarSeleccionBoto.IsEnabled = false;
            }
            else
            {
                var fechas = _diasSeleccionados.OrderBy(d => d).Select(d => d.ToString("dd/MM/yyyy"));
                DiasSeleccionadosInfoLabel.Text = $"{string.Join(", ", fechas)} ({_diasSeleccionados.Count} días)";
                ConfirmarSeleccionBoto.IsEnabled = true;
            }
        }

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

        private void ConfirmarSeleccionBoto_Click(object sender, RoutedEventArgs e)
        {
            if (_diasSeleccionados.Count == 0)
                return;

            var fechas = _diasSeleccionados.OrderBy(d => d).Select(d => d.ToString("dd/MM/yyyy")).ToList();
            _diasSeleccionados.Clear();
            ActualizarBarraSeleccion();
            RenderizarCalendario();

            DiasSeleccionadosInfoLabel.Text = $"Seleccionados confirmados: {string.Join(", ", fechas)}";
        }

        private void VolverInicioBoto_Click(object sender, RoutedEventArgs e)
        {
            HomeWindow home = new HomeWindow();
            home.Show();
            this.Close();
        }
    }
}
