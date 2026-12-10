using System.Windows;

namespace SoleDAMProyecto
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Los colores deben existir antes de que se cree la primera ventana (el login)
            Tema.Inicializar();
            base.OnStartup(e);
        }
    }
}
