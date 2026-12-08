using ClinicSyncServer.Features.Permisos.Projections;

namespace ClinicSyncServer.Common.Abstracciones
{
    public record RefreshTokenGenerado(string Token, byte[] Hash);

    public interface ITokenService
    {
        string GenerarAccesoJwt(int idUsuario, Guid idSesion, PermisosUsuario perfil);
        string GenerarDesafio2fa(int idUsuario);
        int? LeerDesafio2fa(string token);
        RefreshTokenGenerado GenerarRefreshToken();
        byte[]? HashRefreshToken(string token);
    }
}
