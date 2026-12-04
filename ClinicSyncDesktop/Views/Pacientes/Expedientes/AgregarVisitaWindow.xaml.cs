
using ClinicSyncDesktop.Data;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using ClinicSyncDesktop.Validations;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace ClinicSyncDesktop.Views
{
    public partial class AgregarVisitaWindow : Window
    {
        private readonly int idPaciente;
        private int idEmpleadoActual = 0;

        private int pasoActual = 0;

        private readonly ObservableCollection<TratamientoOpcion>
            tratamientos = new();

        private ICollectionView vistaTratamientos = null!;

        private readonly ObservableCollection<string>
            archivosPendientes = new();

        public AgregarVisitaWindow(int idPaciente)
        {
            InitializeComponent();

            this.idPaciente = idPaciente;

            txtFechaVisita.Text =
                DateTime.Today.ToString("yyyy/MM/dd");

            vistaTratamientos =
                CollectionViewSource.GetDefaultView(tratamientos);

            vistaTratamientos.Filter = FiltrarTratamiento;

            dgTratamientos.ItemsSource = vistaTratamientos;

            txtDoctor.IsReadOnly = true;
            txtDoctor.Focusable = false;

            calFechaVisita.DisplayDateEnd = DateTime.Today;

            MostrarPaso(0);

            Loaded += Ventana_Loaded;
        }

        public class TratamientoOpcion : INotifyPropertyChanged
        {
            public int IdTratamiento { get; set; }

            public string Nombre { get; set; } = "";

            private bool seleccionado;
            private int cantidad = 1;

            public bool Seleccionado
            {
                get => seleccionado;

                set
                {
                    seleccionado = value;

                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(
                            nameof(Seleccionado)));
                }
            }

            public int Cantidad
            {
                get => cantidad;

                set
                {
                    cantidad = value;

                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(
                            nameof(Cantidad)));
                }
            }

            public event PropertyChangedEventHandler?
                PropertyChanged;
        }

        public class TratamientoApi
        {
            public int IdTratamiento { get; set; }

            public string Nombre { get; set; } = "";

            public bool Activo { get; set; }
        }

        private void Encabezado_MouseLeftButtonDown(
            object sender,
            MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                DragMove();
            }
        }

        private async void Ventana_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            
            try
            { 
                PerfilActual perfil = await ClienteApi.ObtenerPerfilAsync();

                idEmpleadoActual = perfil.IdEmpleado;

                bool tieneNombreRegistrado = !string.IsNullOrWhiteSpace(perfil.Nombres) || !string.IsNullOrWhiteSpace(perfil.Apellidos);

                txtDoctor.Text = tieneNombreRegistrado ? perfil.NombreCorto : "";

                txtDoctor.IsReadOnly = true;
                txtDoctor.Focusable = false;

                if (idEmpleadoActual <= 0)
                {
                    MostrarError(
                        "Tu cuenta no tiene un empleado asociado.");
                }
                else if (string.IsNullOrWhiteSpace(txtDoctor.Text))
                {
                    MostrarError(
                        "No se pudo obtener el nombre del empleado.");
                }
            }
            catch (Exception ex)
            {
                idEmpleadoActual = 0;

                txtDoctor.Text = "";

                MostrarError(
                    "No se pudo obtener el empleado: " +
                    ex.Message);
            }

            txtEstadoTratamientos.Text =
                "Cargando tratamientos...";

            txtEstadoTratamientos.Visibility =
                Visibility.Visible;

            try
            {
                await CargarTratamientosAsync();

                if (tratamientos.Count == 0)
                {
                    txtEstadoTratamientos.Text =
                        "No hay tratamientos activos disponibles.";
                }
                else
                {
                    txtEstadoTratamientos.Visibility =
                        Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                txtEstadoTratamientos.Text =
                    "No se pudieron cargar los tratamientos.\n" +
                    ex.Message;

                txtEstadoTratamientos.Visibility =
                    Visibility.Visible;
            }
        }


        private async Task CargarTratamientosAsync()
        {
            TratamientoApi[] lista =
                await ClienteApi
                    .ObtenerAutenticadoAsync<TratamientoApi[]>(
                        "api/tratamientos");

            tratamientos.Clear();

            foreach (TratamientoApi t in lista.Where(t => t.Activo))
            {
                tratamientos.Add(new TratamientoOpcion
                {
                    IdTratamiento = t.IdTratamiento,
                    Nombre = t.Nombre,
                    Cantidad = 1,
                    Seleccionado = false
                });
            }

            vistaTratamientos.Refresh();
        }

        private void MostrarPaso(int paso)
        {
            pasoActual = paso;

            PanelAntecedentes.Visibility =
                paso == 0
                    ? Visibility.Visible
                    : Visibility.Collapsed;

            PanelTratamientos.Visibility =
                paso == 1
                    ? Visibility.Visible
                    : Visibility.Collapsed;

            PanelNotas.Visibility =
                paso == 2
                    ? Visibility.Visible
                    : Visibility.Collapsed;

            Brush activo =
                new SolidColorBrush(
                    Color.FromRgb(19, 141, 170));

            Brush inactivo =
                new SolidColorBrush(
                    Color.FromRgb(217, 221, 216));

            BarraPaso1.Background =
                paso == 0 ? activo : inactivo;

            BarraPaso2.Background =
                paso == 1 ? activo : inactivo;

            BarraPaso3.Background =
                paso == 2 ? activo : inactivo;

            btnRegresar.Visibility =
                paso == 0
                    ? Visibility.Collapsed
                    : Visibility.Visible;

            btnSiguiente.Visibility =
                paso == 2
                    ? Visibility.Collapsed
                    : Visibility.Visible;

            btnAgregar.Visibility =
                paso == 2
                    ? Visibility.Visible
                    : Visibility.Collapsed;
        }

        private void MostrarError(string mensaje)
        {
            txtError.Text = mensaje;

            txtError.Visibility =
                Visibility.Visible;
        }

        private void Campo_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            if (txtError != null)
            {
                txtError.Text = "";

                txtError.Visibility =
                    Visibility.Collapsed;
            }
        }

        private bool ValidarAntecedentes()
        {
            var resultado =
                new ValidadorVisita().Validar(
                    new EntradaVisita(
                        idEmpleadoActual,
                        txtDoctor.Text,
                        txtFechaVisita.Text,
                        txtMotivo.Text,
                        txtNotas.Text));

            return HelperValidacion.AplicarResultado(
                resultado,
                new Dictionary<string, Control>
                {
                    [nameof(EntradaVisita.Doctor)] =
                        txtDoctor,
                    [nameof(EntradaVisita.TextoFecha)] =
                        txtFechaVisita,
                    [nameof(EntradaVisita.IdEmpleado)] =
                    txtDoctor,
                    [nameof(EntradaVisita.Motivo)] =
                        txtMotivo,
                    [nameof(EntradaVisita.Notas)] =
                        txtNotas
                },
                MostrarError,
                () =>
                {
                    txtError.Text = "";

                    txtError.Visibility =
                        Visibility.Collapsed;
                });
        }

        // BOTÓN SIGUIENTE
        private void Siguiente_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (pasoActual == 0)
            {
                if (!ValidarAntecedentes())
                {
                    return;
                }
            }

            if (pasoActual < 2)
            {
                MostrarPaso(pasoActual + 1);
            }
        }

        // BOTÓN REGRESAR
        private void Regresar_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (pasoActual > 0)
            {
                MostrarPaso(pasoActual - 1);
            }
        }

        // ABRIR CALENDARIO
        private void CalendarioVisita_Click(
            object sender,
            RoutedEventArgs e)
        {
            // BLOQUEAR FECHAS FUTURAS
            calFechaVisita.DisplayDateEnd =
                DateTime.Today;

            if (DateTime.TryParseExact(
                txtFechaVisita.Text.Trim(),
                "yyyy/MM/dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime fecha)
                && fecha.Date <= DateTime.Today)
            {
                calFechaVisita.SelectedDate = fecha;

                calFechaVisita.DisplayDate = fecha;
            }
            else
            {
                calFechaVisita.SelectedDate =
                    DateTime.Today;

                calFechaVisita.DisplayDate =
                    DateTime.Today;
            }

            PopupCalendarioVisita.IsOpen = true;
        }

        // SELECCIONAR FECHA DEL CALENDARIO
        private void CalendarioVisita_SelectedDatesChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (calFechaVisita.SelectedDate.HasValue)
            {
                DateTime fecha =
                    calFechaVisita.SelectedDate.Value;

                if (fecha.Date > DateTime.Today)
                {
                    MostrarError(
                        "La fecha de la visita no puede ser posterior a hoy.");

                    return;
                }

                txtFechaVisita.Text =
                    fecha.ToString("yyyy/MM/dd");

                PopupCalendarioVisita.IsOpen = false;
            }
        }

        // VALIDAR FECHA ESCRITA MANUALMENTE
        private void FechaVisita_LostFocus(
            object sender,
            RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                txtFechaVisita.Text))
            {
                return;
            }

            if (!DateTime.TryParseExact(
                txtFechaVisita.Text.Trim(),
                "yyyy/MM/dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime fecha))
            {
                MostrarError(
                    "Ingresa una fecha válida (YYYY/MM/DD).");

                return;
            }

            if (fecha.Date > DateTime.Today)
            {
                MostrarError(
                    "La fecha de la visita no puede ser posterior a hoy.");

                return;
            }

            txtFechaVisita.Text =
                fecha.ToString("yyyy/MM/dd");
        }

        // FILTRAR TRATAMIENTOS
        private bool FiltrarTratamiento(object objeto)
        {
            if (objeto is not TratamientoOpcion t)
            {
                return false;
            }

            string buscar =
                txtBuscarTratamiento.Text.Trim();

            return string.IsNullOrWhiteSpace(buscar)
                || t.Nombre.Contains(
                    buscar,
                    StringComparison.OrdinalIgnoreCase);
        }

        // BUSCAR TRATAMIENTO
        private void BuscarTratamiento_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            vistaTratamientos?.Refresh();
        }

        private void SeleccionarTratamiento_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is Button boton &&
                boton.DataContext is TratamientoOpcion t)
            {
                t.Seleccionado = !t.Seleccionado;
            }
        }

        private void SumarCantidad_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is Button boton &&
                boton.DataContext is TratamientoOpcion t)
            {
                if (t.Cantidad < 1000)
                {
                    t.Cantidad++;
                }
            }
        }

        private void RestarCantidad_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is Button boton &&
                boton.DataContext is TratamientoOpcion t)
            {
                if (t.Cantidad > 1)
                {
                    t.Cantidad--;
                }
            }
        }

        private async void Guardar_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (!ValidarAntecedentes())
            {
                MostrarPaso(0);
                return;
            }

            btnAgregar.IsEnabled = false;
            btnAgregar.Content = "Guardando...";

            try
            {
                DateTime fecha = DateTime.ParseExact(
                    txtFechaVisita.Text.Trim(),
                    "yyyy/MM/dd",
                    CultureInfo.InvariantCulture);

                var tratamientosSeleccionados = tratamientos
                    .Where(t => t.Seleccionado)
                    .GroupBy(t => t.IdTratamiento)
                    .Select(grupo => new
                    {
                        IdTratamiento = grupo.Key,
                        Cantidad = grupo.Sum(t => t.Cantidad)
                    })
                    .ToList();

                if (tratamientosSeleccionados.Count == 0)
                {
                    MostrarPaso(1);

                    MostrarError(
                        "Debe seleccionar al menos un tratamiento para registrar la visita.");

                    return;
                }

                if (tratamientosSeleccionados.Any(
                    t => t.Cantidad < 1 || t.Cantidad > 1000))
                {
                    MostrarPaso(1);

                    MostrarError(
                        "La cantidad de cada tratamiento debe estar entre 1 y 1000.");

                    return;
                }

                var nuevaVisita = new
                {
                    IdPaciente = idPaciente,
                    IdEmpleado = idEmpleadoActual,
                    Fecha = fecha,
                    Motivo = txtMotivo.Text.Trim(),
                    Notas = txtNotas.Text.Trim(),
                    Tratamientos = tratamientosSeleccionados
                };

                int idVisita =
                    await ClienteApi.CrearVisitaCompletaAsync(
                        nuevaVisita);

                foreach (string rutaArchivo in archivosPendientes)
                {
                    await ClienteApi.SubirArchivoVisitaAsync(
                        idVisita,
                        rutaArchivo);
                }

                DialogResult = true;
            }
            catch (Exception ex)
            {
                MostrarPaso(0);

                MostrarError(
                    "Ocurrió un error al guardar la visita.\n" +
                    ex.Message);
            }
            finally
            {
                btnAgregar.IsEnabled = true;
                btnAgregar.Content = "Agregar";
            }
        }


        // SUBIR ARCHIVOS PENDIENTES
        private void SubirArchivo_Click(
            object sender,
            RoutedEventArgs e)
        {
            OpenFileDialog explorador = new()
            {
                Title = "Seleccionar archivos del expediente",
                Filter = "Archivos permitidos|*.jpg;*.jpeg;*.png;*.pdf",
                Multiselect = true
            };

            if (explorador.ShowDialog() != true)
                return;

            foreach (string ruta in explorador.FileNames)
            {
                FileInfo archivo = new(ruta);

                if (!archivo.Exists || archivo.Length == 0)
                {
                    MostrarErrorArchivo(
                        $"El archivo {archivo.Name} está vacío o no existe.");
                    continue;
                }

                if (archivo.Length > 10 * 1024 * 1024)
                {
                    MostrarErrorArchivo(
                        $"El archivo {archivo.Name} supera los 10 MB.");
                    continue;
                }

                if (archivosPendientes.Contains(
                    ruta,
                    StringComparer.OrdinalIgnoreCase))
                {
                    continue;
                }

                archivosPendientes.Add(ruta);
                AgregarArchivoPendiente(archivo);
            }
        }

        private void AgregarArchivoPendiente(FileInfo archivo)
        {
            StackPanel fila = new()
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(5, 4, 0, 4),
                Tag = archivo.FullName
            };

            TextBlock nombre = new()
            {
                Text = archivo.Name,
                Foreground = new SolidColorBrush(Color.FromRgb(23, 71, 90)),
                FontSize = 13,
                Width = 330,
                TextTrimming = TextTrimming.CharacterEllipsis,
                ToolTip = archivo.FullName
            };

            Button quitar = new()
            {
                Content = "×",
                Width = 22,
                Height = 22,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = new SolidColorBrush(Color.FromRgb(227, 68, 98)),
                Cursor = System.Windows.Input.Cursors.Hand,
                Tag = fila
            };

            quitar.Click += QuitarArchivoPendiente_Click;
            fila.Children.Add(nombre);
            fila.Children.Add(quitar);
            PanelArchivos.Children.Add(fila);
        }

        private void QuitarArchivoPendiente_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not Button boton ||
                boton.Tag is not StackPanel fila ||
                fila.Tag is not string ruta)
            {
                return;
            }

            archivosPendientes.Remove(ruta);
            PanelArchivos.Children.Remove(fila);
        }

        private void MostrarErrorArchivo(string mensaje)
        {
            MostrarError(mensaje);
            MostrarPaso(1);
        }

        // CERRAR CON CONFIRMACIÓN DE DESCARTE
        private void Cancelar_Click(
            object sender,
            RoutedEventArgs e)
        {
            // REUTILIZAR VENTANA EXISTENTE
            ConfirmarDescarteWindow confirmar =
                new ConfirmarDescarteWindow();

            confirmar.Owner = this;

            bool? respuesta = confirmar.ShowDialog();

            // SÍ: DESCARTAR Y CERRAR
            if (respuesta == true)
            {
                DialogResult = false;
            }

            // NO: MANTENER EL FORMULARIO ABIERTO
        }
    }
}
