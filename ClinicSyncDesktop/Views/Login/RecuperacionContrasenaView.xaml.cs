using ClinicSyncDesktop.Data;
using ClinicSyncDesktop.Validations;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Threading.Tasks;

namespace ClinicSyncDesktop.Views
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Windows.Window" />
    /// <seealso cref="System.Windows.Markup.IComponentConnector" />
    public partial class RecuperacionContrasenaView : Window
    {
        /// <summary>
        /// The enviando
        /// </summary>
        private bool enviando = false;

        /// <summary>
        /// The color error
        /// </summary>
        private readonly Brush colorError =
            Brushes.Red;

        /// <summary>
        /// The color normal
        /// </summary>
        private readonly Brush colorNormal =
            Brushes.LightGray;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecuperacionContrasenaView"/> class.
        /// </summary>
        public RecuperacionContrasenaView()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Mostrars the error.
        /// </summary>
        /// <param name="campo">The campo.</param>
        /// <param name="etiqueta">The etiqueta.</param>
        /// <param name="mensaje">The mensaje.</param>
        private void MostrarError(
            Control campo,
            TextBlock etiqueta,
            string mensaje)
        {
            campo.BorderBrush = colorError;
            campo.BorderThickness = new Thickness(2);

            etiqueta.Text = mensaje;
            etiqueta.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Limpiars the error.
        /// </summary>
        /// <param name="campo">The campo.</param>
        /// <param name="etiqueta">The etiqueta.</param>
        private void LimpiarError(
            Control campo,
            TextBlock etiqueta)
        {
            campo.BorderBrush = colorNormal;
            campo.BorderThickness = new Thickness(1);

            etiqueta.Text = "";
            etiqueta.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Mostrars the mensaje general.
        /// </summary>
        /// <param name="mensaje">The mensaje.</param>
        /// <param name="esError">if set to <c>true</c> [es error].</param>
        private void MostrarMensajeGeneral(
            string mensaje,
            bool esError = true)
        {
            LblMensajeGeneral.Text = mensaje;

            LblMensajeGeneral.Foreground =
                esError ? Brushes.DarkRed : Brushes.DarkGreen;

            LblMensajeGeneral.Visibility =
                Visibility.Visible;
        }

        /// <summary>
        /// Limpiars the mensaje general.
        /// </summary>
        private void LimpiarMensajeGeneral()
        {
            LblMensajeGeneral.Text = "";
            LblMensajeGeneral.Visibility =
                Visibility.Collapsed;
        }

        /// <summary>
        /// Validars the correo.
        /// </summary>
        /// <returns></returns>
        private bool ValidarCorreo()
        {
            string correo = TxtCorreo.Text.Trim();

            LimpiarError(TxtCorreo, LblErrorCorreo);
            var resultado = new ResultadoValidacion();
            resultado.Campo<string?>("Correo", correo)
                .Requerido("El correo electrónico es obligatorio.")
                .CorreoValido("Ingrese un correo electrónico válido.");
            if (resultado.EsValido) return true;
            MostrarError(TxtCorreo, LblErrorCorreo, resultado.Errores[0].Mensaje);
            return false;
        }

        /// <summary>
        /// Validars the codigo.
        /// </summary>
        /// <returns></returns>
        private bool ValidarCodigo()
        {
            string codigo = TxtCodigo.Text.Trim();

            LimpiarError(TxtCodigo, LblErrorCodigo);
            var resultado = new ResultadoValidacion();
            resultado.Campo<string?>("Codigo", codigo)
                .Requerido("El código de recuperación es obligatorio.")
                .CodigoNumerico(6, "El código debe tener exactamente 6 dígitos.");
            if (resultado.EsValido) return true;
            MostrarError(TxtCodigo, LblErrorCodigo, resultado.Errores[0].Mensaje);
            return false;
        }

        /// <summary>
        /// Validars the nueva password.
        /// </summary>
        /// <returns></returns>
        private bool ValidarNuevaPassword()
        {
            string password = TxtNuevaPassword.Password;

            LimpiarError(TxtNuevaPassword, LblErrorPassword);

            var resultado = new ValidadorNuevaContrasena().ValidarNueva(password);
            if (resultado.EsValido)
                return true;
            MostrarError(TxtNuevaPassword, LblErrorPassword, resultado.Errores[0].Mensaje);
            return false;
        }
        /// <summary>
        /// Validars the confirmar password.
        /// </summary>
        /// <returns></returns>
        private bool ValidarConfirmarPassword()
        {
            string password = TxtNuevaPassword.Password;
            string confirmar = TxtConfirmarPassword.Password;

            LimpiarError(TxtConfirmarPassword, LblErrorConfirmar);

            var resultado = new ValidadorNuevaContrasena().ValidarConfirmacion(
                new EntradaNuevaContrasena(password, confirmar));
            if (resultado.EsValido)
                return true;
            MostrarError(TxtConfirmarPassword, LblErrorConfirmar, resultado.Errores[0].Mensaje);
            return false;
        }
        /// <summary>
        /// Handles the Click event of the BtnEnviarCodigo control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private async void BtnEnviarCodigo_Click(
            object sender,
            RoutedEventArgs e)
        {
            LimpiarMensajeGeneral();

            if (!ValidarCorreo())
                return;

            await EnviarCodigoAsync();
        }

        /// <summary>
        /// Enviars the codigo asynchronous.
        /// </summary>
        private async Task EnviarCodigoAsync()
        {
            if (enviando)
                return;

            enviando = true;

            BtnEnviarCodigo.IsEnabled = false;
            BtnReenviar.IsEnabled = false;

            try
            {
                await ClienteApi.SolicitarCodigoAsync(
                    TxtCorreo.Text.Trim());

                PanelCorreo.Visibility =
                    Visibility.Collapsed;

                PanelCodigo.Visibility =
                    Visibility.Visible;

                PanelNuevaPassword.Visibility =
                    Visibility.Collapsed;

                TxtCodigo.Clear();

                MostrarMensajeGeneral(
                    "Si el correo está registrado, " +
                    "recibirá un código de recuperación.",
                    false);

                TxtCodigo.Focus();
            }
            catch (Exception ex)
            {
                MostrarMensajeGeneral(
                    "Error: " + ex.Message);
            }
            finally
            {
                enviando = false;

                BtnEnviarCodigo.IsEnabled = true;
                BtnReenviar.IsEnabled = true;
            }
        }

        /// <summary>
        /// Handles the Click event of the BtnContinuar control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private async void BtnContinuar_Click(object sender, RoutedEventArgs e)
        {
            LimpiarMensajeGeneral();

            if (enviando)
                return;

            if (!ValidarCodigo())
                return;

            enviando = true;

            BtnContinuar.IsEnabled = false;
            BtnReenviar.IsEnabled = false;
            TxtCodigo.IsEnabled = false;

            try
            {
                await ClienteApi.ValidarCodigoRecuperacionAsync(
                    TxtCorreo.Text.Trim(),
                    TxtCodigo.Text.Trim());

                PanelCodigo.Visibility =
                    Visibility.Collapsed;

                PanelNuevaPassword.Visibility =
                    Visibility.Visible;

                TxtNuevaPassword.Focus();
            }
            catch (System.Net.Http.HttpRequestException)
            {
                MostrarMensajeGeneral(
                    "No se pudo conectar con el servidor. " +
                    "Intente nuevamente.");
            }
            catch (TaskCanceledException)
            {
                MostrarMensajeGeneral(
                    "El servidor tardó demasiado en responder. " +
                    "Intente nuevamente.");
            }
            catch (Exception ex)
            {
                MostrarError(
                    TxtCodigo,
                    LblErrorCodigo,
                    ex.Message);
            }
            finally
            {
                enviando = false;

                BtnContinuar.IsEnabled = true;
                BtnReenviar.IsEnabled = true;
                TxtCodigo.IsEnabled = true;

                if (PanelCodigo.Visibility == Visibility.Visible)
                {
                    TxtCodigo.Focus();
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the BtnGuardarPassword control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private async void BtnGuardarPassword_Click(
            object sender,
            RoutedEventArgs e)
        {
            LimpiarMensajeGeneral();
            bool passwordValida =
                ValidarNuevaPassword();
            bool confirmacionValida =
                ValidarConfirmarPassword();
            if (!passwordValida || !confirmacionValida)
                return;

            BtnGuardarPassword.IsEnabled = false;

            try
            {
                await ClienteApi.RestablecerPasswordAsync(
                    TxtCorreo.Text.Trim(),
                    TxtCodigo.Text.Trim(),
                    TxtNuevaPassword.Password,
                    TxtConfirmarPassword.Password);

                PanelNuevaPassword.Visibility =
                    Visibility.Collapsed;

                TxtNuevaPassword.Clear();
                TxtConfirmarPassword.Clear();

                MostrarMensajeGeneral(
                    "¡Contraseña restablecida correctamente! " +
                    "Puede regresar e iniciar sesión.",
                    false);
            }
            catch (Exception ex)
            {
                string mensaje = ex.Message;

                if (mensaje.Contains("código",
                        StringComparison.OrdinalIgnoreCase) ||
                    mensaje.Contains("token",
                        StringComparison.OrdinalIgnoreCase) ||
                    mensaje.Contains("expir",
                        StringComparison.OrdinalIgnoreCase) ||
                    mensaje.Contains("caduc",
                        StringComparison.OrdinalIgnoreCase) ||
                    mensaje.Contains("enlace",
                        StringComparison.OrdinalIgnoreCase))
                {
                    PanelNuevaPassword.Visibility =
                        Visibility.Collapsed;

                    PanelCodigo.Visibility =
                        Visibility.Visible;

                    MostrarError(
                        TxtCodigo,
                        LblErrorCodigo,
                        "El código es incorrecto o ha caducado. " +
                        "Solicite uno nuevo si es necesario.");

                    TxtCodigo.Focus();
                }
                else
                {
                    MostrarMensajeGeneral(
                        "No se pudo restablecer la contraseña. " +
                        mensaje);
                }
            }
            finally
            {
                BtnGuardarPassword.IsEnabled = true;
            }
        }
        /// <summary>
        /// Handles the Click event of the BtnReenviar control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private async void BtnReenviar_Click(
            object sender,
            RoutedEventArgs e)
        {
            LimpiarMensajeGeneral();

            if (!ValidarCorreo())
            {
                PanelCodigo.Visibility =
                    Visibility.Collapsed;

                PanelCorreo.Visibility =
                    Visibility.Visible;

                return;
            }

            await EnviarCodigoAsync();
        }
        /// <summary>
        /// Handles the PreviewTextInput event of the TxtCodigo control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="TextCompositionEventArgs"/> instance containing the event data.</param>
        private void TxtCodigo_PreviewTextInput(
            object sender,
            TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(
                e.Text,
                @"^[0-9]+$");
        }

        /// <summary>
        /// Handles the TextChanged event of the TxtCorreo control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="TextChangedEventArgs"/> instance containing the event data.</param>
        private void TxtCorreo_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            LimpiarError(
                TxtCorreo,
                LblErrorCorreo);
        }

        /// <summary>
        /// Handles the TextChanged event of the TxtCodigo control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="TextChangedEventArgs"/> instance containing the event data.</param>
        private void TxtCodigo_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            LimpiarError(
                TxtCodigo,
                LblErrorCodigo);
        }

        /// <summary>
        /// Handles the PasswordChanged event of the TxtNuevaPassword control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void TxtNuevaPassword_PasswordChanged(
            object sender,
            RoutedEventArgs e)
        {
            LimpiarError(
                TxtNuevaPassword,
                LblErrorPassword);

            LimpiarError(
                TxtConfirmarPassword,
                LblErrorConfirmar);
        }

        /// <summary>
        /// Handles the PasswordChanged event of the TxtConfirmarPassword control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void TxtConfirmarPassword_PasswordChanged(
            object sender,
            RoutedEventArgs e)
        {
            LimpiarError(
                TxtConfirmarPassword,
                LblErrorConfirmar);
        }

        /// <summary>
        /// Handles the Click event of the BtnRegresar control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnRegresar_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }
    }
}


