using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SoleDAMProyecto.Servicios;

namespace SoleDAMProyecto.Ventanas
{
    /// <summary>Calendario escolar de solo lectura: festivos y días bloqueados que ha cargado Dirección (vienen de la API).</summary>
    public partial class CalendarioEscolarWindow : Window
    {
        private DateTime _mesActual = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

        public CalendarioEscolarWindow()
        {
            InitializeComponent();
            UsuarioNombreLabel.Text = Sesion.NombreCompleto;
            RenderizarCalendario();

            Tema.TemaCambiado += RenderizarCalendario;
            Closed += (_, _) => Tema.TemaCambiado -= RenderizarCalendario;
            Loaded += async (_, _) => await RecargarAsync();
        }

        /// <summary>Pide a la API el calendario actualizado y lo repinta.</summary>
        private async System.Threading.Tasks.Task RecargarAsync()
        {
            string? error = await DatosCalendario.CargarCalendarioAsync();
            RenderizarCalendario();
            if (error != null)
                EstadoLabel.Text = "Calendario sin actualizar: " + error;
        }

        private void RenderizarCalendario()
        {
            CalendarioDiasGrid.Children.Clear();

            string nombreMes = _mesActual.ToString("MMMM yyyy", new CultureInfo("es-ES"));
            MesActualLabel.Text = char.ToUpper(nombreMes[0]) + nombreMes.Substring(1);

            int primerDiaSemana = ((int)_mesActual.DayOfWeek + 6) % 7;   // la semana empieza en lunes
            DateTime fechaInicioGrid = _mesActual.AddDays(-primerDiaSemana);

            for (int i = 0; i < 42; i++)
            {
                DateTime fecha = fechaInicioGrid.AddDays(i);
                bool esMesActual = fecha.Month == _mesActual.Month;
                bool esFinDeSemana = fecha.DayOfWeek == DayOfWeek.Saturday || fecha.DayOfWeek == DayOfWeek.Sunday;
                bool esFestivo = DatosCalendario.Festivos.Contains(fecha);
                bool esBloqueado = DatosCalendario.Bloqueados.Contains(fecha);

                Border celda = new Border
                {
                    Margin = new Thickness(2.5),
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
                    Text = fecha.Day.ToString(),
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
                    celda.Background = Tema.Pincel("#0B0A14");
                    celda.BorderBrush = Brushes.Transparent;
                    txtNumero.Foreground = Tema.Pincel("#374151");
                }
                else if (esFinDeSemana)
                {
                    celda.Background = Tema.Pincel("#252730");
                    celda.BorderBrush = Tema.Pincel("#5E617A");
                    txtNumero.Foreground = Tema.Pincel("#9CA3AF");
                    txtSubtitulo.Text = "Fin semana";
                    txtSubtitulo.Foreground = Tema.Pincel("#7A7E96");
                }
                else if (esFestivo)
                {
                    celda.Background = Tema.Pincel("#26200D");
                    celda.BorderBrush = Tema.Pincel("#EAB308");
                    txtNumero.Foreground = Tema.Pincel("#EAB308");
                    txtSubtitulo.Text = "Festivo";
                    txtSubtitulo.Foreground = Tema.Pincel("#EAB308");
                }
                else if (esBloqueado)
                {
                    celda.Background = Tema.Pincel("#261116");
                    celda.BorderBrush = Tema.Pincel("#E14040");
                    txtNumero.Foreground = Tema.Pincel("#E14040");
                    txtSubtitulo.Text = "Bloqueado";
                    txtSubtitulo.Foreground = Tema.Pincel("#E14040");
                }
                else
                {
                    celda.Background = Tema.Pincel("#161426");
                    celda.BorderBrush = Tema.Pincel("#22A060");
                    txtNumero.Foreground = Tema.Texto;
                    txtSubtitulo.Text = "Libre";
                    txtSubtitulo.Foreground = Tema.Pincel("#22A060");
                }

                contenido.Children.Add(txtNumero);
                if (!string.IsNullOrEmpty(txtSubtitulo.Text))
                    contenido.Children.Add(txtSubtitulo);

                celda.Child = contenido;
                CalendarioDiasGrid.Children.Add(celda);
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

        private void VolverInicioBoto_Click(object sender, RoutedEventArgs e)
        {
            HomeWindow home = new HomeWindow();
            home.Show();
            this.Close();
        }
    }
}
