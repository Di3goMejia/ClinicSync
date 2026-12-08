using ClinicSyncDesktop.Services;
using ClinicSyncDesktop.Validations;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Controls;
using ClinicSyncDesktop.Models;
using Microsoft.Win32;
using System.IO;
using System.Windows.Media.Imaging;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Controls.Primitives;

namespace ClinicSyncDesktop.Views.Seguridad;

/// <summary>
/// 
/// </summary>
/// <seealso cref="System.Windows.Window" />
/// <seealso cref="System.Windows.Markup.IComponentConnector" />
public partial class EditarUsuarioWindow : Window
{
    /// <summary>
    /// The usuarios
    /// </summary>
    private readonly UsuariosApiService _usuarios;
    /// <summary>
    /// The roles
    /// </summary>
    private readonly RolesApiService _roles;
    /// <summary>
    /// The original
    /// </summary>
    private readonly UsuarioDetalle _original;
    /// <summary>
    /// The guardando
    /// </summary>
    private bool _guardando;
    /// <summary>
    /// The popup calendario
    /// </summary>
    private Popup? popupCalendario;
    /// <summary>
    /// The actualizando fecha
    /// </summary>
    private bool actualizandoFecha = false;

    /// <summary>
    /// Gets a value indicating whether [error al guardar].
    /// </summary>
    /// <value>
    ///   <c>true</c> if [error al guardar]; otherwise, <c>false</c>.
    /// </value>
    public bool ErrorAlGuardar { get; private set; }
    /// <summary>
    /// Gets the mensaje error.
    /// </summary>
    /// <value>
    /// The mensaje error.
    /// </value>
    public string MensajeError { get; private set; } = "No fue posible actualizar el usuario.";

    /// <summary>
    /// Initializes a new instance of the <see cref="EditarUsuarioWindow"/> class.
    /// </summary>
    /// <param name="usuario">The usuario.</param>
    /// <param name="usuarios">The usuarios.</param>
    /// <param name="roles">The roles.</param>
    public EditarUsuarioWindow(
        UsuarioDetalle usuario,
        UsuariosApiService usuarios,
        RolesApiService roles)
    {
        InitializeComponent();

        _original = usuario;
        _usuarios = usuarios;
        _roles = roles;

        dpNacimiento.DisplayDateStart = new DateTime(1900, 1, 1);
        dpNacimiento.DisplayDateEnd = DateTime.Today.AddYears(-18);

        CargarDatos();

        TxtIdentidad.TextChanged += (_, _) => LimpiarError();
        TxtNombres.TextChanged += (_, _) => LimpiarError();
        TxtApellidos.TextChanged += (_, _) => LimpiarError();
        TxtTelefono.TextChanged += (_, _) => LimpiarError();
        TxtFechaNacimiento.TextChanged += (_, _) => LimpiarError();
        CmbGenero.SelectionChanged += (_, _) => LimpiarError();
        CmbRol.SelectionChanged += (_, _) => LimpiarError();
        TxtNombreUsuario.TextChanged += (_, _) => LimpiarError();
        TxtCorreo.TextChanged += (_, _) => LimpiarError();

        Loaded += async (_, _) =>
        {
            CmbRol.ItemsSource = await _roles.ListarAsync(activo: true);
            CmbRol.SelectedValue = _original.IdRol;

            if (!string.IsNullOrWhiteSpace(_original.ImagenPerfil))
            {
                try
                {
                    var bytes = await _usuarios.DescargarImagenPerfilAsync(
                        _original.IdUsuario);

                    using var stream = new MemoryStream(bytes);

                    var imagen = new BitmapImage();
                    imagen.BeginInit();
                    imagen.CacheOption = BitmapCacheOption.OnLoad;
                    imagen.StreamSource = stream;
                    imagen.EndInit();

                    ((Image)FindName("ImgPerfil")).Source = imagen;

                    TxtImagen.Text = _original.ImagenPerfil;
                    BtnQuitarImagen.Visibility = Visibility.Visible;
                }
                catch { }
            }
        };
    }

    /// <summary>
    /// Cargars the datos.
    /// </summary>
    private void CargarDatos()
    {
        TxtIdentidad.Text = _original.Identidad;
        TxtNombres.Text = _original.Nombres;
        TxtApellidos.Text = _original.Apellidos;

        TxtFechaNacimiento.Text =
            _original.FechaNacimiento.ToString("yyyy/MM/dd");

        if (FechaEnRango(_original.FechaNacimiento.ToDateTime(TimeOnly.MinValue)))
        {
            EstablecerFecha(
                _original.FechaNacimiento.ToDateTime(TimeOnly.MinValue));
        }

        TxtTelefono.Text = _original.Telefono;
        TxtNombreUsuario.Text = _original.NombreUsuario;
        TxtCorreo.Text = _original.CorreoLogin;
        TxtEstado.Text = _original.Estado;

        bool pendiente = _original.Estado.Equals(
            "PENDIENTE",
            StringComparison.OrdinalIgnoreCase);

        BtnReenviar.Visibility = pendiente
            ? Visibility.Visible
            : Visibility.Collapsed;

        BtnCambiarEstado.Visibility = pendiente
            ? Visibility.Collapsed
            : Visibility.Visible;

        BtnRestablecer.Visibility = pendiente
            ? Visibility.Collapsed
            : Visibility.Visible;

        bool inactivo =
            _original.Estado.Equals(
                "INACTIVO",
                StringComparison.OrdinalIgnoreCase)
            ||
            _original.Estado.Equals(
                "DESACTIVADO",
                StringComparison.OrdinalIgnoreCase);

        BtnCambiarEstado.Content = inactivo
            ? "Reactivar usuario"
            : "Desactivar usuario";

        CmbGenero.SelectedIndex = _original.Genero == 'F' ? 0 : 1;
    }

    /// <summary>
    /// Handles the Click event of the Datos control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    private void Datos_Click(object sender, RoutedEventArgs e)
    {
        LimpiarError();
        PanelDatos.Visibility = Visibility.Visible;
        PanelCuenta.Visibility = Visibility.Collapsed;
    }

    /// <summary>
    /// Handles the Click event of the Cuenta control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    private void Cuenta_Click(object sender, RoutedEventArgs e)
    {
        LimpiarError();
        PanelDatos.Visibility = Visibility.Collapsed;
        PanelCuenta.Visibility = Visibility.Visible;
    }

    /// <summary>
    /// Limpiars the error.
    /// </summary>
    private void LimpiarError()
    {
        TxtError.Text = string.Empty;
        TxtError.Visibility = Visibility.Collapsed;
    }

    /// <summary>
    /// Validars this instance.
    /// </summary>
    /// <returns></returns>
    private bool Validar()
    {
        LimpiarError();

        var resultado = new ValidadorUsuario().Validar(
            new EntradaUsuario(
                TxtIdentidad.Text.Trim(),
                TxtNombres.Text.Trim(),
                TxtApellidos.Text.Trim(),
                TxtTelefono.Text.Trim(),
                TxtFechaNacimiento.Text.Trim(),
                CmbGenero.SelectedItem,
                CmbRol.SelectedItem,
                TxtNombreUsuario.Text.Trim(),
                TxtCorreo.Text.Trim()));

        var controles = new Dictionary<string, Control>
        {
            [nameof(EntradaUsuario.Identidad)] = TxtIdentidad,
            [nameof(EntradaUsuario.Nombres)] = TxtNombres,
            [nameof(EntradaUsuario.Apellidos)] = TxtApellidos,
            [nameof(EntradaUsuario.Telefono)] = TxtTelefono,
            [nameof(EntradaUsuario.TextoFechaNacimiento)] = TxtFechaNacimiento,
            [nameof(EntradaUsuario.Genero)] = CmbGenero,
            [nameof(EntradaUsuario.Rol)] = CmbRol,
            [nameof(EntradaUsuario.NombreUsuario)] = TxtNombreUsuario,
            [nameof(EntradaUsuario.Correo)] = TxtCorreo
        };

        var primerError = resultado.Errores.FirstOrDefault();

        var campoError =
            primerError is not null &&
            controles.TryGetValue(primerError.Campo, out var control)
                ? control
                : TxtIdentidad;

        return HelperValidacion.AplicarResultado(
            resultado,
            controles,
            mensaje => Error(mensaje, campoError),
            LimpiarError);
    }

    /// <summary>
    /// Errors the specified mensaje.
    /// </summary>
    /// <param name="mensaje">The mensaje.</param>
    /// <param name="campo">The campo.</param>
    /// <returns></returns>
    private bool Error(string mensaje, UIElement campo)
    {
        if (campo == TxtNombreUsuario || campo == TxtCorreo)
        {
            PanelDatos.Visibility = Visibility.Collapsed;
            PanelCuenta.Visibility = Visibility.Visible;
        }
        else
        {
            PanelDatos.Visibility = Visibility.Visible;
            PanelCuenta.Visibility = Visibility.Collapsed;
        }

        TxtError.Foreground = new SolidColorBrush(
            System.Windows.Media.Color.FromRgb(0xB3, 0x26, 0x1E));

        TxtError.Text = mensaje;
        TxtError.Visibility = Visibility.Visible;

        campo.Focus();

        return false;
    }

    /// <summary>
    /// Handles the Click event of the Calendario control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    private void Calendario_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button boton)
            return;

        if (popupCalendario != null && popupCalendario.IsOpen)
        {
            popupCalendario.IsOpen = false;
            return;
        }

        System.Windows.Controls.Calendar calendario =
            new System.Windows.Controls.Calendar
            {
                DisplayDateStart = new DateTime(1900, 1, 1),
                DisplayDateEnd = DateTime.Today.AddYears(-18),
                DisplayMode = CalendarMode.Month,
                SelectionMode = CalendarSelectionMode.SingleDate,
                Background = Brushes.White
            };

        if (TryObtenerFecha(out DateTime fechaEscrita) &&
            FechaEnRango(fechaEscrita))
        {
            calendario.DisplayDate = fechaEscrita;
            calendario.SelectedDate = fechaEscrita;
        }

        Border contenedor = new()
        {
            Background = Brushes.White,
            BorderBrush = new SolidColorBrush(
                Color.FromRgb(217, 221, 216)),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(5),
            Child = calendario
        };

        popupCalendario = new Popup
        {
            PlacementTarget = boton,
            Placement = PlacementMode.Bottom,
            AllowsTransparency = true,
            StaysOpen = false,
            Child = contenedor
        };

        calendario.SelectedDatesChanged += (s, args) =>
        {
            if (calendario.SelectedDate.HasValue)
            {
                DateTime fecha =
                    calendario.SelectedDate.Value.Date;

                if (FechaEnRango(fecha))
                {
                    EstablecerFecha(fecha);
                    popupCalendario.IsOpen = false;
                }
            }
        };

        popupCalendario.IsOpen = true;
    }

    /// <summary>
    /// Fechas the en rango.
    /// </summary>
    /// <param name="fecha">The fecha.</param>
    /// <returns></returns>
    private bool FechaEnRango(DateTime fecha)
    {
        return fecha.Date <= DateTime.Today.AddYears(-18) &&
               fecha.Year >= 1900;
    }

    /// <summary>
    /// Tries the obtener fecha.
    /// </summary>
    /// <param name="fecha">The fecha.</param>
    /// <returns></returns>
    private bool TryObtenerFecha(out DateTime fecha)
    {
        return DateTime.TryParseExact(
            TxtFechaNacimiento.Text.Trim(),
            "yyyy/MM/dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out fecha);
    }

    /// <summary>
    /// Establecers the fecha.
    /// </summary>
    /// <param name="fecha">The fecha.</param>
    private void EstablecerFecha(DateTime fecha)
    {
        actualizandoFecha = true;

        dpNacimiento.SelectedDate = fecha.Date;

        TxtFechaNacimiento.Text =
            fecha.ToString(
                "yyyy/MM/dd",
                CultureInfo.InvariantCulture);

        TxtFechaNacimiento.CaretIndex =
            TxtFechaNacimiento.Text.Length;

        TxtPlaceholderFecha.Visibility =
            Visibility.Collapsed;

        actualizandoFecha = false;

        LimpiarError();
    }

    /// <summary>
    /// Handles the TextChanged event of the TxtFechaNacimiento control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="TextChangedEventArgs"/> instance containing the event data.</param>
    private void TxtFechaNacimiento_TextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        if (actualizandoFecha ||
            TxtPlaceholderFecha == null ||
            dpNacimiento == null)
            return;

        actualizandoFecha = true;

        string numeros = Regex.Replace(
            TxtFechaNacimiento.Text,
            @"\D",
            "");

        if (numeros.Length > 8)
            numeros = numeros.Substring(0, 8);

        string fechaFormateada = numeros;

        if (numeros.Length >= 4)
        {
            fechaFormateada =
                string.Concat(numeros.AsSpan(0, 4), "/");

            if (numeros.Length > 4)
            {
                int cantidadMes =
                    Math.Min(numeros.Length - 4, 2);

                fechaFormateada +=
                    numeros.Substring(4, cantidadMes);

                if (numeros.Length >= 6)
                {
                    fechaFormateada += "/";

                    if (numeros.Length > 6)
                        fechaFormateada += numeros.Substring(6);
                }
            }
        }

        TxtFechaNacimiento.Text = fechaFormateada;

        TxtFechaNacimiento.CaretIndex =
            fechaFormateada.Length;

        TxtPlaceholderFecha.Visibility =
            string.IsNullOrEmpty(fechaFormateada)
                ? Visibility.Visible
                : Visibility.Collapsed;

        dpNacimiento.SelectedDate = null;

        actualizandoFecha = false;
    }

    /// <summary>
    /// Handles the LostFocus event of the TxtFechaNacimiento control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    private void TxtFechaNacimiento_LostFocus(
        object sender,
        RoutedEventArgs e)
    {
        string texto = TxtFechaNacimiento.Text.Trim();

        if (string.IsNullOrWhiteSpace(texto))
            return;

        if (!TryObtenerFecha(out DateTime fecha))
        {
            Error(
                "Ingresa una fecha válida (YYYY/MM/DD).",
                TxtFechaNacimiento);

            return;
        }

        if (fecha.Year < 1900)
        {
            Error(
                "Ingresa una fecha de nacimiento válida.",
                TxtFechaNacimiento);

            return;
        }

        if (!FechaEnRango(fecha))
        {
            Error(
                "El usuario debe tener al menos 18 años.",
                TxtFechaNacimiento);

            return;
        }

        EstablecerFecha(fecha);
    }

    /// <summary>
    /// Handles the SelectedDateChanged event of the dpNacimiento control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="SelectionChangedEventArgs"/> instance containing the event data.</param>
    private void dpNacimiento_SelectedDateChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (actualizandoFecha ||
            dpNacimiento.SelectedDate == null)
            return;

        DateTime fecha =
            dpNacimiento.SelectedDate.Value.Date;

        if (!FechaEnRango(fecha))
        {
            dpNacimiento.SelectedDate = null;

            Error(
                "El usuario debe tener al menos 18 años.",
                TxtFechaNacimiento);

            return;
        }

        EstablecerFecha(fecha);
    }

    /// <summary>
    /// Handles the Click event of the Guardar control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    /// <exception cref="InvalidOperationException">La fecha de nacimiento no es válida.</exception>
    private async void Guardar_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (_guardando || !Validar())
            return;

        try
        {
            _guardando = true;

            var nuevoUsuario = TxtNombreUsuario.Text.Trim();
            var nuevoCorreo = TxtCorreo.Text.Trim();

            bool cambioUsuario = !string.Equals(
                _original.NombreUsuario,
                nuevoUsuario,
                StringComparison.OrdinalIgnoreCase);

            bool cambioCorreo = !string.Equals(
                _original.CorreoLogin,
                nuevoCorreo,
                StringComparison.OrdinalIgnoreCase);

            string? passwordAdmin = null;

            if (cambioCorreo)
            {
                passwordAdmin = SolicitarPassword(
                    "Confirma el cambio de correo de acceso ingresando tu contraseña:");

                if (passwordAdmin is null)
                    return;
            }

            await _usuarios.ModificarAsync(
                _original.IdUsuario,
                new
                {
                    identidad = ValidadorUsuario.NormalizarIdentidad(
                        TxtIdentidad.Text),

                    nombres = ValidadorUsuario.NormalizarTexto(
                        TxtNombres.Text),

                    apellidos = ValidadorUsuario.NormalizarTexto(
                        TxtApellidos.Text),

                    fechaNacimiento = DateOnly.FromDateTime(
                        ValidadorUsuario.TryParseFechaNacimiento(
                            TxtFechaNacimiento.Text,
                            out var fecha)
                                ? fecha
                                : throw new InvalidOperationException(
                                    "La fecha de nacimiento no es válida.")),

                    genero = ((ComboBoxItem)CmbGenero.SelectedItem)
                        .Tag.ToString()![0],

                    telefono = ValidadorUsuario.NormalizarTelefono(
                        TxtTelefono.Text),

                    correoContacto = _original.CorreoContacto
                });

            var rol = (Rol)CmbRol.SelectedItem;

            if (_original.IdRol != rol.IdRol)
            {
                await _usuarios.ModificarRolAsync(
                    _original.IdUsuario,
                    rol.IdRol);
            }

            if (cambioUsuario)
            {
                await _usuarios.CambiarNombreUsuarioAsync(
                    _original.IdUsuario,
                    nuevoUsuario);
            }

            if (cambioCorreo && passwordAdmin is not null)
            {
                await _usuarios.CambiarCorreoLoginAsync(
                    _original.IdUsuario,
                    nuevoCorreo,
                    passwordAdmin);
            }

            DialogResult = true;
        }
        catch (Exception ex)
        {
            ErrorAlGuardar = true;
            MensajeError = ex.Message;

            TxtError.Foreground = new SolidColorBrush(
                System.Windows.Media.Color.FromRgb(0xB3, 0x26, 0x1E));

            TxtError.Text = MensajeError;
            TxtError.Visibility = Visibility.Visible;
        }
        finally
        {
            _guardando = false;
        }
    }

    /// <summary>
    /// Handles the Click event of the SeleccionarImagen control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    private async void SeleccionarImagen_Click(
        object sender,
        RoutedEventArgs e)
    {
        var dialogo = new OpenFileDialog
        {
            Filter = "Imágenes (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
        };

        if (dialogo.ShowDialog() != true)
            return;

        var errorImagen =
            ValidadorUsuario.ValidarImagenArchivo(dialogo.FileName);

        if (errorImagen is not null)
        {
            TxtError.Foreground = new SolidColorBrush(
                Color.FromRgb(0xB3, 0x26, 0x1E));

            TxtError.Text = errorImagen;
            TxtError.Visibility = Visibility.Visible;

            return;
        }

        LimpiarError();

        try
        {
            await _usuarios.SubirImagenPerfilAsync(
                _original.IdUsuario,
                dialogo.FileName);

            using var stream = File.OpenRead(dialogo.FileName);

            var imagen = new BitmapImage();
            imagen.BeginInit();
            imagen.CacheOption = BitmapCacheOption.OnLoad;
            imagen.StreamSource = stream;
            imagen.EndInit();

            ((Image)FindName("ImgPerfil")).Source = imagen;

            TxtImagen.Text = dialogo.FileName;
            BtnQuitarImagen.Visibility = Visibility.Visible;
        }
        catch (Exception ex)
        {
            TxtError.Foreground = new SolidColorBrush(
                Color.FromRgb(0xB3, 0x26, 0x1E));

            TxtError.Text = ex.Message;
            TxtError.Visibility = Visibility.Visible;
        }
    }

    /// <summary>
    /// Handles the Click event of the QuitarImagen control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    private void QuitarImagen_Click(
        object sender,
        RoutedEventArgs e)
    {
        TxtImagen.Text = string.Empty;
        ((Image)FindName("ImgPerfil")).Source = null;
        BtnQuitarImagen.Visibility = Visibility.Collapsed;
    }

    /// <summary>
    /// Handles the Click event of the Reenviar control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    private async void Reenviar_Click(
        object sender,
        RoutedEventArgs e)
    {
        try
        {
            await _usuarios.ReenviarActivacionAsync(
                _original.IdUsuario);

            MostrarConfirmacion(
                "La solicitud de activación fue reenviada.");
        }
        catch (Exception ex)
        {
            TxtError.Foreground = new SolidColorBrush(
                Color.FromRgb(0xB3, 0x26, 0x1E));

            TxtError.Text = ex.Message;
            TxtError.Visibility = Visibility.Visible;
        }
    }

    /// <summary>
    /// Handles the Click event of the CambiarEstado control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    private async void CambiarEstado_Click(
        object sender,
        RoutedEventArgs e)
    {
        bool inactivo =
            _original.Estado.Equals(
                "INACTIVO",
                StringComparison.OrdinalIgnoreCase)
            ||
            _original.Estado.Equals(
                "DESACTIVADO",
                StringComparison.OrdinalIgnoreCase);

        var password = SolicitarPassword(
            inactivo
                ? "Confirma la reactivación ingresando tu contraseña:"
                : "Confirma la desactivación ingresando tu contraseña:");

        if (password is null)
            return;

        try
        {
            if (inactivo)
            {
                await _usuarios.ReactivarAsync(
                    _original.IdUsuario,
                    password);

                _original.Estado = "ACTIVO";
                TxtEstado.Text = "ACTIVO";
                BtnCambiarEstado.Content = "Desactivar usuario";
            }
            else
            {
                await _usuarios.DesactivarAsync(
                    _original.IdUsuario,
                    password);

                _original.Estado = "INACTIVO";
                TxtEstado.Text = "INACTIVO";
                BtnCambiarEstado.Content = "Reactivar usuario";
            }

            MostrarConfirmacion(
                inactivo
                    ? "El usuario fue reactivado."
                    : "El usuario fue desactivado.");
        }
        catch (Exception ex)
        {
            TxtError.Foreground = new SolidColorBrush(
                Color.FromRgb(0xB3, 0x26, 0x1E));

            TxtError.Text = ex.Message;
            TxtError.Visibility = Visibility.Visible;
        }
    }

    /// <summary>
    /// Handles the Click event of the Restablecer control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    private async void Restablecer_Click(
        object sender,
        RoutedEventArgs e)
    {
        var password = SolicitarPassword(
            "Confirma la solicitud ingresando tu contraseña:");

        if (password is null)
            return;

        try
        {
            await _usuarios.RestablecerPasswordAsync(
                _original.IdUsuario,
                password);

            MostrarConfirmacion(
                "La solicitud fue enviada al usuario.");
        }
        catch (Exception ex)
        {
            TxtError.Foreground = new SolidColorBrush(
                Color.FromRgb(0xB3, 0x26, 0x1E));

            TxtError.Text = ex.Message;
            TxtError.Visibility = Visibility.Visible;
        }
    }

    /// <summary>
    /// Solicitars the password.
    /// </summary>
    /// <param name="mensaje">The mensaje.</param>
    /// <returns></returns>
    private string? SolicitarPassword(string mensaje)
    {
        var dialogo = new SolicitarPasswordWindow(mensaje)
        {
            Owner = this
        };

        return dialogo.ShowDialog() == true
            ? dialogo.Password
            : null;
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
        bool cambios =
            TxtIdentidad.Text != _original.Identidad ||
            TxtNombres.Text != _original.Nombres ||
            TxtApellidos.Text != _original.Apellidos ||
            TxtTelefono.Text != _original.Telefono ||
            TxtFechaNacimiento.Text.Trim() !=
                _original.FechaNacimiento.ToString("yyyy/MM/dd") ||
            TxtNombreUsuario.Text.Trim() != _original.NombreUsuario ||
            TxtCorreo.Text.Trim() != _original.CorreoLogin ||
            (CmbRol.SelectedItem is Rol rol &&
             rol.IdRol != _original.IdRol);

        if (cambios)
        {
            var descarte = new ConfirmarDescarteWindow(
                "¿Seguro que desea descartar esta edición?")
            {
                Owner = this
            };

            if (descarte.ShowDialog() != true)
                return;
        }

        DialogResult = false;
    }

    /// <summary>
    /// Handles the MouseLeftButtonDown event of the Encabezado control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="MouseButtonEventArgs"/> instance containing the event data.</param>
    private void Encabezado_MouseLeftButtonDown(
        object sender,
        MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
            DragMove();
    }

    /// <summary>
    /// Mostrars the confirmacion.
    /// </summary>
    /// <param name="mensaje">The mensaje.</param>
    private void MostrarConfirmacion(string mensaje)
    {
        TxtError.Text = mensaje;

        TxtError.Foreground = new SolidColorBrush(
            Color.FromRgb(0x14, 0x8D, 0xAA));

        TxtError.Visibility = Visibility.Visible;
    }
}
