using ClinicSyncDesktop.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ClinicSyncDesktop.Views.Seguridad
{
    public partial class SeguridadView : UserControl
    {
        private Button? botonSeleccionado;

        private readonly Brush colorActivo = 
            new SolidColorBrush(Color.FromRgb(134, 197, 208));

        private readonly Brush colorInactivo =
            new SolidColorBrush(Color.FromRgb(247, 249, 247));

        public SeguridadView()
        {
            InitializeComponent();
            SeleccionarPestana(BtnUsuarios);
        }

        private void Pestana_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is Button boton)
            {
                SeleccionarPestana(boton);
            }
        }

        private void SeleccionarPestana(
            Button boton)
        {
            botonSeleccionado?.Background = colorInactivo;

            boton.Background = colorActivo;
            botonSeleccionado = boton;

            string modulo = boton.Tag?.ToString() ?? "";
            AbrirModulo(modulo);
        }

        private void AbrirModulo(string modulo)
        {
            switch (modulo)
            {
                case "Usuarios":
                    ContenidoSeguridad.Content = new UsuariosView(
                        new UsuariosApiService());
                    break;

                case "Roles":
                    ContenidoSeguridad.Content = new RolesView(
                        new RolesApiService());
                    break;
            }
        }

    }
}
