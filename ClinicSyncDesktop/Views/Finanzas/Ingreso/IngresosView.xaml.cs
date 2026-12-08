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
    public partial class IngresosView : UserControl
    {
        private readonly IngresosApiService servicio = new();
        private IngresoListado[] ingresos = Array.Empty<IngresoListado>();
        private string filtroActual = "Todos";
        private string estadoActual = "Todos";
        public event Action<IngresoListado>? EditarIngresoSolicitado;
        private bool cargandoIngresos = false;

        public IngresosView()
        {
            InitializeComponent();
            filtroActual = "Todos";
            ActualizarBotones();
            Loaded += IngresosView_Loaded;
        }
        private async void IngresosView_Loaded(
            object sender, RoutedEventArgs e)
        {
            await CargarIngresosAsync();
        }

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

        private void MostrarError(string mensaje, bool exitoso)
        {
            PanelAvisos.Children.Clear();

            AvisoNotificacion aviso = new AvisoNotificacion(
                mensaje,
                exitoso);

            PanelAvisos.Children.Add(aviso);
        }
        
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
        private void CambiarFiltro(string filtro)
        {
            filtroActual = filtro;
            ActualizarBotones();
            AplicarFiltro();
        }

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
        private void Hoy_Click(
            object sender, RoutedEventArgs e)
        {
            CambiarFiltro("Hoy");
        }
        private void Semana_Click(
            object sender, RoutedEventArgs e)
        {
            CambiarFiltro("Semana");
        }
        private void Mes_Click(
            object sender, RoutedEventArgs e)
        {
            CambiarFiltro("Mes");
        }
        private void BtnTodos_Click(
            object sender, RoutedEventArgs e)
        {
            CambiarFiltro("Todos");
        }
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


