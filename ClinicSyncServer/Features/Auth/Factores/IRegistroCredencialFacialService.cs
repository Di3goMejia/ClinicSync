namespace ClinicSyncServer.Features.Auth.Factores
{
    public interface IRegistroCredencialFacialService
    {
        Task RegistrarAsync(
            int idUsuario, 
            IList<string> muestras,
            CancellationToken ct = default);    
    }
}
