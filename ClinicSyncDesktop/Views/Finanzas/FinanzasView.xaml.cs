
using ClinicSyncDesktop.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ClinicSyncDesktop.Views
{
    public partial class FinanzasView : UserControl
    {
        private Button? botonSeleccionado;

        private ResumenFinanzasView? vistaResumen;
        private IngresosView? vistaIngresos;
        private EgresosView? vistaEgresos;
        private GraficosView? vistaGraficos;

        private readonly Brush colorActivo =
            new SolidColorBrush(
                Color.FromRgb(134, 197, 208));

        private readonly Brush colorInactivo =
            new SolidColorBrush(
                Color.FromRgb(247, 249, 247));

        public FinanzasView()
        {
            InitializeComponent();

            Loaded += FinanzasView_Loaded;
            Unloaded += FinanzasView_Unloaded;

            SeleccionarPestana(BtnResumen);
        }

        private void FinanzasView_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            if (ContenidoFinanzas.Content == null)
            {
                SeleccionarPestana(BtnResumen);
            }
        }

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
        private void Pestana_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is Button boton)
            {
                SeleccionarPestana(boton);
            }
        }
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
