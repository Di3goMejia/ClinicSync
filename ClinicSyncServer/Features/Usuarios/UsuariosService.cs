using ClinicSyncServer.Common.Abstracciones;
using ClinicSyncServer.Common;
using ClinicSyncServer.Features.Usuarios.Data;
using ClinicSyncServer.Features.Usuarios.Projections;
using ClinicSyncServer.Features.Usuarios.Requests;
using ClinicSyncServer.Features.Usuarios.Responses;
using ClinicSyncServer.Features.Auth;
using ClinicSyncServer.Features.Auth.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using ClinicSyncServer.Features.Auth.Requests;

namespace ClinicSyncServer.Features.Usuarios
{
    public class UsuariosService(
        UsuariosRepository repo,
        IEmailSender correo,
        IStorageService almacen,
        IPasswordHasher hasher,
        TokensUsuarioRepository tokens,
        IAuthService auth) : IUsuariosService
    {
        private static readonly TimeSpan VigenciaActivacion = TimeSpan.FromHours(24); 
        private const string PropositoActivacion = "PRIMER_LOGIN";
        private const int DimensionMinimaImagen = 200;
        private const int DimensionMaximaImagen = 2000;

        public async Task<CrearUsuarioResponse> CrearAsync(CrearUsuarioRequest req, CancellationToken ct = default)
        {
            var (identidad, nombres, apellidos, telefono) =
                NormalizarYValidarDatosPersonales(req.Identidad, req.Nombres, req.Apellidos, req.FechaNacimiento, req.Telefono);
            var nombreUsuario = ValidarNombreUsuario(req.NombreUsuario);

            var solicitud = req with
            {
                Identidad = identidad,
                Nombres = nombres,
                Apellidos = apellidos,
                Telefono = telefono,
                NombreUsuario = nombreUsuario
            };

            // Generar el token de activación de 6 dígitos.
            var (token, tokenHash) = await GenerarTokenActivacionAsync(ct);
            var expira = DateTime.UtcNow.Add(VigenciaActivacion);

            // Crear el usuario.
            var resp = await repo.CrearConEmpleadoAsync(solicitud, tokenHash, expira, ct);

            // Enviar el correo.
            await correo.EnviarActivacionAsync(solicitud.CorreoLogin, solicitud.Nombres, token, ct);
            return resp;
        }

        public async Task EliminarImagenPerfilAsync(
            int idUsuario,
            CancellationToken ct = default)
        {
            // Desvincular la fotografía del usuario.
            // NO eliminar el archivo físico.
            await repo.EliminarImagenPerfilAsync(idUsuario, ct);
        }

        public async Task<UsuarioDetalleResponse?> ObtenerAsync(int idSolicitado, int idSolicitante, bool puedeVerTodos, CancellationToken ct = default)
        {
            // Una persona sin el permiso de leer usuarios solo puede consultar la información de su
            // propio usuario.
            if (!puedeVerTodos && idSolicitado != idSolicitante)
                return null;

            var u = await repo.ObtenerPorIdAsync(idSolicitado, ct);
            if (u is null) return null;

            return new UsuarioDetalleResponse(u.IdUsuario, u.IdEmpleado, u.Identidad, 
                u.Nombres, u.Apellidos, u.FechaNacimiento, u.Genero, u.Telefono, 
                u.CorreoContacto, u.ImagenPerfil, u.NombreUsuario, u.CorreoLogin, 
                u.IdRol, u.Estado, u.FechaRegistro);
        }

        public async Task<IEnumerable<UsuarioListado>> ListarAsync(CancellationToken ct = default)
        {
            return await repo.ListarAsync(ct);
        }

        public async Task ModificarAsync(ModificarUsuarioRequest req, int idSolicitante, bool puedeEditarTodos, CancellationToken ct = default)
        {
            // Una persona sin el permiso de editar usuarios solo puede editar la información de su propio usuario.
            if (!puedeEditarTodos && req.IdUsuario != idSolicitante)
                throw new KeyNotFoundException("El usuario no existe.");

            var (identidad, nombres, apellidos, telefono) =
                NormalizarYValidarDatosPersonales(req.Identidad, req.Nombres, req.Apellidos, req.FechaNacimiento, req.Telefono);

            await repo.ModificarAsync(req with
            {
                Identidad = identidad,
                Nombres = nombres,
                Apellidos = apellidos,
                Telefono = telefono
            }, ct);
        }

        public async Task ModificarRolAsync(ModificarRolUsuarioRequest req, int idSolicitante, CancellationToken ct = default)
        {
            if (req.IdUsuario == idSolicitante)
                throw new ReglaNegocioException("No se puede modificar el rol del usuario activo.", 0);

            await repo.ModificarRolAsync(req, ct);
        }

        public async Task CambiarNombreUsuarioAsync(
            CambiarNombreUsuarioRequest req,
            int idAdministrador,
            CancellationToken ct = default)
        {
            if (req.IdUsuario is not int idUsuario)
                throw new ReglaNegocioException("El usuario es obligatorio.", 0);

            var nuevoNombreUsuario = ValidarNombreUsuario(req.NuevoNombreUsuario);
            var usuario = await repo.ObtenerPorIdAsync(idUsuario, ct)
                ?? throw new KeyNotFoundException("El usuario no existe.");

            await repo.CambiarNombreUsuarioAsync(req with { NuevoNombreUsuario = nuevoNombreUsuario }, ct);
            await correo.EnviarCambioNombreUsuarioAsync(usuario.CorreoLogin, usuario.NombreUsuario, nuevoNombreUsuario, usuario.Nombres, ct);
        }

        public async Task CambiarCorreoLoginAsync(
            CambiarCorreoLoginRequest req,
            int idAdministrador,
            CancellationToken ct = default)
        {
            await VerificarAdministradorAsync(idAdministrador, req.PasswordAdministrador, ct);

            if (req.IdUsuario is not int idUsuario)
                throw new ReglaNegocioException("El usuario es obligatorio.", 0);

            var usuario = await repo.ObtenerPorIdAsync(idUsuario, ct)
                ?? throw new KeyNotFoundException("El usuario no existe.");

            await repo.CambiarCorreoLoginAsync(req with { NuevoCorreo = req.NuevoCorreo.Trim() }, ct);
            await correo.EnviarCambioCorreoLoginAsync(usuario.CorreoLogin, req.NuevoCorreo.Trim(), usuario.Nombres, ct);
        }

        public async Task CambiarMiCorreoAsync(
            int idUsuario,
            CambiarMiCorreoRequest req,
            CancellationToken ct = default)
        {
            await VerificarUsuarioAsync(idUsuario, req.ContrasenaActual, ct);

            var usuario = await repo.ObtenerPorIdAsync(idUsuario)
                ?? throw new KeyNotFoundException("El usuario no existe.");

            var nuevoCorreo = req.NuevoCorreo.Trim();
            if (string.Equals(usuario.CorreoLogin, nuevoCorreo, StringComparison.OrdinalIgnoreCase))
                throw new ReglaNegocioException("El nuevo correo debe ser diferente al actual.", 0);

            await repo.CambiarCorreoLoginAsync(new CambiarCorreoLoginRequest(idUsuario, nuevoCorreo, req.ContrasenaActual), ct);
            await correo.EnviarCambioCorreoLoginAsync(usuario.CorreoLogin, nuevoCorreo, usuario.Nombres, ct);
        }

        public async Task SubirImagenPerfilAsync(int idUsuario, IFormFile archivo, CancellationToken ct = default)
        {
            const long tamanoMaximo = 5 * 1024 * 1024;
            if (archivo.Length == 0 || archivo.Length > tamanoMaximo)
                throw new ReglaNegocioException("La imagen debe tener contenido y no superar los 5 MB.", 0);

            var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
            var tipoMime = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => throw new ReglaNegocioException("Solo se permiten imágenes JPG, JPEG o PNG.", 0)
            };

            await using var entrada = archivo.OpenReadStream();
            using var memoria = new MemoryStream();
            await entrada.CopyToAsync(memoria, ct);
            var contenido = memoria.ToArray();

            if (!TipoImagenValido(contenido, extension))
                throw new ReglaNegocioException("El contenido no corresponde al tipo de imagen.", 0);

            ValidarDimensionesImagen(contenido, extension);

            var clave = $"usuarios/{idUsuario}/perfil/{Guid.NewGuid():N}{extension}";
            var claveAnterior = await repo.ObtenerImagenPerfilAsync(idUsuario);

            await using var subida = new MemoryStream(contenido);
            await almacen.SubirAsync(clave, subida, tipoMime, ct);

            try
            {
                await repo.CambiarImagenPerfilAsync(idUsuario, clave, ct);
            }
            catch
            {
                await almacen.EliminarAsync(clave, CancellationToken.None);
                throw;
            }
        }

        public async Task<ContenidoAlmacenado?> ObtenerImagenPerfilAsync(int idUsuario, CancellationToken ct = default)
        {
            var clave = await repo.ObtenerImagenPerfilAsync(idUsuario);
            return string.IsNullOrWhiteSpace(clave)
                ? null
                : await almacen.AbrirAsync(clave, ct);
        }

        private static bool TipoImagenValido(byte[] contenido, string extension)
        {
            byte[] firma = extension switch
            {
                ".png" => [137, 80, 78, 71, 13, 10, 26, 10],
                ".jpg" or ".jpeg" => [0xff, 0xd8, 0xff],
                _ => []
            };

            return contenido.Length >= firma.Length && contenido.AsSpan(0, firma.Length).SequenceEqual(firma);
        }

        private async Task<(string Token, byte[] TokenHash)> GenerarTokenActivacionAsync(CancellationToken ct = default)
        {
            string token;
            byte[] tokenHash;
            do
            {
                token = RandomNumberGenerator.GetInt32(100000, 1000000).ToString("D6");
                tokenHash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            } while (await tokens.ExisteTokenHashAsync(tokenHash, ct));

            return (token, tokenHash);
        }

        public async Task ReenviarActivacionAsync(int idUsuario, CancellationToken ct = default)
        {
            var usuario = await repo.ObtenerPorIdAsync(idUsuario)
                ?? throw new KeyNotFoundException("El usuario no existe.");

            if (!usuario.Estado.Equals("PENDIENTE", StringComparison.OrdinalIgnoreCase))
                throw new ReglaNegocioException("Solo se puede reenviar la activación a cuentas pendientes.", 0);

            var (token, tokenHash) = await GenerarTokenActivacionAsync(ct);
            await tokens.AnularPendientesAsync(idUsuario, PropositoActivacion, ct);
            await tokens.InsertarAsync(idUsuario, tokenHash, PropositoActivacion,
                DateTime.UtcNow.Add(VigenciaActivacion), ct);
            await correo.EnviarActivacionAsync(usuario.CorreoLogin, usuario.Nombres, token, ct);
        }

        public async Task DesactivarAsync(int idUsuario, int idAdministrador, string password, CancellationToken ct = default)
        {
            if (idUsuario == idAdministrador)
            {
                throw new ReglaNegocioException("No puede desactivar su propio usuario.", 0);
            }
            
            await VerificarAdministradorAsync(idAdministrador, password, ct);
            var usuario = await repo.ObtenerPorIdAsync(idUsuario)
                ?? throw new KeyNotFoundException("El usuario no existe.");

            if (usuario.Estado.Equals("PENDIENTE", StringComparison.OrdinalIgnoreCase))
                throw new ReglaNegocioException("No se puede desactivar un usuario en estado PENDIENTE.", 0);

            await repo.CambiarEstadoAsync(idUsuario, activo: false, ct);
            await correo.EnviarDesactivacionAsync(usuario.CorreoLogin, usuario.Nombres, ct);
        }

        public async Task ReactivarAsync(int idUsuario, int idAdministrador, string password, CancellationToken ct = default)
        {
            await VerificarAdministradorAsync(idAdministrador, password, ct);
            var usuario = await repo.ObtenerPorIdAsync(idUsuario)
                ?? throw new KeyNotFoundException("El usuario no existe.");

            if (usuario.Estado.Equals("PENDIENTE", StringComparison.OrdinalIgnoreCase))
                throw new ReglaNegocioException("No se puede reactivar un usuario en estado PENDIENTE.", 0);

            await repo.CambiarEstadoAsync(idUsuario, activo: true, ct);
            await correo.EnviarReactivacionAsync(usuario.CorreoLogin, usuario.Nombres, ct);
        }

        public async Task RestablecerPasswordAsync(int idUsuario, int idAdministrador, string password, CancellationToken ct = default)
        {
            await VerificarAdministradorAsync(idAdministrador, password, ct);
            var usuario = await repo.ObtenerPorIdAsync(idUsuario)
                ?? throw new KeyNotFoundException("El usuario no existe.");

            if (usuario.Estado.Equals("PENDIENTE", StringComparison.OrdinalIgnoreCase))
                throw new ReglaNegocioException("No se puede restablecer la contraseña de un usuario en estado PENDIENTE.", 0);

            await auth.SolicitarRestablecimientoAsync(usuario.CorreoLogin, ct);
        }

        private static (string Identidad, string Nombres, string Apellidos, string Telefono) NormalizarYValidarDatosPersonales(
            string identidad, string nombres, string apellidos, DateOnly fechaNacimiento, string telefono)
        {
            if (!ValidacionIdentidad.EsValida(identidad, out var identidadDigitos))
                throw new ReglaNegocioException("La identidad debe ser un DNI válido de 13 dígitos (solo dígitos, espacios o guiones).", 0);

            var nombresNorm = NormalizarYValidarNombre(nombres, "Los nombres deben tener entre 2 y 50 caracteres alfabéticos.");
            var apellidosNorm = NormalizarYValidarNombre(apellidos, "Los apellidos deben tener entre 2 y 50 caracteres alfabéticos.");

            var hoy = DateOnly.FromDateTime(DateTime.Today);
            if (fechaNacimiento.Year < 1900)
                throw new ReglaNegocioException("La fecha de nacimiento no puede ser anterior al año 1900.", 0);
            if (fechaNacimiento > hoy)
                throw new ReglaNegocioException("La fecha de nacimiento no puede ser futura.", 0);
            if (fechaNacimiento.Year >= hoy.Year || fechaNacimiento > hoy.AddYears(-18))
                throw new ReglaNegocioException("El usuario debe ser mayor de 18 años.", 0);

            var telLimpio = telefono.Trim();
            var telNorm = Regex.Replace(telLimpio, @"[\s\-()]", "");
            if (!Regex.IsMatch(telNorm, @"^\+[1-9]\d{6,14}$") &&
                !Regex.IsMatch(telNorm, @"^[23789]\d{7}$"))
                throw new ReglaNegocioException("El teléfono debe ser un número local de 8 dígitos o un teléfono E.164 válido. Se permiten espacios, guiones y paréntesis.", 0);

            return (identidadDigitos, nombresNorm, apellidosNorm, telNorm);
        }

        private static string NormalizarYValidarNombre(string valor, string mensajeError)
        {
            var normalizado = Regex.Replace(valor.Trim(), @"\s+", " ");
            if (normalizado.Length < 2 || normalizado.Length > 50 || !Regex.IsMatch(normalizado, @"^[\p{L}]+(?: [\p{L}]+)*$"))
                throw new ReglaNegocioException(mensajeError, 0);
            return normalizado;
        }

        private static string ValidarNombreUsuario(string nombreUsuario)
        {
            var limpio = nombreUsuario.Trim();
            if (limpio.Length < 2 || limpio.Length > 64 || !Regex.IsMatch(limpio, @"^[\p{L}0-9_.\-]+$"))
                throw new ReglaNegocioException("El nombre de usuario debe tener entre 2 y 64 caracteres y solo puede contener letras, números, '_', '.' o '-'.", 0);
            if (limpio.All(char.IsDigit))
                throw new ReglaNegocioException("El nombre de usuario no puede componerse solo de números.", 0);
            return limpio;
        }

        private static void ValidarDimensionesImagen(byte[] contenido, string extension)
        {
            var dimensiones = extension == ".png"
                ? ObtenerDimensionesPng(contenido)
                : ObtenerDimensionesJpeg(contenido);

            if (dimensiones is not var (ancho, alto))
                throw new ReglaNegocioException("No fue posible leer las dimensiones de la imagen.", 0);

            if (ancho < DimensionMinimaImagen || alto < DimensionMinimaImagen ||
                ancho > DimensionMaximaImagen || alto > DimensionMaximaImagen)
            {
                throw new ReglaNegocioException(
                    $"La imagen debe medir entre {DimensionMinimaImagen}x{DimensionMinimaImagen} y {DimensionMaximaImagen}x{DimensionMaximaImagen} píxeles.", 0);
            }
        }

        private static (int Ancho, int Alto)? ObtenerDimensionesPng(byte[] data)
        {
            if (data.Length < 24 || data[12] != 'I' || data[13] != 'H' || data[14] != 'D' || data[15] != 'R')
                return null;

            int ancho = (data[16] << 24) | (data[17] << 16) | (data[18] << 8) | data[19];
            int alto = (data[20] << 24) | (data[21] << 16) | (data[22] << 8) | data[23];
            return (ancho, alto);
        }

        private static (int Ancho, int Alto)? ObtenerDimensionesJpeg(byte[] data)
        {
            int i = 2;
            while (i + 4 < data.Length)
            {
                if (data[i] != 0xFF)
                {
                    i++;
                    continue;
                }

                while (i < data.Length && data[i] == 0xFF)
                    i++;

                if (i >= data.Length)
                    break;

                byte marcador = data[i++];
                if (marcador is 0xD8 or 0xD9 or 0x01 || (marcador >= 0xD0 && marcador <= 0xD7))
                    continue;

                if (i + 1 >= data.Length)
                    break;

                int longitud = (data[i] << 8) | data[i + 1];
                if (longitud < 2 || i + longitud > data.Length)
                    break;

                bool esSof = marcador is >= 0xC0 and <= 0xCF && marcador is not (0xC4 or 0xC8 or 0xCC);
                if (esSof && i + 7 < data.Length)
                {
                    int alto = (data[i + 3] << 8) | data[i + 4];
                    int ancho = (data[i + 5] << 8) | data[i + 6];
                    return (ancho, alto);
                }

                i += longitud;
            }

            return null;
        }

        private async Task VerificarAdministradorAsync(int idAdministrador, string password, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new NoAutorizadoException("La contraseña del administrador es obligatoria.");

            var hash = await repo.ObtenerClavePasswordAsync(idAdministrador, ct);
            if (hash is null || !hasher.Comparar(password, hash))
                throw new NoAutorizadoException("La contraseña del administrador no es válida.");
        }

        private async Task VerificarUsuarioAsync(int idUsuario, string password, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new NoAutorizadoException("Debe ingresar su contraseña actual.");

            var hash = await repo.ObtenerClavePasswordAsync(idUsuario, ct);
            if (hash is null || !hasher.Comparar(password, hash))
                throw new NoAutorizadoException("La contraseña actual no es válida.");
        }
    }
}
