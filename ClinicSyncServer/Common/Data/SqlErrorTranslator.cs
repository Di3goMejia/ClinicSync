using ClinicSyncServer.Features;
using Microsoft.Data.SqlClient;

namespace ClinicSyncServer.Common.Data
{
    public static class SqlErrorTranslator
    {
        public static bool EsTraducible(SqlException ex) =>
            ex.Number is >= 50000 and < 60000 or 547 or 2601 or 2627;

        public static Exception Traducir(SqlException ex) => ex.Number switch
        {
            >= 50000 and < 60000 => new ReglaNegocioException(ex.Message, ex.Number),
            2601 or 2627         => new ConflictoException("El registro ya existe."),
            547                  => new ReglaNegocioException("La referencia indicada no existe.", ex.Number),
            _                    => ex
        };      
    }
}
