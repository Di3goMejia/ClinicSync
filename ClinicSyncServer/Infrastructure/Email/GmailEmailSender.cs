using System;
using System.Collections.Generic;
using System.Text;
using ClinicSyncServer.Common.Abstracciones;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace ClinicSyncServer.Infrastructure.Email
{
    public class GmailEmailSender : IEmailSender
    {
        private readonly IConfiguration _config;

        public GmailEmailSender(IConfiguration config)
        {
            _config = config;
        }

        private async Task EnviarCorreo(
            string destinatario, string titulo, string cuerpo, CancellationToken ct = default)
        {
            string remitente = _config["Gmail:Correo"] 
                ?? throw new Exception("Falta configurar Gmail.");

            string password = _config["Gmail:Password"]
                ?? throw new Exception("Falta la clave de Gmail.");

            var mensaje = new MimeMessage();

            mensaje.From.Add(new MailboxAddress("ClinicSync", remitente));
            mensaje.To.Add(MailboxAddress.Parse(destinatario));

            mensaje.Subject = titulo;
            mensaje.Body = new TextPart("plain") { Text = cuerpo };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                "smtp.gmail.com", 587,
                SecureSocketOptions.StartTls,
                ct);

            await smtp.AuthenticateAsync(remitente, password, ct);
            await smtp.SendAsync(mensaje, ct);
            await smtp.DisconnectAsync(quit: true, ct);
        }

        public async Task EnviarRestablecimientoAsync(
            string correo, string codigo, CancellationToken ct = default)
        {
            await EnviarCorreo(
                destinatario: correo,
                titulo: "Código de recuperación - ClinicSync",
                cuerpo:
                    "Hola,\n\n" +
                    "Solicitaste restablecer tu contraseña.\n\n" +
                    "Tu código de recuperación es:\n\n" +
                    codigo + "\n\n" +
                    "Este código caduca en 10 minutos.\n\n" +
                    "Si no solicitaste este cambio, " +
                    "ignora este mensaje.\n\n" +
                    "ClinicSync",
                ct
            );
        }

        public async Task EnviarReactivacionAsync(
            string correo, string nombre, CancellationToken ct = default)
        {
            await EnviarCorreo(
                destinatario: correo,
                titulo: "Cuenta reactivada - ClinicSync",
                cuerpo:
                    $"Hola, {nombre}\n\n" +
                    $"Tu cuenta de ClinicSync ha sido reactivada por un administrador." +
                    $"Puedes iniciar sesión con tus credenciales habituales.\n\n" +
                    $"ClinicSync",
                ct
            );
        }

        public async Task EnviarDesactivacionAsync(
            string correo,
            string nombre,
            CancellationToken ct = default)
        {
            await EnviarCorreo(
                destinatario: correo,
                titulo: "Cuenta desactivada - ClinicSync",
                cuerpo:
                    $"Hola, {nombre}\n\n" +
                    $"Un administrador ha desactivado tu cuenta de ClinicSync.\n\n" +
                    $"Si consideras que esto es un error, comunicate con el administrador del sistema.\n\n" +
                    $"ClinicSync",
                ct
            );
        }

        public async Task EnviarActivacionAsync(
            string correo, string nombre, string token, CancellationToken ct = default)
        {
            await EnviarCorreo(
                destinatario: correo,
                titulo: "Activación de Cuenta - ClinicSync",
                cuerpo:
                    $"Hola, {nombre}\n\n" +
                    $"Un administrador te ha creado una cuenta en ClinicSync.\n\n" +
                    $"Para ingresar, utiliza el siguiente código en la pantalla de Activar cuenta:\n\n" +
                    $"{token}\n\n" +
                    $"Este código caduca en 1 día.\n\n" +
                    $"ClinicSync",
                ct
            );
        }

        public async Task EnviarCambioCorreoLoginAsync(string correoAntiguo, string correoNuevo, string nombre, CancellationToken ct = default) 
        {
            await EnviarCorreo(
                destinatario: correoAntiguo,
                titulo: "Correo de acceso cambiado - ClinicSync",
                cuerpo:
                    $"Hola, {nombre}\n\n" +
                    $"Un administrador ha cambiado tu correo de acceso en ClinicSync de {correoAntiguo} a {correoNuevo}.\n\n" +
                    $"Si reconoces este cambio, puedes acceder a tu cuenta utilizando el nuevo correo.\n\n" +
                    $"Si no solicitaste este cambio, comunicate de inmediato con el administrador del sistema.\n\n" +
                    $"ClinicSync",
                ct
            );

            await EnviarCorreo(
                destinatario: correoNuevo,
                titulo: "Correo de acceso cambiado - ClinicSync",
                cuerpo:
                    $"Hola, {nombre}\n\n" +
                    $"Un administrador ha cambiado tu correo de acceso en ClinicSync de {correoAntiguo} a {correoNuevo}.\n\n" +
                    $"A partir de ahora, utiliza {correoNuevo} para acceder a tu cuenta.\n\n" +
                    $"Si tienes problemas para ingresar, comunicate con el administrador del sistema.\n\n" +
                    $"ClinicSync",
                ct
            );
        }

        public async Task EnviarCambioNombreUsuarioAsync(string correo, string usuarioAntiguo, string usuarioNuevo, string nombre, CancellationToken ct = default) 
        {
            await EnviarCorreo(
                destinatario: correo,
                titulo: "Nombre de usuario cambiado - ClinicSync",
                cuerpo:
                    $"Hola, {nombre}\n\n" +
                    $"Un administrador ha cambiado tu nombre de usuario en ClinicSync de {usuarioAntiguo} a {usuarioNuevo}.\n\n" +
                    $"A partir de ahora, utiliza {usuarioNuevo} para acceder a tu cuenta.\n\n" +
                    $"Si no reconoces este cambio, comunicate de inmediato con el administrador del sistema.\n\n" +
                    $"ClinicSync",
                ct
            );
        }
    }
}
