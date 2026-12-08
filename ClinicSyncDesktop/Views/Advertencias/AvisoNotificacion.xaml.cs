
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace ClinicSyncDesktop.Views
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Windows.Controls.UserControl" />
    /// <seealso cref="System.Windows.Markup.IComponentConnector" />
    public partial class AvisoNotificacion : UserControl
    {
        /// <summary>
        /// The temporizador
        /// </summary>
        private readonly DispatcherTimer temporizador;

        /// <summary>
        /// Initializes a new instance of the <see cref="AvisoNotificacion"/> class.
        /// </summary>
        /// <param name="mensaje">The mensaje.</param>
        /// <param name="exitoso">if set to <c>true</c> [exitoso].</param>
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

        /// <summary>
        /// Temporizadors the tick.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void Temporizador_Tick(
            object? sender,
            EventArgs e)
        {
            CerrarAviso();
        }

        /// <summary>
        /// Handles the Click event of the Cerrar control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Cerrar_Click(
            object sender,
            RoutedEventArgs e)
        {
            CerrarAviso();
        }

        /// <summary>
        /// Cerrars the aviso.
        /// </summary>
        private void CerrarAviso()
        {
            temporizador.Stop();

            if (Parent is Panel panel)
            {
                panel.Children.Remove(this);
            }
        }

        /// <summary>
        /// Handles the Unloaded event of the AvisoNotificacion control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void AvisoNotificacion_Unloaded(
            object sender,
            RoutedEventArgs e)
        {
            temporizador.Stop();
        }
    }
}
