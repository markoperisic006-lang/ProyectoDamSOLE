using System.Windows;

namespace SoleDAMProyecto.Ventanas
{
    public partial class HomeWindow : Window
    {
        public HomeWindow()
        {
            InitializeComponent();
        }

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

        private void EixirAplicacioBoto_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
