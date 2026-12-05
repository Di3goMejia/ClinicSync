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
using System.Diagnostics;

namespace ClinicSyncDesktop.Views.Seguridad;

public partial class EditarUsuarioWindow : Window
{
    private readonly UsuariosApiService _usuarios;
    private readonly RolesApiService _roles;
    private readonly UsuarioDetalle _original;
    private bool _guardando;

    public bool ErrorAlGuardar { get; private set; }
    public string MensajeError { get; private set; } = "No fue posible actualizar el usuario.";

    public EditarUsuarioWindow(UsuarioDetalle usuario, UsuariosApiService usuarios, RolesApiService roles)
    {
        InitializeComponent();
        _original = usuario;
        _usuarios = usuarios;
        _roles = roles;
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
                    var bytes = await _usuarios.DescargarImagenPerfilAsync(_original.IdUsuario);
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

    private void CargarDatos()
    {
        TxtIdentidad.Text = _original.Identidad;
        TxtNombres.Text = _original.Nombres;
        TxtApellidos.Text = _original.Apellidos;
        TxtFechaNacimiento.Text = _original.FechaNacimiento.ToString("yyyy/MM/dd");
        TxtTelefono.Text = _original.Telefono;
        TxtNombreUsuario.Text = _original.NombreUsuario;
        TxtCorreo.Text = _original.CorreoLogin;
        TxtEstado.Text = _original.Estado;
        bool pendiente = _original.Estado.Equals("PENDIENTE", StringComparison.OrdinalIgnoreCase);
        BtnReenviar.Visibility = pendiente ? Visibility.Visible : Visibility.Collapsed;
        BtnCambiarEstado.Visibility = pendiente ? Visibility.Collapsed : Visibility.Visible;
        BtnRestablecer.Visibility = pendiente ? Visibility.Collapsed : Visibility.Visible;
        bool inactivo = _original.Estado.Equals("INACTIVO", StringComparison.OrdinalIgnoreCase)
            || _original.Estado.Equals("DESACTIVADO", StringComparison.OrdinalIgnoreCase);
        BtnCambiarEstado.Content = inactivo ? "Reactivar usuario" : "Desactivar usuario";
        CmbGenero.SelectedIndex = _original.Genero == 'F' ? 0 : 1;
    }

    private void Datos_Click(object sender, RoutedEventArgs e)
    {
        LimpiarError();
        PanelDatos.Visibility = Visibility.Visible;
        PanelCuenta.Visibility = Visibility.Collapsed;
    }

    private void Cuenta_Click(object sender, RoutedEventArgs e)
    {
        LimpiarError();
        PanelDatos.Visibility = Visibility.Collapsed;
        PanelCuenta.Visibility = Visibility.Visible;
    }

    private void LimpiarError()
    {
        TxtError.Text = string.Empty;
        TxtError.Visibility = Visibility.Collapsed;
    }

    private bool Validar()
    {
        LimpiarError();
        var resultado = new ValidadorUsuario().Validar(new EntradaUsuario(
            TxtIdentidad.Text.Trim(), TxtNombres.Text.Trim(), TxtApellidos.Text.Trim(),
            TxtTelefono.Text.Trim(), TxtFechaNacimiento.Text.Trim(),
            CmbGenero.SelectedItem, CmbRol.SelectedItem,
            TxtNombreUsuario.Text.Trim(), TxtCorreo.Text.Trim()));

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
        var campoError = primerError is not null && controles.TryGetValue(primerError.Campo, out var control)
            ? control
            : TxtIdentidad;

        return HelperValidacion.AplicarResultado(
            resultado,
            controles,
            mensaje => Error(mensaje, campoError),
            LimpiarError);
    }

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

        TxtError.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0xB3, 0x26, 0x1E));
        TxtError.Text = mensaje;
        TxtError.Visibility = Visibility.Visible;
        campo.Focus();

        return false;
    }

    private async void Guardar_Click(object sender, RoutedEventArgs e)
    {
        if (_guardando || !Validar())
            return;

        try
        {
            _guardando = true;

            var nuevoUsuario = TxtNombreUsuario.Text.Trim();
            var nuevoCorreo = TxtCorreo.Text.Trim();
            bool cambioUsuario = !string.Equals(_original.NombreUsuario, nuevoUsuario, StringComparison.OrdinalIgnoreCase);
            bool cambioCorreo = !string.Equals(_original.CorreoLogin, nuevoCorreo, StringComparison.OrdinalIgnoreCase);

            string? passwordAdmin = null;
            if (cambioCorreo)
            {
                passwordAdmin = SolicitarPassword("Confirma el cambio de correo de acceso ingresando tu contraseña:");
                if (passwordAdmin is null)
                    return;
            }

            await _usuarios.ModificarAsync(_original.IdUsuario, new
            {
                identidad = ValidadorUsuario.NormalizarIdentidad(TxtIdentidad.Text),
                nombres = ValidadorUsuario.NormalizarTexto(TxtNombres.Text),
                apellidos = ValidadorUsuario.NormalizarTexto(TxtApellidos.Text),
                fechaNacimiento = DateOnly.FromDateTime(ValidadorUsuario.TryParseFechaNacimiento(TxtFechaNacimiento.Text, out var fecha)
                    ? fecha
                    : throw new InvalidOperationException("La fecha de nacimiento no es válida.")),
                genero = ((ComboBoxItem)CmbGenero.SelectedItem).Tag.ToString()![0],
                telefono = ValidadorUsuario.NormalizarTelefono(TxtTelefono.Text),
                correoContacto = _original.CorreoContacto
            });

            var rol = (Rol)CmbRol.SelectedItem;
            if (_original.IdRol != rol.IdRol)
                await _usuarios.ModificarRolAsync(_original.IdUsuario, rol.IdRol);

            if (cambioUsuario)
                await _usuarios.CambiarNombreUsuarioAsync(_original.IdUsuario, nuevoUsuario);

            if (cambioCorreo && passwordAdmin is not null)
                await _usuarios.CambiarCorreoLoginAsync(_original.IdUsuario, nuevoCorreo, passwordAdmin);

            DialogResult = true;
        }
        catch (Exception ex)
        {
            ErrorAlGuardar = true;
            MensajeError = ex.Message;
            TxtError.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0xB3, 0x26, 0x1E));
            TxtError.Text = MensajeError;
            TxtError.Visibility = Visibility.Visible;
        }
        finally
        {
            _guardando = false;
        }
    }

    private async void SeleccionarImagen_Click(object sender, RoutedEventArgs e)
    {
        var dialogo = new OpenFileDialog { Filter = "Imágenes (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png" };
        if (dialogo.ShowDialog() != true) return;

        var errorImagen = ValidadorUsuario.ValidarImagenArchivo(dialogo.FileName);
        if (errorImagen is not null)
        {
            TxtError.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0xB3, 0x26, 0x1E));
            TxtError.Text = errorImagen;
            TxtError.Visibility = Visibility.Visible;
            return;
        }

        LimpiarError();
        try
        {
            await _usuarios.SubirImagenPerfilAsync(_original.IdUsuario, dialogo.FileName);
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
            TxtError.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0xB3, 0x26, 0x1E));
            TxtError.Text = ex.Message;
            TxtError.Visibility = Visibility.Visible;
        }
    }

    private void QuitarImagen_Click(object sender, RoutedEventArgs e)
    {
        TxtImagen.Text = string.Empty;
        ((Image)FindName("ImgPerfil")).Source = null;
        BtnQuitarImagen.Visibility = Visibility.Collapsed;
    }

    private async void Reenviar_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await _usuarios.ReenviarActivacionAsync(_original.IdUsuario);
            MostrarConfirmacion("La solicitud de activación fue reenviada.");
        }
        catch (Exception ex)
        {
            TxtError.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0xB3, 0x26, 0x1E));
            TxtError.Text = ex.Message;
            TxtError.Visibility = Visibility.Visible;
        }
    }

    private async void CambiarEstado_Click(object sender, RoutedEventArgs e)
    {
        bool inactivo = _original.Estado.Equals("INACTIVO", StringComparison.OrdinalIgnoreCase)
            || _original.Estado.Equals("DESACTIVADO", StringComparison.OrdinalIgnoreCase);
        var password = SolicitarPassword(inactivo
            ? "Confirma la reactivación ingresando tu contraseña:"
            : "Confirma la desactivación ingresando tu contraseña:");

        if (password is null) return;
        
        try
        {
            if (inactivo)
            {
                await _usuarios.ReactivarAsync(_original.IdUsuario, password);
                _original.Estado = "ACTIVO";
                TxtEstado.Text = "ACTIVO";
                BtnCambiarEstado.Content = "Desactivar usuario";
            }
            else
            {
                await _usuarios.DesactivarAsync(_original.IdUsuario, password);
                _original.Estado = "INACTIVO";
                TxtEstado.Text = "INACTIVO";
                BtnCambiarEstado.Content = "Reactivar usuario";
            }

            MostrarConfirmacion(inactivo ? "El usuario fue reactivado." : "El usuario fue desactivado.");
        }
        catch (Exception ex)
        {
            TxtError.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0xB3, 0x26, 0x1E));
            TxtError.Text = ex.Message;
            TxtError.Visibility = Visibility.Visible;
        }
    }

    private async void Restablecer_Click(object sender, RoutedEventArgs e)
    {
        var password = SolicitarPassword("Confirma la solicitud ingresando tu contraseña:");
        if (password is null) return;
        
        try 
        { 
            await _usuarios.RestablecerPasswordAsync(_original.IdUsuario, password); 
            MostrarConfirmacion("La solicitud fue enviada al usuario.");
        }
        catch (Exception ex)
        {
            TxtError.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0xB3, 0x26, 0x1E));
            TxtError.Text = ex.Message;
            TxtError.Visibility = Visibility.Visible;
        }
    }

    private string? SolicitarPassword(string mensaje)
    {
        var dialogo = new SolicitarPasswordWindow(mensaje) { Owner = this };
        return dialogo.ShowDialog() == true ? dialogo.Password : null;
    }

    private void Cerrar_Click(object sender, RoutedEventArgs e)
    {
        bool cambios = TxtIdentidad.Text != _original.Identidad ||
            TxtNombres.Text != _original.Nombres || 
            TxtApellidos.Text != _original.Apellidos || 
            TxtTelefono.Text != _original.Telefono || 
            TxtFechaNacimiento.Text.Trim() != _original.FechaNacimiento.ToString("yyyy/MM/dd") ||
            TxtNombreUsuario.Text.Trim() != _original.NombreUsuario ||
            TxtCorreo.Text.Trim() != _original.CorreoLogin ||
            (CmbRol.SelectedItem is Rol rol && rol.IdRol != _original.IdRol);

        if (cambios)
        {
            var descarte = new ConfirmarDescarteWindow("¿Seguro que desea descartar esta edición?") { Owner = this };
            if (descarte.ShowDialog() != true)
                return;
        }

        DialogResult = false;
    }

    private void Encabezado_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) 
    { 
        if (e.LeftButton == MouseButtonState.Pressed) DragMove(); 
    }

    private void MostrarConfirmacion(string mensaje)
    {
        TxtError.Text = mensaje;
        TxtError.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0x14, 0x8D, 0xAA));
        TxtError.Visibility = Visibility.Visible;
    }
}
