
using ClinicSyncDesktop.Services;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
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
    public partial class GraficosView : UserControl
    {
        /// <summary>
        /// The graficos service
        /// </summary>
        private readonly GraficosApiService? _graficosService;
        /// <summary>
        /// The filtro actual
        /// </summary>
        private string filtroActual = "Todos";
        /// <summary>
        /// The numero consulta
        /// </summary>
        private int numeroConsulta = 0;

        /// <summary>
        /// Initializes a new instance of the <see cref="GraficosView"/> class.
        /// </summary>
        public GraficosView()
        {
            InitializeComponent();

            ActualizarBotones();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GraficosView"/> class.
        /// </summary>
        /// <param name="service">The service.</param>
        public GraficosView(GraficosApiService service)
            : this()
        {
            _graficosService = service;
        }
        /// <summary>
        /// Cargars the datos asynchronous.
        /// </summary>
        private async Task CargarDatosAsync()
        {
            if (_graficosService is null)
                return;

            int consultaActual = ++numeroConsulta;
            string filtroSolicitado = filtroActual;

            try
            {
                var datos =
                    await _graficosService.ObtenerGraficoAsync(
                        filtroSolicitado);

                if (consultaActual != numeroConsulta)
                    return;

                TxtTotalIngresos.Text =
                    datos.TotalIngresos.ToString("C2");

                TxtTotalEgresos.Text =
                    datos.TotalEgresos.ToString("C2");

                TxtSaldoNeto.Text =
                    datos.SaldoNeto.ToString("C2");

                TxtSaldoNeto.Foreground =
                    datos.SaldoNeto < 0
                        ? new SolidColorBrush(Colors.DarkRed)
                        : new SolidColorBrush(
                            Color.FromRgb(23, 70, 90));

                if (datos.Grafico is null)
                {
                    ChartIngresosEgresos.Series =
                        Array.Empty<ISeries>();

                    return;
                }

                ChartIngresosEgresos.Series =
                [
                    new ColumnSeries<decimal>
                    {
                        Name = "Ingresos",
                        Values = datos.Grafico.Ingresos,
                        Fill = new SolidColorPaint(
                            SKColors.ForestGreen)
                    },

                    new ColumnSeries<decimal>
                    {
                        Name = "Egresos",
                        Values = datos.Grafico.Egresos,
                        Fill = new SolidColorPaint(
                            SKColors.Crimson)
                    }
                ];

                ChartIngresosEgresos.XAxes =
                [
                    new Axis
                    {
                        Labels = [.. datos.Grafico.Etiquetas],
                        LabelsPaint = new SolidColorPaint(
                            SKColors.DarkSlateGray),
                        TextSize = 14
                    }
                ];

                ChartIngresosEgresos.YAxes =
                [
                    new Axis
                    {
                        Labeler = value => value.ToString("C0"),
                        LabelsPaint = new SolidColorPaint(
                            SKColors.DarkSlateGray)
                    }
                ];
            }
            catch (Exception ex)
            {
                if (consultaActual != numeroConsulta)
                    return;

                MessageBox.Show(
                    "No se pudieron cargar los gráficos: " +
                    ex.Message,
                    "ClinicSync",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
        /// <summary>
        /// Handles the Loaded event of the GraficosView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private async void GraficosView_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            await CargarDatosAsync();
        }

        /// <summary>
        /// Cambiars the filtro.
        /// </summary>
        /// <param name="filtro">The filtro.</param>
        private async void CambiarFiltro(string filtro)
        {
            filtroActual = filtro;

            ActualizarBotones();

            await CargarDatosAsync();
        }
        /// <summary>
        /// Actualizars the botones.
        /// </summary>
        private void ActualizarBotones()
        {
            var colorSeleccion = new SolidColorBrush(
                Color.FromRgb(124, 194, 207));

            var normal = Brushes.WhiteSmoke;

            BtnHoy.Background =
                filtroActual == "Hoy"
                    ? colorSeleccion
                    : normal;

            BtnSemana.Background =
                filtroActual == "Semana"
                    ? colorSeleccion
                    : normal;

            BtnMes.Background =
                filtroActual == "Mes"
                    ? colorSeleccion
                    : normal;

            BtnTodos.Background =
                filtroActual == "Todos"
                    ? colorSeleccion
                    : normal;
        }
        /// <summary>
        /// Handles the Click event of the Hoy control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Hoy_Click(
            object sender,
            RoutedEventArgs e)
        {
            CambiarFiltro("Hoy");
        }
        /// <summary>
        /// Handles the Click event of the Semana control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Semana_Click(
            object sender,
            RoutedEventArgs e)
        {
            CambiarFiltro("Semana");
        }
        /// <summary>
        /// Handles the Click event of the Mes control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Mes_Click(
            object sender,
            RoutedEventArgs e)
        {
            CambiarFiltro("Mes");
        }
        /// <summary>
        /// Handles the Click event of the Todos control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Todos_Click(
            object sender,
            RoutedEventArgs e)
        {
            CambiarFiltro("Todos");
        }
    }
}
