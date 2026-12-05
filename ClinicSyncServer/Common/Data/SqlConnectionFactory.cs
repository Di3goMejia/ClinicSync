using ClinicSyncServer.Common.Opciones;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace ClinicSyncServer.Common.Data
{
    public class SqlConnectionFactory(IOptions<OpcionesConexion> opciones)
    {
        private readonly string _cadena = CrearCadena(opciones.Value);
        public SqlConnection Crear() => new(_cadena);

        private static string CrearCadena(OpcionesConexion opciones)
        {
            if (string.IsNullOrWhiteSpace(opciones.Clinica))
                throw new InvalidOperationException(
                    "Falta ConnectionStrings:Clinica.");

            var builder = new SqlConnectionStringBuilder(opciones.Clinica)
            {
                ConnectTimeout = Math.Clamp(opciones.ConnectTimeoutSeconds, 5, 60)
            };

            if (!opciones.Clinica.Contains(
                    "Max Pool Size",
                    StringComparison.OrdinalIgnoreCase))
            {
                builder.MaxPoolSize = Math.Clamp(opciones.MaxPoolSize, 5, 50);
            }

            if (string.IsNullOrWhiteSpace(builder.ApplicationName))
                builder.ApplicationName = "ClinicSyncServer";

            return builder.ConnectionString;
        }
    }
}
