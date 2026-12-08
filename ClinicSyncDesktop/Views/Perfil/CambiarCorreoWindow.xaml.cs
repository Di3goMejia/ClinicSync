using ClinicSyncDesktop.Data;
using System;
using System.ComponentModel.DataAnnotations;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace ClinicSyncDesktop.Views
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Windows.Window" />
    /// <seealso cref="System.Windows.Markup.IComponentConnector" />
    public partial class CambiarCorreoWindow : Window
    {
        /// <summary>
        /// The sincronizando
        /// </summary>
        private bool sincronizando;
        /// <summary>
        /// The guardando
        /// </summary>
        private bool guardando;

        /// <summary>
        /// The verde
        /// </summary>
        private static readonly Brush Verde = new SolidColorBrush(Color.FromRgb(32, 145, 70));
        /// <summary>
        /// The rojo
        /// </summary>
        private static readonly Brush Rojo = new SolidColorBrush(Color.FromRgb(221, 53, 78));

        /// <summary>
        /// Gets the error cambio.
        /// </summary>
        /// <value>
        /// The error cambio.
        /// </value>
        public string? ErrorCambio { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="CambiarCorreoWindow"/> class.
        /// </summary>
        public CambiarCorreoWindow()
        {
            InitializeComponent();
            Validar();
        }

        /// <summary>
        /// Validars this instance.
        /// </summary>
        private void Validar()
        {
            if (BtnGuardar == null)
                return;

            string nuevo = TxtNuevoCorreo.Text.Trim();
            string confirmar = TxtConfirmarCorreo.Text.Trim();
            string contrasena = PbContrasena.Password;

            bool nuevoValido = !string.IsNullOrWhiteSpace(nuevo) && new EmailAddressAttribute().IsValid(nuevo);
            bool coinciden = nuevo.Length > 0 && string.Equals(nuevo, confirmar, StringComparison.OrdinalIgnoreCase);

            if (string.IsNullOrWhiteSpace(nuevo) && string.IsNullOrWhiteSpace(confirmar))
            {
                TextoCoincidencia.Text = "";
            }
            else if (!nuevoValido)
            {
                TextoCoincidencia.Text = "Formato de correo no válido.";
                TextoCoincidencia.Foreground = Rojo;
            }
            else if (confirmar.Length == 0)
            {
                TextoCoincidencia.Text = "";
            }
            else if (coinciden)
            {
                TextoCoincidencia.Text = "✔ Los correos coinciden.";
                TextoCoincidencia.Foreground = Verde;
            }
            else
            {
                TextoCoincidencia.Text = "✖ Los correos no coinciden.";
                TextoCoincidencia.Foreground = Rojo;
            }

            BtnGuardar.IsEnabled = !guardando && nuevoValido && coinciden && !string.IsNullOrWhiteSpace(contrasena);
        }

        /// <summary>
        /// Handles the TextChanged event of the Campos control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Controls.TextChangedEventArgs"/> instance containing the event data.</param>
        private void Campos_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            TxtError.Visibility = Visibility.Collapsed;
            Validar();
        }

        /// <summary>
        /// Handles the PasswordChanged event of the Campos control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Campos_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sincronizando) return;
            sincronizando = true;
            TxtContrasenaVisible.Text = PbContrasena.Password;
            sincronizando = false;
            TxtError.Visibility = Visibility.Collapsed;
            Validar();
        }

        /// <summary>
        /// Handles the TextChanged event of the ContrasenaVisible control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Controls.TextChangedEventArgs"/> instance containing the event data.</param>
        private void ContrasenaVisible_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (sincronizando) return;
            sincronizando = true;
            PbContrasena.Password = TxtContrasenaVisible.Text;
            sincronizando = false;
            TxtError.Visibility = Visibility.Collapsed;
            Validar();
        }

        /// <summary>
        /// Handles the Click event of the AlternarVisibilidadContrasena control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void AlternarVisibilidadContrasena_Click(object sender, RoutedEventArgs e)
        {
            bool mostrar = PbContrasena.Visibility == Visibility.Visible;
            PbContrasena.Visibility = mostrar ? Visibility.Collapsed : Visibility.Visible;
            TxtContrasenaVisible.Visibility = mostrar ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// Handles the Click event of the Guardar control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private async void Guardar_Click(object sender, RoutedEventArgs e)
        {
            if (guardando) return;

            Validar();
            if (!BtnGuardar.IsEnabled) return;

            guardando = true;
            BtnGuardar.IsEnabled = false;
            TxtError.Visibility = Visibility.Collapsed;

            try
            {
                await ClienteApi.CambiarMiCorreoAsync(
                    TxtNuevoCorreo.Text.Trim(),
                    PbContrasena.Password);

                DialogResult = true;
            }
            catch (Exception ex)
            {
                ErrorCambio = ex.Message;
                TxtError.Text = ex.Message;
                TxtError.Visibility = Visibility.Visible;
            }
            finally
            {
                guardando = false;
                Validar();
            }
        }

        /// <summary>
        /// Handles the Click event of the Cerrar control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            if (guardando) return;

            bool hayTexto = !string.IsNullOrWhiteSpace(TxtNuevoCorreo.Text) ||
                            !string.IsNullOrWhiteSpace(TxtConfirmarCorreo.Text) ||
                            !string.IsNullOrWhiteSpace(PbContrasena.Password);

            if (hayTexto)
            {
                var confirmar = new ConfirmarDescarteWindow("¿Seguro que desea descartar este cambio?")
                {
                    Owner = this
                };

                if (confirmar.ShowDialog() != true)
                    return;
            }

            DialogResult = false;
        }

        /// <summary>
        /// Handles the MouseLeftButtonDown event of the Encabezado control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs"/> instance containing the event data.</param>
        private void Encabezado_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }
    }
}
