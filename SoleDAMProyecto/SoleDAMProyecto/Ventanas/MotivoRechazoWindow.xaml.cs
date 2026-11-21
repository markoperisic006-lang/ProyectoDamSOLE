using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SoleDAMProyecto.Ventanas
{
    /// <summary>Pequeña ventana que pide el motivo cuando Dirección rechaza una solicitud.</summary>
    public partial class MotivoRechazoWindow : Window
    {
        /// <summary>true si se ha pulsado VALE; false si se ha cancelado.</summary>
        public bool Confirmado { get; private set; }

        /// <summary>Texto escrito como motivo del rechazo.</summary>
        public string Motivo { get; private set; } = "";

        public MotivoRechazoWindow(string nombre, DateTime fecha)
        {
            InitializeComponent();
            ResumenLabel.Text = $"{nombre} · {fecha:dd/MM/yyyy}";
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            MotivoText.Focus();
        }

        private void Cabecera_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        /// <summary>Oculta el texto de ayuda al escribir y solo activa VALE si hay motivo.</summary>
        private void MotivoText_TextChanged(object sender, TextChangedEventArgs e)
        {
            bool hayTexto = !string.IsNullOrWhiteSpace(MotivoText.Text);
            MotivoHintLabel.Visibility = MotivoText.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
            ValeBoto.IsEnabled = hayTexto;
        }

        private void Vale_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MotivoText.Text))
                return;

            Motivo = MotivoText.Text.Trim();
            Confirmado = true;
            Close();
        }

        private void Cancelar_Click(object sender, RoutedEventArgs e)
        {
            Confirmado = false;
            Close();
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                Confirmado = false;
                Close();
            }
        }
    }
}
