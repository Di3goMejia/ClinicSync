using ClinicSyncDesktop.Models;
using ClinicSyncDesktop.Services;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ClinicSyncDesktop.Views
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Windows.Controls.UserControl" />
    /// <seealso cref="System.Windows.Markup.IComponentConnector" />
    /// <seealso cref="System.Windows.Markup.IStyleConnector" />
    public partial class IngresosView : UserControl
    {
        /// <summary>
        /// The servicio
        /// </summary>
        private readonly IngresosApiService servicio = new();
        /// <summary>
        /// The ingresos
        /// </summary>
        private IngresoListado[] ingresos = Array.Empty<IngresoListado>();
        /// <summary>
        /// The filtro actual
        /// </summary>
        private string filtroActual = "Todos";
        /// <summary>
        /// The estado actual
        /// </summary>
        private string estadoActual = "Todos";
        /// <summary>
        /// Occurs when [editar ingreso solicitado].
        /// </summary>
        public event Action<IngresoListado>? EditarIngresoSolicitado;
        /// <summary>
        /// The cargando ingresos
        /// </summary>
        private bool cargandoIngresos = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="IngresosView"/> class.
        /// </summary>
        public IngresosView()
        {
            InitializeComponent();
            filtroActual = "Todos";
            ActualizarBotones();
            Loaded += IngresosView_Loaded;
        }
        /// <summary>
        /// Handles the Loaded event of the IngresosView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private async void IngresosView_Loaded(
            object sender, RoutedEventArgs e)
        {
            await CargarIngresosAsync();
        }

        /// <summary>
        /// Cargars the ingresos asynchronous.
        /// </summary>
        private async Task CargarIngresosAsync()
        {
            if (cargandoIngresos)
                return;

            cargandoIngresos = true;
            ErrorListado.Text = "";
            ErrorListado.Visibility = Visibility.Collapsed;

            try
            {
                var resultado =
                    await servicio.ObtenerIngresosAsync();
                ingresos = resultado ??
                    Array.Empty<IngresoListado>();
                AplicarFiltro();
                DgIngresos.Items.Refresh();
            }
            catch (Exception ex)
            {
                MostrarError( "No se pudieron cargar los ingresos: " + ex.Message, false);
            }
            finally
            {
                cargandoIngresos = false;
            }
        }

        /// <summary>
        /// Mostrars the error.
        /// </summary>
        /// <param name="mensaje">The mensaje.</param>
        /// <param name="exitoso">if set to <c>true</c> [exitoso].</param>
        private void MostrarError(string mensaje, bool exitoso)
        {
            PanelAvisos.Children.Clear();

            AvisoNotificacion aviso = new AvisoNotificacion(
                mensaje,
                exitoso);

            PanelAvisos.Children.Add(aviso);
        }

        /// <summary>
        /// Aplicars the filtro.
        /// </summary>
        private void AplicarFiltro()
        {
            DateTime hoy = DateTime.Today;

            var consulta = ingresos.AsEnumerable();

            switch (filtroActual)
            {
                case "Todos":
                    break;

                case "Hoy":
                    consulta = consulta.Where(i =>
                        i.Fecha.Date == hoy);
                    break;

                case "Semana":
                    int diasDesdeLunes =
                        ((int)hoy.DayOfWeek + 6) % 7;

                    DateTime inicioSemana =
                        hoy.AddDays(-diasDesdeLunes);

                    consulta = consulta.Where(i =>
                        i.Fecha.Date >= inicioSemana &&
                        i.Fecha.Date <= hoy);
                    break;

                case "Mes":
                    DateTime inicioMes =
                        new DateTime(hoy.Year, hoy.Month, 1);

                    consulta = consulta.Where(i =>
                        i.Fecha.Date >= inicioMes &&
                        i.Fecha.Date <= hoy);
                    break;

                default:
                    break;
            }

            consulta = estadoActual switch
            {
                "Activos" => consulta.Where(i => i.Activo),
                "Inactivos" => consulta.Where(i => !i.Activo),
                _ => consulta
            };

            DgIngresos.ItemsSource = consulta
                .OrderByDescending(i => i.Fecha)
                .ThenByDescending(i => i.IdIngreso)
                .ToList();
        }
        /// <summary>
        /// Cambiars the filtro.
        /// </summary>
        /// <param name="filtro">The filtro.</param>
        private void CambiarFiltro(string filtro)
        {
            filtroActual = filtro;
            ActualizarBotones();
            AplicarFiltro();
        }

        /// <summary>
        /// Handles the SelectionChanged event of the CmbEstadoIngresos control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SelectionChangedEventArgs"/> instance containing the event data.</param>
        private void CmbEstadoIngresos_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (CmbEstadoIngresos == null ||
                DgIngresos == null)
                return;

            estadoActual =
                (CmbEstadoIngresos.SelectedItem as ComboBoxItem)?
                .Tag?.ToString() ?? "Todos";

            AplicarFiltro();
        }
        /// <summary>
        /// Actualizars the botones.
        /// </summary>
        private void ActualizarBotones()
        {
            Brush colorSeleccionado =
                new SolidColorBrush(
                    Color.FromRgb(124, 194, 207));
            Brush colorNormal = Brushes.WhiteSmoke;

            BtnHoy.Background =
                filtroActual == "Hoy"
                    ? colorSeleccionado
                    : colorNormal;

            BtnSemana.Background =
                filtroActual == "Semana"
                    ? colorSeleccionado
                    : colorNormal;

            BtnMes.Background =
                filtroActual == "Mes"
                    ? colorSeleccionado
                    : colorNormal;

            BtnTodos.Background =
                filtroActual == "Todos"
                    ? colorSeleccionado
                    : colorNormal;
        }
        /// <summary>
        /// Handles the Click event of the Hoy control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Hoy_Click(
            object sender, RoutedEventArgs e)
        {
            CambiarFiltro("Hoy");
        }
        /// <summary>
        /// Handles the Click event of the Semana control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Semana_Click(
            object sender, RoutedEventArgs e)
        {
            CambiarFiltro("Semana");
        }
        /// <summary>
        /// Handles the Click event of the Mes control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Mes_Click(
            object sender, RoutedEventArgs e)
        {
            CambiarFiltro("Mes");
        }
        /// <summary>
        /// Handles the Click event of the BtnTodos control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnTodos_Click(
            object sender, RoutedEventArgs e)
        {
            CambiarFiltro("Todos");
        }
        /// <summary>
        /// Handles the Click event of the AgregarNuevo control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private async void AgregarNuevo_Click(
            object sender, RoutedEventArgs e)
        {
            var ventana = new AgregarIngresoWindow
            {
                Owner = Window.GetWindow(this)
            };

            bool? resultado = ventana.ShowDialog();

            if (resultado == true)
            {
                await CargarIngresosAsync();

                MostrarError(
                    "Ingreso registrado exitosamente.",
                    true);
            }
            else if (ventana.ErrorAlRegistrar)
            {
                MostrarError(
                    "No se pudo registrar el ingreso.",
                    false);
            }
        }
        /// <summary>
        /// Handles the Click event of the EditarIngreso control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private async void EditarIngreso_Click(
            object sender, RoutedEventArgs e)
        {
            if (sender is not Button boton ||
                boton.Tag is not IngresoListado ingreso)
            {
                return;
            }

            var ventana = new EditarIngresoWindow(
                ingreso.IdIngreso)
            {
                Owner = Window.GetWindow(this)
            };

            if (ventana.ShowDialog() == true)
            {
                await CargarIngresosAsync();

                MostrarError(
                    "Ingreso actualizado exitosamente.",
                    true);
            }
        }
    }
}


