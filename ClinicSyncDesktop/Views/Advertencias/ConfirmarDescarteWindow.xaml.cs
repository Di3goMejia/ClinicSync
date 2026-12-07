
using System.Windows;

namespace ClinicSyncDesktop.Views
{
    public partial class ConfirmarDescarteWindow : Window
    {
        public ConfirmarDescarteWindow(string mensaje = "¿Seguro que desea descartar este registro?")
        {
            InitializeComponent();
            txtMensaje.Text = mensaje;
        }

        private void Si_Click(
            object sender,
            RoutedEventArgs e)
        {
            DialogResult = true;
        }

        private void No_Click(
            object sender,
            RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
