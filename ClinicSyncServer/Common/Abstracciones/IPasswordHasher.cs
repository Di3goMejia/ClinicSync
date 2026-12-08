using System.Security.Cryptography;

namespace ClinicSyncServer.Common.Abstracciones
{
    public interface IPasswordHasher
    {
        string HashFicticio { get; }

        string Hash(string clave);
        bool Comparar(string clave, string hashAlmacenado);
    }
}
