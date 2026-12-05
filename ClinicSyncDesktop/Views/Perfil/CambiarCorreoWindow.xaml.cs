using ClinicSyncDesktop.Data;
using System;
using System.ComponentModel.DataAnnotations;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace ClinicSyncDesktop.Views
{
    public partial class CambiarCorreoWindow : Window
    {
        private bool sincronizando;
        private bool guardando;

        private static readonly Brush Verde = new SolidColorBrush(Color.FromRgb(32, 145, 70));
        private static readonly Brush Rojo = new SolidColorBrush(Color.FromRgb(221, 53, 78));

        public string? ErrorCambio { get; private set; }

        public CambiarCorreoWindow()
        {
            InitializeComponent();
            Validar();
        }

        private void Validar()
        {
            if (BtnGuardar == null)
                return;

            string nuevo = TxtNuevoCorreo.Text.Trim();
            string confirmar = TxtConfirmarCorreo.Text.Trim();
            string contrasena = PbContrasena.Password;

            bool nuevoValido = !string.IsNullOrWhiteSpace(nuevo) && new EmailAddressAttribute().IsValid(nuevo);
            bool coinciden = nuevo.Length > 0 && string.Equals(nuevo, confirmar, StringComparison.OrdinalIgnoreCase);

            if (string.IsNullOrWhiteSpace(nuevo) && string.IsNullOrWhiteSpace(confirmar))
            {
                TextoCoincidencia.Text = "";
            }
            else if (!nuevoValido)
            {
                TextoCoincidencia.Text = "Formato de correo no válido.";
                TextoCoincidencia.Foreground = Rojo;
            }
            else if (confirmar.Length == 0)
            {
                TextoCoincidencia.Text = "";
            }
            else if (coinciden)
            {
                TextoCoincidencia.Text = "✔ Los correos coinciden.";
                TextoCoincidencia.Foreground = Verde;
            }
            else
            {
                TextoCoincidencia.Text = "✖ Los correos no coinciden.";
                TextoCoincidencia.Foreground = Rojo;
            }

            BtnGuardar.IsEnabled = !guardando && nuevoValido && coinciden && !string.IsNullOrWhiteSpace(contrasena);
        }

        private void Campos_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            TxtError.Visibility = Visibility.Collapsed;
            Validar();
        }

        private void Campos_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sincronizando) return;
            sincronizando = true;
            TxtContrasenaVisible.Text = PbContrasena.Password;
            sincronizando = false;
            TxtError.Visibility = Visibility.Collapsed;
            Validar();
        }

        private void ContrasenaVisible_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (sincronizando) return;
            sincronizando = true;
            PbContrasena.Password = TxtContrasenaVisible.Text;
            sincronizando = false;
            TxtError.Visibility = Visibility.Collapsed;
            Validar();
        }

        private void AlternarVisibilidadContrasena_Click(object sender, RoutedEventArgs e)
        {
            bool mostrar = PbContrasena.Visibility == Visibility.Visible;
            PbContrasena.Visibility = mostrar ? Visibility.Collapsed : Visibility.Visible;
            TxtContrasenaVisible.Visibility = mostrar ? Visibility.Visible : Visibility.Collapsed;
        }

        private async void Guardar_Click(object sender, RoutedEventArgs e)
        {
            if (guardando) return;

            Validar();
            if (!BtnGuardar.IsEnabled) return;

            guardando = true;
            BtnGuardar.IsEnabled = false;
            TxtError.Visibility = Visibility.Collapsed;

            try
            {
                await ClienteApi.CambiarMiCorreoAsync(
                    TxtNuevoCorreo.Text.Trim(),
                    PbContrasena.Password);

                DialogResult = true;
            }
            catch (Exception ex)
            {
                ErrorCambio = ex.Message;
                TxtError.Text = ex.Message;
                TxtError.Visibility = Visibility.Visible;
            }
            finally
            {
                guardando = false;
                Validar();
            }
        }

        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            if (guardando) return;

            bool hayTexto = !string.IsNullOrWhiteSpace(TxtNuevoCorreo.Text) ||
                            !string.IsNullOrWhiteSpace(TxtConfirmarCorreo.Text) ||
                            !string.IsNullOrWhiteSpace(PbContrasena.Password);

            if (hayTexto)
            {
                var confirmar = new ConfirmarDescarteWindow("¿Seguro que desea descartar este cambio?")
                {
                    Owner = this
                };

                if (confirmar.ShowDialog() != true)
                    return;
            }

            DialogResult = false;
        }

        private void Encabezado_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }
    }
}
