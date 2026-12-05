
using ClinicSyncDesktop.Data;
using ClinicSyncDesktop.Validations;
using Microsoft.Win32;
using System;
using System.IO;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Text.Json;

namespace ClinicSyncDesktop.Views
{
    public partial class EditarPerfilView : UserControl
    {
        private readonly PerfilActual perfil;

        private string? rutaImagenSeleccionada;

        private bool guardando = false;

        private int versionImagen = 0;

        private byte[]? fotografiaGuardada;

        private bool imagenOcultaTemporalmente = false;

        public event Action? Cancelado;
        public event Action? Guardado;


        public EditarPerfilView(PerfilActual perfilActual)
        {
            InitializeComponent();

            DpFechaNacimiento.DisplayDateStart = new DateTime(1900, 1, 1);
            DpFechaNacimiento.DisplayDateEnd = DateTime.Today.AddYears(-18);

            perfil = perfilActual;

            CargarDatos();

            MostrarImagenPredeterminada();

            Loaded += EditarPerfilView_Loaded;
        }

        private void CargarDatos()
        {
            TxtNombrePerfil.Text = perfil.NombreCorto;

            TxtRolPerfil.Text =
                perfil.Rol.Equals(
                    "ADMINISTRADOR",
                    StringComparison.OrdinalIgnoreCase)
                    ? "Administrador"
                    : perfil.Rol.Equals(
                        "EMPLEADO",
                        StringComparison.OrdinalIgnoreCase)
                        ? "Empleado"
                        : perfil.Rol;

            TxtIdentidad.Text =
                perfil.Identidad ?? "";

            TxtNombres.Text =
                perfil.Nombres ?? "";

            TxtApellidos.Text =
                perfil.Apellidos ?? "";

            TxtTelefono.Text =
                perfil.Telefono ?? "";

            TxtCorreo.Text =
                perfil.CorreoContacto ?? "";

            if (perfil.FechaNacimiento != DateTime.MinValue)
            {
                DpFechaNacimiento.SelectedDate =
                    perfil.FechaNacimiento;
            }

            if (perfil.Genero == "F")
            {
                CmbSexo.SelectedIndex = 0;
            }
            else if (perfil.Genero == "M")
            {
                CmbSexo.SelectedIndex = 1;
            }

            rutaImagenSeleccionada = null;

            BtnEliminarImagen.IsEnabled = false;
        }

        private async void EditarPerfilView_Loaded(object sender, RoutedEventArgs e)
        {
            int versionActual = versionImagen;
            try
            {
                byte[]? contenido = await ClienteApi.DescargarMiImagenPerfilAsync();
                if (versionActual != versionImagen || rutaImagenSeleccionada != null || imagenOcultaTemporalmente)
                    return;

                fotografiaGuardada = contenido is { Length: > 0 } ? contenido : null;
                MostrarFotografiaGuardada();
            }
            catch (Exception ex)
            {
                if (versionActual != versionImagen || rutaImagenSeleccionada != null || imagenOcultaTemporalmente)
                    return;

                // Un error de conexión no significa que la fotografía se eliminó.
                MostrarError("No se pudo cargar la fotografía guardada: " + ex.Message);
            }
        }

        private void MostrarFotografiaGuardada()
        {
            if (imagenOcultaTemporalmente)
            {
                MostrarImagenPredeterminada();
                BtnEliminarImagen.IsEnabled = false;
                return;
            }

            if (fotografiaGuardada is { Length: > 0 })
            {
                BitmapImage imagen = ConvertirImagen(fotografiaGuardada);
                ImgPerfil.Source = imagen;
                ImgVistaPrevia.Source = imagen;
            }
            else
            {
                MostrarImagenPredeterminada();
            }

            BtnEliminarImagen.IsEnabled =
                !guardando && (rutaImagenSeleccionada != null || fotografiaGuardada != null);
        }

        // ==========================================
        // CONVERTIR BYTES EN IMAGEN
        // ==========================================

        private BitmapImage ConvertirImagen(
            byte[] contenido)
        {
            using MemoryStream stream =
                new MemoryStream(contenido);

            BitmapImage imagen =
                new BitmapImage();

            imagen.BeginInit();

            imagen.CacheOption =
                BitmapCacheOption.OnLoad;

            imagen.StreamSource = stream;

            imagen.EndInit();

            imagen.Freeze();

            return imagen;
        }

        // ==========================================
        // MOSTRAR IMAGEN SELECCIONADA
        // ==========================================

        private void MostrarImagen(
            byte[] contenido)
        {
            BitmapImage imagen =
                ConvertirImagen(contenido);

            // FOTOGRAFÍA SUPERIOR
            ImgPerfil.Source = imagen;

            // VISTA PREVIA DEL FORMULARIO
            ImgVistaPrevia.Source = imagen;
        }

        // ==========================================
        // IMAGEN PREDETERMINADA DEL PERFIL
        // ==========================================

        private void MostrarFotoPerfilPredeterminada()
        {
            ImgPerfil.Source = new BitmapImage(
                new Uri(
                    "pack://application:,,,/Resources/ImagenesPerfil/perfil.png",
                    UriKind.Absolute));
        }

        // ==========================================
        // IMAGEN PREDETERMINADA DEL FORMULARIO
        // ==========================================

        private void MostrarVistaPreviaPredeterminada()
        {
            ImgVistaPrevia.Source =
                new BitmapImage(
                    new Uri(
                        "/Resources/ImagenesPerfil/subir-imagen-perfil.png",
                        UriKind.Relative));
        }

        // ==========================================
        // RESTAURAR AMBAS IMÁGENES
        // ==========================================

        private void MostrarImagenPredeterminada()
        {
            MostrarFotoPerfilPredeterminada();

            MostrarVistaPreviaPredeterminada();
        }

        // ==========================================
        // RESTAURAR FOTOGRAFÍA GUARDADA
        // ==========================================

        private void RestaurarImagenAnterior()
        {
            MostrarFotografiaGuardada();
        }

        // ==========================================
        // ELEGIR IMAGEN
        // ==========================================

        private void ElegirImagen_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (guardando)
                return;

            OpenFileDialog dialogo =
                new OpenFileDialog
                {
                    Title =
                        "Seleccionar imagen de perfil",

                    Filter =
                        "Imágenes JPG y PNG (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png",

                    Multiselect = false,

                    CheckFileExists = true
                };

            if (dialogo.ShowDialog() != true)
                return;

            try
            {
                FileInfo archivo =
                    new FileInfo(dialogo.FileName);

                // VALIDAR TAMAÑO
                if (archivo.Length == 0 ||
                    archivo.Length > 5 * 1024 * 1024)
                {
                    MostrarError(
                        "La imagen debe tener contenido y no superar los 5 MB.");

                    return;
                }

                // LEER IMAGEN
                byte[] contenido =
                    File.ReadAllBytes(
                        dialogo.FileName);

                // CONVERTIR Y MOSTRAR ANTES
                // DE CONFIRMAR LA SELECCIÓN
                BitmapImage imagen =
                    ConvertirImagen(contenido);

                // INVALIDAR DESCARGAS ANTERIORES
                versionImagen++;
                imagenOcultaTemporalmente = false;

                // GUARDAR RUTA SELECCIONADA
                rutaImagenSeleccionada =
                    dialogo.FileName;

                // MOSTRAR EN EL ENCABEZADO
                ImgPerfil.Source = imagen;

                // MOSTRAR EN VISTA PREVIA
                ImgVistaPrevia.Source = imagen;

                // HABILITAR BASURERO
                BtnEliminarImagen.IsEnabled = true;

                // LIMPIAR ERROR
                TxtError.Text = "";

                TxtError.Visibility =
                    Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MostrarError(
                    "No se pudo seleccionar la imagen: " +
                    ex.Message);
            }
        }

        // ==========================================
        // QUITAR IMAGEN SELECCIONADA
        // ==========================================


        private void EliminarImagen_Click(object sender, RoutedEventArgs e)
        {
            if (guardando)
                return;

            // Quitar únicamente del formulario, sin modificar SQL ni almacenamiento.
            rutaImagenSeleccionada = null;
            imagenOcultaTemporalmente = true;
            versionImagen++;

            MostrarFotoPerfilPredeterminada();
            MostrarVistaPreviaPredeterminada();
            BtnEliminarImagen.IsEnabled = false;

            TxtError.Text = "";
            TxtError.Visibility = Visibility.Collapsed;
        }

        // ==========================================
        // VALIDAR FORMULARIO
        // ==========================================




        private bool ValidarDatos()
        {
            string sexo =
                (CmbSexo.SelectedItem as ComboBoxItem)?
                    .Tag?.ToString() ?? "";

            var entrada = new EntradaPerfil(
                TxtIdentidad.Text,
                TxtNombres.Text,
                TxtApellidos.Text,
                DpFechaNacimiento.SelectedDate?
                    .ToString("yyyy/MM/dd") ?? "",
                sexo,
                TxtTelefono.Text,
                TxtCorreo.Text
            );

            var resultado =
                new ValidadorPerfil().Validar(entrada);

            var controles = new Dictionary<string, Control>
            {
                [nameof(EntradaPerfil.Identidad)] = TxtIdentidad,
                [nameof(EntradaPerfil.Nombres)] = TxtNombres,
                [nameof(EntradaPerfil.Apellidos)] = TxtApellidos,
                [nameof(EntradaPerfil.TextoFechaNacimiento)] = DpFechaNacimiento,
                [nameof(EntradaPerfil.Sexo)] = CmbSexo,
                [nameof(EntradaPerfil.Telefono)] = TxtTelefono,
                [nameof(EntradaPerfil.CorreoContacto)] = TxtCorreo
            };

            return HelperValidacion.AplicarResultado(
                resultado,
                controles,
                MostrarError,
                () =>
                {
                    TxtError.Text = "";
                    TxtError.Visibility = Visibility.Collapsed;
                }
            );
        }


        private async void Guardar_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (guardando || !ValidarDatos())
                return;

            guardando = true;

            BtnGuardar.IsEnabled = false;
            BtnElegirImagen.IsEnabled = false;
            BtnEliminarImagen.IsEnabled = false;

            TxtError.Visibility = Visibility.Collapsed;

            try
            {               
                string sexo =
                    (CmbSexo.SelectedItem as ComboBoxItem)?
                        .Tag?.ToString() ?? "";

                var datos = new
                {
                    IdUsuario = (int?)null,

                    Identidad =
                        TxtIdentidad.Text.Trim(),

                    Nombres =
                        TxtNombres.Text.Trim(),

                    Apellidos =
                        TxtApellidos.Text.Trim(),

                    FechaNacimiento =
                        DpFechaNacimiento
                            .SelectedDate!
                            .Value.ToString("yyyy-MM-dd"),

                    Genero = sexo,

                    Telefono =
                        TxtTelefono.Text.Trim(),

                    CorreoContacto =
                        TxtCorreo.Text.Trim()
                };

                using HttpResponseMessage respuesta =
                    await ClienteApi
                        .PutAutenticadoAsync(
                            "api/auth/me/datos",
                            datos);

                if (!respuesta.IsSuccessStatusCode)
                {
                    string contenido =
                        await respuesta.Content.ReadAsStringAsync();

                    string mensaje = ExtraerMensajeError(contenido);

                    MostrarError(mensaje);

                    return;
                }


                if (imagenOcultaTemporalmente)
                {
                    try
                    {
                        await ClienteApi.EliminarMiImagenPerfilAsync();

                        fotografiaGuardada = null;
                        imagenOcultaTemporalmente = false;

                        MostrarImagenPredeterminada();
                    }
                    catch (Exception ex)
                    {
                        MostrarError(
                            "Los datos personales se actualizaron, pero no se pudo " +
                            "quitar la fotografía del perfil: " +
                            ex.Message);

                        return;
                    }
                }

                // ==================================
                // GUARDAR NUEVA FOTOGRAFÍA
                // ==================================

                if (!string.IsNullOrWhiteSpace(
                    rutaImagenSeleccionada))
                {
                    try
                    {
                        await ClienteApi
                            .SubirMiImagenPerfilAsync(
                                rutaImagenSeleccionada);

                        // LIMPIAR SELECCIÓN
                        rutaImagenSeleccionada = null;
                    }
                    catch (Exception ex)
                    {
                        MostrarError(
                            "Los datos se actualizaron, pero no se pudo " +
                            "guardar la fotografía: " +
                            ex.Message);

                        return;
                    }
                }

                // ==================================
                // REGRESAR A PERFILVIEW
                // ==================================

                Guardado?.Invoke();
            }
            catch (Exception ex)
            {
                MostrarError(
                    "No se pudo actualizar el perfil: " +
                    ex.Message);
            }
            finally
            {
                guardando = false;

                BtnGuardar.IsEnabled = true;
                BtnElegirImagen.IsEnabled = true;

                BtnEliminarImagen.IsEnabled =
                    !imagenOcultaTemporalmente &&
                    (rutaImagenSeleccionada != null ||
                     fotografiaGuardada != null);
            }
        }

        private void Cancelar_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (guardando)
                return;

            Cancelado?.Invoke();
        }

        private static string ExtraerMensajeError(string contenido)
        {
            const string mensajePredeterminado =
                "No se pudieron guardar los datos. Verifica la información e inténtalo nuevamente.";

            if (string.IsNullOrWhiteSpace(contenido))
                return mensajePredeterminado;

            try
            {
                using JsonDocument documento = JsonDocument.Parse(contenido);

                if (documento.RootElement.TryGetProperty(
                    "detail", out JsonElement detalle) &&
                    detalle.ValueKind == JsonValueKind.String)
                {
                    return detalle.GetString() ?? mensajePredeterminado;
                }

                if (documento.RootElement.TryGetProperty(
                    "message", out JsonElement mensaje) &&
                    mensaje.ValueKind == JsonValueKind.String)
                {
                    return mensaje.GetString() ?? mensajePredeterminado;
                }
            }
            catch (JsonException)
            {
                
            }

            return mensajePredeterminado;
        }

        private void MostrarError(string mensaje)
        {
            TxtError.Text = mensaje;

            TxtError.Visibility =
                Visibility.Visible;
        }
    }
}
