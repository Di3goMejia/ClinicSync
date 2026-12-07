using Amazon.Runtime.Internal.Util;
using ClinicSyncServer.Features.Auth.Data;
using ClinicSyncServer.Infrastructure.Facial;
using System.Globalization;
using System.Security.Cryptography;


namespace ClinicSyncServer.Features.Auth.Factores
{
    public sealed class FactorSegundoFacial(
        Metodos2FARepository metodos2FA,
        ServicioReconocimientoFacial reconocimiento,
        IConfiguration config) : IFactorSegundoService
    {
        private const int MaximoBytesImagen = 5 * 1024 * 1024;

        public async Task<bool> VerificarAsync(
            int idUsuario,
            string prueba,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(prueba))
                return false;

            int maximoCaracteresBase64 =
                ((MaximoBytesImagen + 2) / 3) * 4;

            if (prueba.Length > maximoCaracteresBase64)
                return false;

            byte[]? imagenBytes = null;
            byte[]? modeloBytes = null;

            try
            {
                imagenBytes = Convert.FromBase64String(prueba);

                if (imagenBytes.Length == 0 ||
                    imagenBytes.Length > MaximoBytesImagen)
                {
                    return false;
                }

                modeloBytes =
                    await metodos2FA.ObtenerCredencialActivaAsync(
                        idUsuario, ct);

                if (modeloBytes == null || modeloBytes.Length == 0)
                    return false;

                reconocimiento.CargarModeloDesdeBytes(modeloBytes);

                var resultado = reconocimiento.Predecir(imagenBytes);

                string? valorUmbral =
                    config["Facial:UmbralDistancia"];

                if (!double.TryParse(
                        valorUmbral,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out double umbral) ||
                    !double.IsFinite(umbral) ||
                    umbral <= 0)
                {
                    throw new InvalidOperationException(
                        "El umbral de reconocimiento facial no está " +
                        "configurado correctamente.");
                }

                bool etiquetaCorrecta = resultado.Etiqueta == 1;

                bool distanciaAceptable =
                    double.IsFinite(resultado.Distancia) &&
                    resultado.Distancia <= umbral;

                return etiquetaCorrecta && distanciaAceptable;
            }
            catch (FormatException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
            catch (CryptographicException)
            {
                return false;
            }
            finally
            {
                if (imagenBytes != null)
                    CryptographicOperations.ZeroMemory(imagenBytes);

                if (modeloBytes != null)
                    CryptographicOperations.ZeroMemory(modeloBytes);
            }
        }
    }
}
