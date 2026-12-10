using System.Windows;
using System.Windows.Controls;
using SoleDAMProyecto.Servicios;

namespace SoleDAMProyecto.Ventanas
{
    /// <summary>Muestra los datos del profesor que ha iniciado sesión (los que devolvió la API en el login). Solo lectura.</summary>
    public partial class PerfilWindow : Window
    {
        public PerfilWindow()
        {
            InitializeComponent();

            ProfesorApi? p = Sesion.Profesor;
            NombrePerfilLabel.Text = Sesion.NombreCompleto;
            RolPerfilLabel.Text = Sesion.EsDirector ? "Dirección" : "Docente";

            // El administrador (Dirección) tiene su foto; el resto de usuarios muestra el icono de usuario
            System.Windows.Media.ImageBrush? foto = FotoPerfil.ParaUsuarioActual();
            if (foto != null)
            {
                this.FotoPerfilElipse.Fill = foto;
                IconoPerfil.Visibility = Visibility.Collapsed;
            }

            if (p == null)
                return;

            AnadirCampo("Nombre", "👤", p.Nombre);
            AnadirCampo("Apellidos", "👥", p.Apellidos);
            AnadirCampo("DNI", "🆔", p.Dni);
            AnadirCampo("CP", "📮", p.Cp > 0 ? p.Cp.ToString() : "");
            AnadirCampo("Localidad", "📍", p.Localidad);
            AnadirCampo("Teléfono", "📞", p.Telefono);
            AnadirCampo("Dirección", "🏠", p.Direccion);
            AnadirCampo("Cuerpo", "🏛", p.Cuerpo);
            AnadirCampo("Especialidad", "🎓", p.Especialidad);
            AnadirCampo("Departamento", "🏢", p.Departamento);
        }

        /// <summary>Añade una tarjeta con la etiqueta arriba y el valor dentro de una caja redondeada.</summary>
        private void AnadirCampo(string etiqueta, string icono, string? valor)
        {
            TextBlock txtEtiqueta = new TextBlock
            {
                Text = etiqueta,
                FontSize = 12.5,
                Margin = new Thickness(8, 0, 0, 4)
            };
            txtEtiqueta.SetResourceReference(TextBlock.ForegroundProperty, "C_9CA3AF");

            TextBlock txtIcono = new TextBlock
            {
                Text = icono,
                FontFamily = new System.Windows.Media.FontFamily("Segoe UI Emoji"),
                FontSize = 17,
                Margin = new Thickness(0, 0, 12, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            // Iconos del mismo color que el texto (blancos en modo noche) para que se vean sobre el fondo oscuro
            txtIcono.SetResourceReference(TextBlock.ForegroundProperty, "C_Texto");

            TextBlock txtValor = new TextBlock
            {
                Text = string.IsNullOrWhiteSpace(valor) ? "-" : valor,
                FontSize = 16,
                FontWeight = FontWeights.SemiBold,
                TextTrimming = TextTrimming.CharacterEllipsis,
                VerticalAlignment = VerticalAlignment.Center
            };
            txtValor.SetResourceReference(TextBlock.ForegroundProperty, "C_Texto");

            StackPanel fila = new StackPanel { Orientation = Orientation.Horizontal };
            fila.Children.Add(txtIcono);
            fila.Children.Add(txtValor);

            Border caja = new Border
            {
                Style = (Style)FindResource("CampoCaja"),
                Child = fila
            };

            StackPanel tarjeta = new StackPanel { Margin = new Thickness(8, 0, 8, 16) };
            tarjeta.Children.Add(txtEtiqueta);
            tarjeta.Children.Add(caja);

            CamposGrid.Children.Add(tarjeta);
        }

        private void VolverInicioBoto_Click(object sender, RoutedEventArgs e)
        {
            HomeWindow home = new HomeWindow();
            home.Show();
            this.Close();
        }
    }
}
