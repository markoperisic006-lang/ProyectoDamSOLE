using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SoleDAMProyecto.Servicios
{
    /// <summary>Foto de perfil del usuario actual. Solo Dirección tiene foto (Recursos/admin.png); el resto usa el icono de usuario.</summary>
    public static class FotoPerfil
    {
        /// <summary>Pincel con la foto para rellenar un círculo, o null si el usuario no tiene foto.</summary>
        public static ImageBrush? ParaUsuarioActual()
        {
            if (!Sesion.EsDirector)
                return null;

            try
            {
                BitmapImage imagen = new BitmapImage(new Uri("pack://application:,,,/Recursos/admin.png"));
                return new ImageBrush(imagen) { Stretch = Stretch.UniformToFill };
            }
            catch
            {
                return null;   // si no se encuentra la imagen, se queda el icono
            }
        }
    }
}
