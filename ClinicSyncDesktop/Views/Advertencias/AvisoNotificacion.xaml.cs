
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace ClinicSyncDesktop.Views
{
    public partial class AvisoNotificacion : UserControl
    {
        private readonly DispatcherTimer temporizador;

        public AvisoNotificacion(
            string mensaje,
            bool exitoso)
        {
            InitializeComponent();

            txtMensaje.Text = mensaje;

            string icono = exitoso
                ? "IconoCheque.png"
                : "IconoError.png";

            imgEstado.Source = new BitmapImage(
                new Uri(
                    "pack://application:,,,/Resources/ImagenesAvisos/" +
                    icono,
                    UriKind.Absolute));

            temporizador = new DispatcherTimer();

            temporizador.Interval =
                TimeSpan.FromSeconds(3);

            temporizador.Tick += Temporizador_Tick;

            temporizador.Start();

            Unloaded += AvisoNotificacion_Unloaded;
        }

        private void Temporizador_Tick(
            object? sender,
            EventArgs e)
        {
            CerrarAviso();
        }

        private void Cerrar_Click(
            object sender,
            RoutedEventArgs e)
        {
            CerrarAviso();
        }

        private void CerrarAviso()
        {
            temporizador.Stop();

            if (Parent is Panel panel)
            {
                panel.Children.Remove(this);
            }
        }

        private void AvisoNotificacion_Unloaded(
            object sender,
            RoutedEventArgs e)
        {
            temporizador.Stop();
        }
    }
}
