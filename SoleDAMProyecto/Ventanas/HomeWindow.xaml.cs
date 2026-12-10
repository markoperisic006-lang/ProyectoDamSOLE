using System;
using System.Windows;
using SoleDAMProyecto.Servicios;

namespace SoleDAMProyecto.Ventanas
{
    public partial class HomeWindow : Window
    {
        // Para que pulsar el círculo con el menú abierto lo cierre en vez de volver a abrirlo
        private DateTime _menuCerradoEn = DateTime.MinValue;

        public HomeWindow()
        {
            InitializeComponent();

            bool esDirector = Sesion.EsDirector;
            NombreAdminLabel.Text = Sesion.NombreCompleto + (esDirector ? " · Dirección" : " · Docente");
            TituloPortalLabel.Text = esDirector ? "PORTAL DIRECCIÓN (ADMIN)" : "PORTAL DOCENTE";
            Title = esDirector ? "Portal Dirección - Home" : "Portal Docente - Home";

            // El director ve su foto (pequeña) en el círculo de usuario
            System.Windows.Media.ImageBrush? foto = FotoPerfil.ParaUsuarioActual();
            if (foto != null)
            {
                UsuarioBoto.Content = new System.Windows.Shapes.Ellipse { Width = 35, Height = 35, Fill = foto };
            }

            // El profesorado no tiene "Gestionar solicitudes" ni "Cargar días F/B": se quitan y la rejilla se reajusta
            if (!esDirector)
            {
                MenuGrid.Children.Remove(AprobarSolicitudesBoto);
                MenuGrid.Children.Remove(CargarDiasFB_Boto);
                MenuGrid.Children.Remove(ProfesoradoBoto);
            }
            MenuGrid.Columns = 2;
            MenuGrid.Rows = (MenuGrid.Children.Count + 1) / 2;
        }

        // ---------------- Menú del círculo de usuario ----------------

        private void UsuarioBoto_Click(object sender, RoutedEventArgs e)
        {
            if ((DateTime.Now - _menuCerradoEn).TotalMilliseconds < 250)
                return;

            MenuUsuarioPopup.IsOpen = true;
        }

        private void MenuUsuarioPopup_Closed(object? sender, EventArgs e)
        {
            _menuCerradoEn = DateTime.Now;
        }

        private void MiPerfilBoto_Click(object sender, RoutedEventArgs e)
        {
            MenuUsuarioPopup.IsOpen = false;
            PerfilWindow perfil = new PerfilWindow();
            perfil.Show();
            this.Close();
        }

        /// <summary>Por ahora no tiene ninguna función: solo cierra el menú.</summary>
        private void AjustesBoto_Click(object sender, RoutedEventArgs e)
        {
            MenuUsuarioPopup.IsOpen = false;
        }

        private void CerrarSesionBoto_Click(object sender, RoutedEventArgs e)
        {
            MenuUsuarioPopup.IsOpen = false;
            Sesion.Cerrar();
            var login = new SoleDAMProyecto.Ventanas.LoginWindow();
            login.Show();
            this.Close();
        }

        // ---------------- Opciones principales ----------------

        private void SeleccionarDiesBoto_Click(object sender, RoutedEventArgs e)
        {
            SeleccionarDias ventanaSeleccion = new SeleccionarDias();
            ventanaSeleccion.Show();
            this.Close();
        }

        private void ServicisBoto_Click(object sender, RoutedEventArgs e)
        {
            Solicitudes ventanaSolicitudes = new Solicitudes();
            ventanaSolicitudes.Show();
            this.Close();
        }

        private void AprobarSolicitudesBoto_Click(object sender, RoutedEventArgs e)
        {
            AprobarSolicitudesWindow ventanaAprobar = new AprobarSolicitudesWindow();
            ventanaAprobar.Show();
            this.Close();
        }

        private void CargarDiasFB_Boto_Click(object sender, RoutedEventArgs e)
        {
            CargarDiasFBWindow ventanaCargar = new CargarDiasFBWindow();
            ventanaCargar.Show();
            this.Close();
        }

        private void ProfesoradoBoto_Click(object sender, RoutedEventArgs e)
        {
            ProfesoradoWindow ventanaProfesorado = new ProfesoradoWindow();
            ventanaProfesorado.Show();
            this.Close();
        }

        private void CalendarioEscolarBoto_Click(object sender, RoutedEventArgs e)
        {
            CalendarioEscolarWindow ventanaCalendario = new CalendarioEscolarWindow();
            ventanaCalendario.Show();
            this.Close();
        }
    }
}
