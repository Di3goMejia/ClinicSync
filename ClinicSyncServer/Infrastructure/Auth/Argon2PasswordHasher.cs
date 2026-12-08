using ClinicSyncServer.Common.Abstracciones;
using Konscious.Security.Cryptography;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace ClinicSyncServer.Infrastructure.Auth
{
    public class Argon2PasswordHasher : IPasswordHasher
    {
        public string HashFicticio { get; }

        public Argon2PasswordHasher()
        {
            HashFicticio = Hash(Guid.NewGuid().ToString());
        }

        // https://www.rfc-editor.org/info/rfc9106/#section-4-5
        private const int MemoriaKb = 65_536; 
        private const int Iteraciones = 3; 
        private const int Paralelismo = 4; 
        private const int TamanoSalt = 16; 
        private const int TamanoHash = 32; 

        public string Hash(string clave)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(TamanoSalt);
            byte[] hash = Calcular(clave, salt, TamanoHash);

            var saltBase64 = Convert.ToBase64String(salt).TrimEnd("=");
            var hashBase64 = Convert.ToBase64String(hash).TrimEnd("=");

            return $"{saltBase64}.{hashBase64}";
        }

        public bool Comparar(string clave, string hashAlmacenado)
        {
            if (string.IsNullOrWhiteSpace(hashAlmacenado))
                return false;

            int separador = hashAlmacenado.IndexOf('.');
            if (separador <= 0 || separador == hashAlmacenado.Length - 1)
                return false;

            string parteSalt = hashAlmacenado[..separador];
            string parteHash = hashAlmacenado[(separador + 1)..];

            try
            {
                static byte[] DecodificarBase64SinPadding(string valor)
                {
                    int padding = (4 - valor.Length % 4) % 4;
                    return Convert.FromBase64String(valor + new string('=', padding));
                }

                byte[] salt = DecodificarBase64SinPadding(parteSalt);
                byte[] hashVerificar = DecodificarBase64SinPadding(parteHash);

                byte[] hashCalculado = Calcular(clave, salt, hashVerificar.Length);

                return CryptographicOperations.FixedTimeEquals(
                    hashCalculado,
                    hashVerificar);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static byte[] Calcular(string clave, byte[] salt, int longitud)
        {
            using var argon = new Argon2id(Encoding.UTF8.GetBytes(clave))
            {
                MemorySize = MemoriaKb,
                Iterations = Iteraciones,
                DegreeOfParallelism = Paralelismo,
                Salt = salt
            };

            return argon.GetBytes(longitud);
        }
    }
}
