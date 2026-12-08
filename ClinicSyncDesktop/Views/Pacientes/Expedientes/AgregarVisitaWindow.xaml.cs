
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
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Windows.Window" />
    /// <seealso cref="System.Windows.Markup.IComponentConnector" />
    /// <seealso cref="System.Windows.Markup.IStyleConnector" />
    public partial class AgregarVisitaWindow : Window
    {
        /// <summary>
        /// The identifier paciente
        /// </summary>
        private readonly int idPaciente;
        /// <summary>
        /// The identifier empleado actual
        /// </summary>
        private int idEmpleadoActual = 0;

        /// <summary>
        /// The paso actual
        /// </summary>
        private int pasoActual = 0;

        /// <summary>
        /// The tratamientos
        /// </summary>
        private readonly ObservableCollection<TratamientoOpcion>
            tratamientos = new();

        /// <summary>
        /// The vista tratamientos
        /// </summary>
        private ICollectionView vistaTratamientos = null!;

        /// <summary>
        /// The archivos pendientes
        /// </summary>
        private readonly ObservableCollection<string>
            archivosPendientes = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgregarVisitaWindow"/> class.
        /// </summary>
        /// <param name="idPaciente">The identifier paciente.</param>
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

        /// <summary>
        /// 
        /// </summary>
        /// <seealso cref="System.ComponentModel.INotifyPropertyChanged" />
        public class TratamientoOpcion : INotifyPropertyChanged
        {
            /// <summary>
            /// Gets or sets the identifier tratamiento.
            /// </summary>
            /// <value>
            /// The identifier tratamiento.
            /// </value>
            public int IdTratamiento { get; set; }

            /// <summary>
            /// Gets or sets the nombre.
            /// </summary>
            /// <value>
            /// The nombre.
            /// </value>
            public string Nombre { get; set; } = "";

            /// <summary>
            /// The seleccionado
            /// </summary>
            private bool seleccionado;
            /// <summary>
            /// The cantidad
            /// </summary>
            private int cantidad = 1;

            /// <summary>
            /// Gets or sets a value indicating whether this <see cref="TratamientoOpcion"/> is seleccionado.
            /// </summary>
            /// <value>
            ///   <c>true</c> if seleccionado; otherwise, <c>false</c>.
            /// </value>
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

            /// <summary>
            /// Gets or sets the cantidad.
            /// </summary>
            /// <value>
            /// The cantidad.
            /// </value>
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

            /// <summary>
            /// Occurs when a property value changes.
            /// </summary>
            public event PropertyChangedEventHandler?
                PropertyChanged;
        }

        /// <summary>
        /// 
        /// </summary>
        public class TratamientoApi
        {
            /// <summary>
            /// Gets or sets the identifier tratamiento.
            /// </summary>
            /// <value>
            /// The identifier tratamiento.
            /// </value>
            public int IdTratamiento { get; set; }

            /// <summary>
            /// Gets or sets the nombre.
            /// </summary>
            /// <value>
            /// The nombre.
            /// </value>
            public string Nombre { get; set; } = "";

            /// <summary>
            /// Gets or sets a value indicating whether this <see cref="TratamientoApi"/> is activo.
            /// </summary>
            /// <value>
            ///   <c>true</c> if activo; otherwise, <c>false</c>.
            /// </value>
            public bool Activo { get; set; }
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
            if (e.ChangedButton == MouseButton.Left)
            {
                DragMove();
            }
        }

        /// <summary>
        /// Handles the Loaded event of the Ventana control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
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


        /// <summary>
        /// Cargars the tratamientos asynchronous.
        /// </summary>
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

        /// <summary>
        /// Mostrars the paso.
        /// </summary>
        /// <param name="paso">The paso.</param>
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

        /// <summary>
        /// Mostrars the error.
        /// </summary>
        /// <param name="mensaje">The mensaje.</param>
        private void MostrarError(string mensaje)
        {
            txtError.Text = mensaje;

            txtError.Visibility =
                Visibility.Visible;
        }

        /// <summary>
        /// Handles the TextChanged event of the Campo control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="TextChangedEventArgs"/> instance containing the event data.</param>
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

        /// <summary>
        /// Validars the antecedentes.
        /// </summary>
        /// <returns></returns>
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

        /// <summary>
        /// Handles the Click event of the Siguiente control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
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

        /// <summary>
        /// Handles the Click event of the Regresar control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Regresar_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (pasoActual > 0)
            {
                MostrarPaso(pasoActual - 1);
            }
        }

        /// <summary>
        /// Handles the Click event of the CalendarioVisita control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void CalendarioVisita_Click(
            object sender,
            RoutedEventArgs e)
        {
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

        /// <summary>
        /// Handles the SelectedDatesChanged event of the CalendarioVisita control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SelectionChangedEventArgs"/> instance containing the event data.</param>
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

        /// <summary>
        /// Handles the LostFocus event of the FechaVisita control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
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

        /// <summary>
        /// Filtrars the tratamiento.
        /// </summary>
        /// <param name="objeto">The objeto.</param>
        /// <returns></returns>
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

        /// <summary>
        /// Handles the TextChanged event of the BuscarTratamiento control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="TextChangedEventArgs"/> instance containing the event data.</param>
        private void BuscarTratamiento_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            vistaTratamientos?.Refresh();
        }

        /// <summary>
        /// Handles the Click event of the SeleccionarTratamiento control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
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

        /// <summary>
        /// Handles the Click event of the SumarCantidad control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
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

        /// <summary>
        /// Handles the Click event of the RestarCantidad control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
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

        /// <summary>
        /// Handles the Click event of the Guardar control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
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


        /// <summary>
        /// Handles the Click event of the SubirArchivo control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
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

        /// <summary>
        /// Agregars the archivo pendiente.
        /// </summary>
        /// <param name="archivo">The archivo.</param>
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

        /// <summary>
        /// Handles the Click event of the QuitarArchivoPendiente control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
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

        /// <summary>
        /// Mostrars the error archivo.
        /// </summary>
        /// <param name="mensaje">The mensaje.</param>
        private void MostrarErrorArchivo(string mensaje)
        {
            MostrarError(mensaje);
            MostrarPaso(1);
        }

        /// <summary>
        /// Handles the Click event of the Cancelar control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Cancelar_Click(
            object sender,
            RoutedEventArgs e)
        {
            ConfirmarDescarteWindow confirmar =
                new ConfirmarDescarteWindow();

            confirmar.Owner = this;

            bool? respuesta = confirmar.ShowDialog();

            if (respuesta == true)
            {
                DialogResult = false;
            }

        }
    }
}
