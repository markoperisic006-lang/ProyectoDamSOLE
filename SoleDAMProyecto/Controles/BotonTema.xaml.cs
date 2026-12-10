using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SoleDAMProyecto.Controles
{
    /// <summary>Botón sin fondo con un sol o una luna para cambiar entre modo día y modo noche.</summary>
    public partial class BotonTema : UserControl
    {
        public BotonTema()
        {
            InitializeComponent();
            ActualizarIcono();
            Loaded += (_, _) =>
            {
                ActualizarIcono();
                Tema.TemaCambiado += ActualizarIcono;
            };
            Unloaded += (_, _) => Tema.TemaCambiado -= ActualizarIcono;
        }

        private void ActualizarIcono()
        {
            bool claro = Tema.EsClaro;

            // Modo noche (fondo oscuro): sol BLANCO. Modo día (fondo claro): luna NEGRA.
            Brush color = claro ? Brushes.Black : Brushes.White;

            Sol.Visibility = claro ? Visibility.Collapsed : Visibility.Visible;
            Luna.Visibility = claro ? Visibility.Visible : Visibility.Collapsed;

            SolDisco.Fill = color;
            SolRayos.Stroke = color;
            Luna.Fill = color;
        }

        private void Boton_Click(object sender, RoutedEventArgs e)
        {
            Tema.Alternar();
        }
    }
}
