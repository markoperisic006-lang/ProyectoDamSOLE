using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SoleDAMProyecto.Ventanas
{
    public partial class RangoDiaWindow : Window
    {
        private bool _actualizandoInterno;

        public bool Confirmado { get; private set; }
        public DateTime FechaInicio { get; private set; }
        public DateTime FechaFin { get; private set; }

        public RangoDiaWindow(DateTime fechaInicial, string etiqueta = "FECHAS A SOLICITAR")
        {
            InitializeComponent();
            EtiquetaSuperiorLabel.Text = etiqueta;
            DateTime baseFecha = fechaInicial.Date;
            FechaInicio = baseFecha;
            FechaFin = baseFecha;

            _actualizandoInterno = true;
            FechaInicioPicker.SelectedDate = baseFecha;
            FechaFinPicker.SelectedDate = baseFecha;
            _actualizandoInterno = false;

            ActualizarResumenYEstado();
        }

        private void Fondo_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void Fechas_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_actualizandoInterno)
                return;

            ActualizarResumenYEstado();
        }

        private void AplicarEstiloBanner(string fondoHex, string bordeHex, string puntoHex, string textoHex)
        {
            BannerResumen.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(fondoHex));
            BannerResumen.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(bordeHex));
            IndicadorResumen.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(puntoHex));
            ResumenRangoLabel.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(textoHex));
        }

        private void ActualizarResumenYEstado()
        {
            DateTime? ini = FechaInicioPicker.SelectedDate?.Date;
            DateTime? fin = FechaFinPicker.SelectedDate?.Date;

            if (!ini.HasValue || !fin.HasValue)
            {
                AplicarEstiloBanner("#261116", "#E14040", "#E14040", "#FCA5A5");
                ResumenRangoLabel.Text = "Selecciona una fecha de inicio y una fecha de fin válidas.";
                AplicarRangoBoto.IsEnabled = false;
                return;
            }

            if (fin.Value < ini.Value)
            {
                AplicarEstiloBanner("#261116", "#E14040", "#E14040", "#FCA5A5");
                ResumenRangoLabel.Text = "El día de fin no puede ser anterior al día de inicio.";
                AplicarRangoBoto.IsEnabled = false;
                return;
            }

            int totalDias = (fin.Value - ini.Value).Days + 1;
            int laborables = 0;
            int finesSemana = 0;

            for (DateTime d = ini.Value; d <= fin.Value; d = d.AddDays(1))
            {
                if (d.DayOfWeek == DayOfWeek.Saturday || d.DayOfWeek == DayOfWeek.Sunday)
                    finesSemana++;
                else
                    laborables++;
            }

            if (laborables == 0)
            {
                AplicarEstiloBanner("#26200D", "#EAB308", "#EAB308", "#FDE68A");
                ResumenRangoLabel.Text = "Solo has elegido fin de semana. Selecciona al menos un día laborable.";
                AplicarRangoBoto.IsEnabled = false;
                return;
            }

            AplicarEstiloBanner("#12241D", "#22A060", "#22A060", "#A7F3D0");

            if (totalDias == 1)
            {
                ResumenRangoLabel.Text = $"1 día seleccionado: {ini.Value:dd/MM/yyyy} (día laborable)";
                AplicarRangoBoto.Content = "Aplicar día";
            }
            else
            {
                ResumenRangoLabel.Text = finesSemana > 0
                    ? $"Del {ini.Value:dd/MM/yyyy} al {fin.Value:dd/MM/yyyy} · {laborables} días laborables ({finesSemana} fin de semana)"
                    : $"Del {ini.Value:dd/MM/yyyy} al {fin.Value:dd/MM/yyyy} · {laborables} días laborables";
                AplicarRangoBoto.Content = "Aplicar rango";
            }

            AplicarRangoBoto.IsEnabled = true;
        }

        private void AplicarRango_Click(object sender, RoutedEventArgs e)
        {
            if (!FechaInicioPicker.SelectedDate.HasValue || !FechaFinPicker.SelectedDate.HasValue)
                return;

            DateTime ini = FechaInicioPicker.SelectedDate.Value.Date;
            DateTime fin = FechaFinPicker.SelectedDate.Value.Date;

            if (fin < ini)
                return;

            FechaInicio = ini;
            FechaFin = fin;
            Confirmado = true;
            this.Close();
        }

        private void Cancelar_Click(object sender, RoutedEventArgs e)
        {
            Confirmado = false;
            this.Close();
        }
    }
}
