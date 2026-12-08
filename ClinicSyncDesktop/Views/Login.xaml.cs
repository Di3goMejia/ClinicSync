using ClinicSyncDesktop.Data;
using System;
using System.Net.Http;
using System.Net.Mail;
using System.Windows;
using System.Windows.Controls;
using ClinicSyncDesktop.Views.Auth;
using ClinicSyncDesktop.Validations;

namespace ClinicSync.Views
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Windows.Window" />
    /// <seealso cref="System.Windows.Markup.IComponentConnector" />
    public partial class Login : Window
    {
        /// <summary>
        /// The contrasena visible
        /// </summary>
        private bool contrasenaVisible = false;
        /// <summary>
        /// The iniciando sesion
        /// </summary>
        private bool iniciandoSesion = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="Login"/> class.
        /// </summary>
        public Login()
        {
            InitializeComponent();

            TxtUsuario.Clear();
            TxtContrasena.Clear();
            TxtContrasenaVisible.Clear();

            TxtContrasena.Visibility = Visibility.Visible;
            TxtContrasenaVisible.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Handles the Click event of the BtnMostrarContrasena control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnMostrarContrasena_Click(
            object sender, RoutedEventArgs e)
        {
            contrasenaVisible = !contrasenaVisible;

            if (contrasenaVisible)
            {
                TxtContrasenaVisible.Text = TxtContrasena.Password;

                TxtContrasena.Visibility = Visibility.Collapsed;
                TxtContrasenaVisible.Visibility = Visibility.Visible;

                BtnMostrarContrasena.ToolTip = "Ocultar contraseña";

                TxtContrasenaVisible.Focus();
                TxtContrasenaVisible.CaretIndex =
                    TxtContrasenaVisible.Text.Length;
            }
            else
            {
                TxtContrasena.Password = TxtContrasenaVisible.Text;

                TxtContrasenaVisible.Visibility = Visibility.Collapsed;
                TxtContrasena.Visibility = Visibility.Visible;

                BtnMostrarContrasena.ToolTip = "Mostrar contraseña";

                TxtContrasena.Focus();
            }
        }

        /// <summary>
        /// Handles the Click event of the Acceder control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        /// <exception cref="InvalidOperationException">El servidor no proporcionó un desafío de autenticación válido.</exception>
        private async void Acceder_Click(
            object sender, RoutedEventArgs e)
        {
            if (iniciandoSesion)
                return;

            string usuario = TxtUsuario.Text.Trim();

            string password = contrasenaVisible
                ? TxtContrasenaVisible.Text
                : TxtContrasena.Password;

            var validacion = new ResultadoValidacion();
            validacion.Campo<string?>("Usuario", usuario).Requerido("Ingrese su usuario.");
            validacion.Campo<string?>("Contrasena", password).Requerido("Ingrese su contraseña.");

            bool esCorreo = usuario.Contains('@');
            int maximoIdentificador = esCorreo ? 320 : 64;
            if (usuario.Length > maximoIdentificador)
                validacion.RegistrarError("Usuario",
                    $"El {(esCorreo ? "correo" : "usuario")} no puede superar {maximoIdentificador} caracteres.");

            if (esCorreo && usuario.Length <= 320 &&
                (!MailAddress.TryCreate(usuario, out var direccion) ||
                 !direccion.Address.Equals(usuario, StringComparison.OrdinalIgnoreCase) ||
                 !direccion.Host.Contains('.') ||
                 usuario.Any(char.IsWhiteSpace)))
            {
                validacion.RegistrarError("Usuario", "Ingrese un correo electrónico válido.");
            }

            if (!HelperValidacion.AplicarResultado(validacion,
                new Dictionary<string, Control>
                {
                    ["Usuario"] = TxtUsuario,
                    ["Contrasena"] = TxtContrasena
                },
                mensaje => MessageBox.Show(mensaje, "ClinicSync"),
                () => { }))
                return;

            iniciandoSesion = true;

            Button? boton = sender as Button;
            boton?.IsEnabled = false;

            try
            {
                var resultado = await ClienteApi.IniciarSesionAsync(
                    usuario,
                    password);

                if (resultado.Requiere2fa)
                {
                    if (string.IsNullOrWhiteSpace(resultado.Desafio))
                    {
                        throw new InvalidOperationException(
                            "El servidor no proporcionó un desafío de autenticación válido.");
                    }

                    var ventanaFacial = new VerificarFacialWindow
                    {
                        Owner = this
                    };

                    bool? verificacion = ventanaFacial.ShowDialog();

                    if (verificacion != true ||
                        string.IsNullOrWhiteSpace(ventanaFacial.ImagenBase64))
                    {
                        return;
                    }

                    await ClienteApi.VerificarSegundoFactorAsync(
                        resultado.Desafio,
                        ventanaFacial.ImagenBase64);
                }

                await ClienteApi.ObtenerPerfilAsync();

                MenuPrincipal menu = new();

                Application.Current.MainWindow = menu;
                menu.Show();

                Close();
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    "No se pudo conectar con ClinicSyncServer.\n\n" +
                    "Verificá la URL configurada en appsettings.json o " +
                    "en la variable de entorno CLINICSYNC_API_URL.\n\n" +
                    ex.Message + "\n\n" +
                    ex.InnerException?.Message,
                    "Error de conexión",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo iniciar sesión",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            finally
            {
                TxtContrasena.Clear();
                TxtContrasenaVisible.Clear();

                iniciandoSesion = false;
                boton?.IsEnabled = true;
            }
        }
        /// <summary>
        /// Handles the Click event of the OlvidoContrasena control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void OlvidoContrasena_Click(
        object sender, RoutedEventArgs e)
        {
            var ventana =
                new ClinicSyncDesktop.Views.RecuperacionContrasenaView();

            ventana.Owner = this;

            ventana.ShowDialog();
        }
        /// <summary>
        /// Handles the Click event of the ActivarCuenta control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void ActivarCuenta_Click(
        object sender, RoutedEventArgs e)
        {
            var ventana =
                new ClinicSyncDesktop.Views.ActivacionCuentaView();

            ventana.Owner = this;

            ventana.ShowDialog();
        }
        /// <summary>
        /// Handles the Checked event of the ChkRecordarSesion control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void ChkRecordarSesion_Checked(object sender, RoutedEventArgs e)
        {

        }
    }
}