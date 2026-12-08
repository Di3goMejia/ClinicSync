using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ClinicSyncDesktop.Models;
using ClinicSyncDesktop.Services;

namespace ClinicSyncDesktop.Views.Notificaciones
{
    public partial class NotificacionesView : UserControl
    {
        
        private readonly NotificacionesApiService servicio = new();

        
        private Notificacion[] todas =
            Array.Empty<Notificacion>();

        private bool listo;
        private bool cargando;

        
        public NotificacionesView()
        {
            InitializeComponent();

            Loaded += NotificacionesView_Loaded;
        }

        
        private async void NotificacionesView_Loaded(
            object sender, RoutedEventArgs e)
        {
            if (listo)
                return;

            listo = true;

            await RecargarAsync();
        }

        
        private async Task RecargarAsync()
        {
            if (cargando)
                return;

            cargando = true;

            ErrorListado.Text = "";
            ErrorListado.Visibility = Visibility.Collapsed;

            try
            {
                todas = await servicio.ListarAsync();

                Pintar();
            }
            catch (Exception ex)
            {
                ErrorListado.Text =
                    "No se pudieron cargar las notificaciones: " +
                    ex.Message;

                ErrorListado.Visibility = Visibility.Visible;
            }
            finally
            {
                cargando = false;
            }
        }

        
        private void Pintar()
        {
            if (!listo ||
                Lista == null ||
                CmbTipo == null ||
                CmbEstado == null ||
                TxtBuscar == null ||
                DpDesde == null)
            {
                return;
            }

            string? tipo =
                (CmbTipo.SelectedItem as ComboBoxItem)?
                    .Tag?.ToString();

            string? estado =
                (CmbEstado.SelectedItem as ComboBoxItem)?
                    .Tag?.ToString();

            string buscar = TxtBuscar.Text.Trim();

            var consulta = todas
                .Where(n =>
                    !n.Archivada &&
                    (string.IsNullOrEmpty(tipo) ||
                     n.Tipo == tipo) &&

                    (string.IsNullOrEmpty(estado) ||
                     (estado == "LEIDA"
                         ? n.Leida
                         : !n.Leida)) &&

                    (!DpDesde.SelectedDate.HasValue ||
                     n.FechaCreacion.Date >=
                         DpDesde.SelectedDate.Value.Date) &&

                    (buscar.Length == 0 ||
                     n.Titulo.Contains(
                         buscar,
                         StringComparison.OrdinalIgnoreCase) ||
                     n.Descripcion.Contains(
                         buscar,
                         StringComparison.OrdinalIgnoreCase)))
                .OrderBy(n => n.Leida)
                .ThenByDescending(n => n.FechaCreacion)
                .ToList();

            
            Lista.Children.Clear();

            
            if (consulta.Count == 0)
            {
                Lista.Children.Add(new TextBlock
                {
                    Text =
                        "No hay notificaciones para los filtros seleccionados.",

                    Foreground = new SolidColorBrush(
                        Color.FromRgb(23, 71, 90)),

                    Margin = new Thickness(14, 20, 14, 0),

                    TextWrapping = TextWrapping.Wrap,

                    HorizontalAlignment =
                        HorizontalAlignment.Center
                });

                return;
            }

            
            foreach (var n in consulta)
            {
                Lista.Children.Add(
                    NotificacionesVisuales.CrearTarjeta(
                        n,

                        
                        async () =>
                        {
                            await servicio.MarcarLeidaAsync(
                                n.IdNotificacion);

                            await RecargarAsync();
                        },

                        
                        async () =>
                        {
                            await servicio.ArchivarAsync(
                                n.IdNotificacion);

                            await RecargarAsync();
                        },

                        true));
            }
        }

        
        private void FiltroCambiado(
            object sender,
            TextChangedEventArgs e)
        {
            Pintar();
        }

        
        private void FiltroFechaCambiado(
            object sender,
            SelectionChangedEventArgs e)
        {
            Pintar();
        }

        
        private void ComboCambiado(
            object sender,
            SelectionChangedEventArgs e)
        {
            Pintar();
        }

        
        private async void MarcarTodas_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                await servicio.MarcarTodasAsync();

                await RecargarAsync();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        
        private async void ArchivarLeidas_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                foreach (var n in todas.Where(
                    n => n.Leida && !n.Archivada))
                {
                    await servicio.ArchivarAsync(
                        n.IdNotificacion);
                }

                await RecargarAsync();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        
        private void MostrarError(Exception ex)
        {
            ErrorListado.Text = ex.Message;
            ErrorListado.Visibility = Visibility.Visible;
        }

        
        private void Limpiar_Click(
            object sender,
            RoutedEventArgs e)
        {
            CmbTipo.SelectedIndex = 0;
            CmbEstado.SelectedIndex = 0;
            DpDesde.SelectedDate = null;
            TxtBuscar.Text = "";

            Pintar();
        }
    }
}

