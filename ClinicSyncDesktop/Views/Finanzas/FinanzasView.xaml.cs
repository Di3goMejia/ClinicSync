
using ClinicSyncDesktop.Services;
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
    public partial class FinanzasView : UserControl
    {
        /// <summary>
        /// The boton seleccionado
        /// </summary>
        private Button? botonSeleccionado;

        /// <summary>
        /// The vista resumen
        /// </summary>
        private ResumenFinanzasView? vistaResumen;
        /// <summary>
        /// The vista ingresos
        /// </summary>
        private IngresosView? vistaIngresos;
        /// <summary>
        /// The vista egresos
        /// </summary>
        private EgresosView? vistaEgresos;
        /// <summary>
        /// The vista graficos
        /// </summary>
        private GraficosView? vistaGraficos;

        /// <summary>
        /// The color activo
        /// </summary>
        private readonly Brush colorActivo =
            new SolidColorBrush(
                Color.FromRgb(134, 197, 208));

        /// <summary>
        /// The color inactivo
        /// </summary>
        private readonly Brush colorInactivo =
            new SolidColorBrush(
                Color.FromRgb(247, 249, 247));

        /// <summary>
        /// Initializes a new instance of the <see cref="FinanzasView"/> class.
        /// </summary>
        public FinanzasView()
        {
            InitializeComponent();

            Loaded += FinanzasView_Loaded;
            Unloaded += FinanzasView_Unloaded;

            SeleccionarPestana(BtnResumen);
        }

        /// <summary>
        /// Handles the Loaded event of the FinanzasView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void FinanzasView_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            if (ContenidoFinanzas.Content == null)
            {
                SeleccionarPestana(BtnResumen);
            }
        }

        /// <summary>
        /// Handles the Unloaded event of the FinanzasView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void FinanzasView_Unloaded(
            object sender,
            RoutedEventArgs e)
        {
            ContenidoFinanzas.Content = null;

            vistaResumen = null;
            vistaIngresos = null;
            vistaEgresos = null;
            vistaGraficos = null;

            BtnResumen.Background = colorInactivo;
            BtnIngresos.Background = colorInactivo;
            BtnEgresos.Background = colorInactivo;
            BtnGraficos.Background = colorInactivo;

            botonSeleccionado = null;
        }
        /// <summary>
        /// Handles the Click event of the Pestana control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Pestana_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is Button boton)
            {
                SeleccionarPestana(boton);
            }
        }
        /// <summary>
        /// Seleccionars the pestana.
        /// </summary>
        /// <param name="boton">The boton.</param>
        private void SeleccionarPestana(
            Button boton)
        {
            if (botonSeleccionado != null)
            {
                botonSeleccionado.Background =
                    colorInactivo;
            }

            boton.Background = colorActivo;

            botonSeleccionado = boton;

            string modulo =
                boton.Tag?.ToString() ?? "";

            AbrirModulo(modulo);
        }
        /// <summary>
        /// Abrirs the modulo.
        /// </summary>
        /// <param name="modulo">The modulo.</param>
        private void AbrirModulo(string modulo)
        {
            switch (modulo)
            {
                case "Resumen":

                    vistaResumen ??=
                        new ResumenFinanzasView(
                            new ResumenFinanzasApiService());

                    ContenidoFinanzas.Content = vistaResumen;

                    break;

                case "Ingresos":

                    vistaIngresos ??= new IngresosView();

                    ContenidoFinanzas.Content = vistaIngresos;

                    break;

                case "Egresos":

                    vistaEgresos ??=
                        new EgresosView(
                            new EgresosApiService());

                    ContenidoFinanzas.Content = vistaEgresos;

                    break;

                case "Graficos":

                    vistaGraficos ??=
                        new GraficosView(
                            new GraficosApiService());

                    ContenidoFinanzas.Content = vistaGraficos;

                    break;
            }
        }
    }
}
