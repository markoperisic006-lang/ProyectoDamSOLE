using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Threading.Tasks;
using SoleDAMProyecto.Servicios;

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

            UsuarioNombreLabel.Text = Sesion.NombreCompleto + (Sesion.EsDirector ? " · Dirección" : " · Docente");

            // Marcar días como Ocupado/Festivo es cosa de Dirección: el profesorado solo elige días libres
            if (!Sesion.EsDirector)
            {
                LeyendaOcupadoBoto.IsHitTestVisible = false;
                LeyendaFestivoBoto.IsHitTestVisible = false;
            }

            SincronizarDesdeDatos();
            ActualizarResaltadoLeyenda();
            RenderizarCalendario();

            Tema.TemaCambiado += OnTemaCambiado;
            Closed += (_, _) => Tema.TemaCambiado -= OnTemaCambiado;
            Loaded += async (_, _) => await RecargarCalendarioAsync();
        }

        private void OnTemaCambiado()
        {
            ActualizarResaltadoLeyenda();
            RenderizarCalendario();
        }

        /// <summary>Copia los festivos y bloqueados de DatosCalendario (que vienen de la API) a las listas de esta ventana.</summary>
        private void SincronizarDesdeDatos()
        {
            _diasFestivos.Clear();
            _diasOcupados.Clear();
            foreach (DateTime festivo in DatosCalendario.Festivos)
                _diasFestivos.Add(festivo);
            foreach (DateTime bloqueado in DatosCalendario.Bloqueados)
                _diasOcupados.Add(bloqueado);
        }

        /// <summary>Vuelve a pedir el calendario a la API y repinta.</summary>
        private async Task RecargarCalendarioAsync()
        {
            string? error = await DatosCalendario.CargarCalendarioAsync();
            if (error != null)
            {
                DiasSeleccionadosInfoLabel.Text = "Calendario sin actualizar: " + error;
                return;
            }

            SincronizarDesdeDatos();
            // Un día que acaba de bloquearse ya no se puede solicitar
            _diasSeleccionados.RemoveWhere(d => _diasOcupados.Contains(d) || _diasFestivos.Contains(d));
            RenderizarCalendario();
        }

        private void ActualizarResaltadoLeyenda()
        {
            Brush bordeActivo = Tema.Pincel("#FFC107");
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

                bool habilitado = esMesActual && !esFinDeSemana && !esFestivo && !esOcupado;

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
                    bordeContenido.Background = Tema.Pincel("#0B0A14");
                    bordeContenido.BorderBrush = Brushes.Transparent;
                    txtNumero.Foreground = Tema.Pincel("#374151");
                }
                else if (esFinDeSemana)
                {
                    bordeContenido.Background = Tema.Pincel("#252730");
                    bordeContenido.BorderBrush = Tema.Pincel("#5E617A");
                    txtNumero.Foreground = Tema.Pincel("#9CA3AF");
                    txtSubtitulo.Text = "Fin semana";
                    txtSubtitulo.Foreground = Tema.Pincel("#7A7E96");
                }
                else if (esFestivo)
                {
                    // Festivo: se ve igual que un fin de semana (apagado, no se puede pulsar)
                    bordeContenido.Background = Tema.Pincel("#252730");
                    bordeContenido.BorderBrush = Tema.Pincel("#5E617A");
                    txtNumero.Foreground = Tema.Pincel("#9CA3AF");
                    txtSubtitulo.Text = "Festivo";
                    txtSubtitulo.Foreground = Tema.Pincel("#7A7E96");
                }
                else if (esOcupado)
                {
                    // Bloqueado: como un fin de semana pero en un rojo suave (apagado, no se puede pulsar)
                    bordeContenido.Background = Tema.Pincel("#3A2429");
                    bordeContenido.BorderBrush = Tema.Pincel("#9C5560");
                    txtNumero.Foreground = Tema.Pincel("#E3A1AA");
                    txtSubtitulo.Text = "Bloqueado";
                    txtSubtitulo.Foreground = Tema.Pincel("#C98790");
                }
                else if (esSeleccionado)
                {
                    bordeContenido.Background = Tema.Pincel("#4F46E5");
                    bordeContenido.BorderBrush = Tema.Pincel("#FFC107");
                    txtNumero.Foreground = Brushes.White;
                    txtSubtitulo.Text = "Seleccionado";
                    txtSubtitulo.Foreground = Tema.Pincel("#FFC107");
                }
                else
                {
                    bordeContenido.Background = Tema.Pincel("#161426");
                    bordeContenido.BorderBrush = Tema.Pincel("#22A060");
                    txtNumero.Foreground = Tema.Texto;
                    txtSubtitulo.Text = "Libre";
                    txtSubtitulo.Foreground = Tema.Pincel("#22A060");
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

        private async void Dia_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not DateTime fecha)
                return;

            fecha = fecha.Date;

            if (_modoActivo == ModoLeyenda.Ocupado)
            {
                await AlternarMarcaAsync(fecha, DatosCalendario.TipoBloqueado);
                return;
            }

            if (_modoActivo == ModoLeyenda.Festivo)
            {
                await AlternarMarcaAsync(fecha, DatosCalendario.TipoFestivo);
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

        /// <summary>Marca o desmarca un día como Ocupado/Festivo enviándolo a la API (solo Dirección).</summary>
        private async Task AlternarMarcaAsync(DateTime fecha, string tipo)
        {
            bool yaMarcado = tipo == DatosCalendario.TipoFestivo
                ? DatosCalendario.Festivos.Contains(fecha)
                : DatosCalendario.Bloqueados.Contains(fecha);

            try
            {
                // Se quita cualquier marca previa del día y, si no estaba ya marcado con este tipo, se pone
                await ApiCliente.DesbloquearRangoAsync(fecha, fecha);
                if (!yaMarcado)
                    await ApiCliente.BloquearRangoAsync(fecha, fecha, tipo);
            }
            catch (Exception ex)
            {
                DiasSeleccionadosInfoLabel.Text = ApiCliente.Mensaje(ex);
                return;
            }

            DatosCalendario.Festivos.Remove(fecha);
            DatosCalendario.Bloqueados.Remove(fecha);
            if (!yaMarcado)
                (tipo == DatosCalendario.TipoFestivo ? DatosCalendario.Festivos : DatosCalendario.Bloqueados).Add(fecha);

            SincronizarDesdeDatos();
            _diasSeleccionados.Remove(fecha);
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

        /// <summary>
        /// Envía la solicitud: se crea una solicitud pendiente por cada día elegido a nombre del usuario.
        /// Le aparecerá en "Solicitudes" (solo a él) y a Dirección en "Gestionar solicitudes".
        /// </summary>
        private void ConfirmarSeleccionBoto_Click(object sender, RoutedEventArgs e)
        {
            if (_diasSeleccionados.Count == 0)
                return;

            List<DateTime> fechas = _diasSeleccionados.OrderBy(d => d).ToList();
            int nuevas = DatosCalendario.AnadirSolicitudes(fechas, Sesion.Dni, Sesion.NombreCompleto);
            int repetidas = fechas.Count - nuevas;

            _diasSeleccionados.Clear();
            ActualizarBarraSeleccion();
            RenderizarCalendario();

            string lista = string.Join(", ", fechas.Select(d => d.ToString("dd/MM/yyyy")));
            string mensaje = nuevas > 0
                ? $"Solicitud enviada ({nuevas} {(nuevas == 1 ? "día" : "días")}): {lista}. Queda pendiente de aprobación."
                : "Esos días ya estaban solicitados: no se ha enviado nada nuevo.";
            if (nuevas > 0 && repetidas > 0)
                mensaje += $" ({repetidas} ya estaba(n) solicitado(s))";

            DiasSeleccionadosInfoLabel.Text = mensaje;
        }

        private void VolverInicioBoto_Click(object sender, RoutedEventArgs e)
        {
            HomeWindow home = new HomeWindow();
            home.Show();
            this.Close();
        }
    }
}
