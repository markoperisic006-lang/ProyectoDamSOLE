using System;

using System.Windows;
using System.Windows.Controls;
using SoleDAMProyecto.Servicios;

namespace SoleDAMProyecto.Ventanas
{
    /// <summary>
    /// Lógica de interacción para LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private bool esPasswordVisible = false;

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void TxtPass_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TxtPass.Password))
            {
                TxtPassHint.Visibility = Visibility.Visible;
            }
            else
            {
                TxtPassHint.Visibility = Visibility.Collapsed;
            }

            if (!esPasswordVisible)
            {
                TxtPassVisible.Text = TxtPass.Password;
            }
        }

        private void TxtPassVisible_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (esPasswordVisible)
            {
                TxtPass.Password = TxtPassVisible.Text;
            }
        }

        private void BtnOjo_Click(object sender, RoutedEventArgs e)
        {
            esPasswordVisible = BtnOjo.IsChecked ?? false;

            if (esPasswordVisible)
            {
                TxtPassVisible.Text = TxtPass.Password;
                TxtPass.Visibility = Visibility.Collapsed;
                TxtPassVisible.Visibility = Visibility.Visible;
                TxtPassVisible.Focus();
                TxtPassVisible.CaretIndex = TxtPassVisible.Text.Length;
            }
            else
            {
                TxtPass.Password = TxtPassVisible.Text;
                TxtPassVisible.Visibility = Visibility.Collapsed;
                TxtPass.Visibility = Visibility.Visible;
                TxtPass.Focus();
            }
        }

        /// <summary>Envía código y contraseña a la API (POST /api/login). Según lo que devuelva la base de datos se abre como director o como profesor.</summary>
        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string codigo = TxtCodigo.Text.Trim();
            string password = TxtPass.Password;

            if (codigo.Length == 0 || password.Length == 0)
            {
                TxtError.Text = "Introduce tu código y tu contraseña.";
                return;
            }

            TxtError.Text = "";
            BtnLogin.IsEnabled = false;
            BtnLogin.Content = "Conectando...";

            try
            {
                ProfesorApi profesor = await ApiCliente.LoginAsync(codigo, password);
                Sesion.Iniciar(profesor);

                // Se carga el calendario (festivos y bloqueos) desde la API; si falla, cada ventana lo vuelve a intentar.
                await DatosCalendario.CargarCalendarioAsync();

                HomeWindow ventanaHome = new HomeWindow();
                ventanaHome.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                TxtError.Text = ApiCliente.Mensaje(ex);
                BtnLogin.IsEnabled = true;
                BtnLogin.Content = "Iniciar";
            }
        }
    }
}
