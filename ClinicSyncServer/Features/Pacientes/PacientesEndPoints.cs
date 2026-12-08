
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PermisosSeguridad = ClinicSyncServer.Common.Seguridad.Permisos;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace ClinicSyncServer.Features.Pacientes
{
    public sealed class RegistrarPacienteRequest
    {
        public string Identidad { get; set; } = "";
        public string Nombres { get; set; } = "";
        public string Apellidos { get; set; } = "";
        public DateTime FechaNacimiento { get; set; }
        public string Genero { get; set; } = "";
        public string Telefono { get; set; } = "";
    }

    public sealed class ModificarPacienteRequest
    {
        public string Identidad { get; set; } = "";
        public string Nombres { get; set; } = "";
        public string Apellidos { get; set; } = "";
        public DateTime FechaNacimiento { get; set; }
        public string Genero { get; set; } = "";
        public string Telefono { get; set; } = "";
    }

    public sealed class CambiarEstadoPacienteRequest
    {
        public bool Activo { get; set; }
    }

    public static class PacientesEndpoints
    {
        private static readonly int[] MunicipiosPorDepartamento =
        {
            0, 8, 10, 21, 23, 12, 16, 19, 28, 6, 17,
            4, 19, 28, 16, 23, 28, 9, 11
        };

        private static bool EsIdentidadHondurenaValida(string digitos)
        {
            if (!Regex.IsMatch(digitos, @"^[0-9]{13}$"))
                return false;

            int departamento = int.Parse(digitos.Substring(0, 2));
            int municipio = int.Parse(digitos.Substring(2, 2));
            int anio = int.Parse(digitos.Substring(4, 4));

            return departamento >= 1 && departamento <= 18 &&
                   municipio >= 1 && municipio <= MunicipiosPorDepartamento[departamento] &&
                   anio >= 1900 && anio <= DateTime.Today.Year;
        }

        private static bool TieneLetrasRepetidas(string valor)
        {
            string texto = Regex.Replace(
                valor.Normalize(NormalizationForm.FormD),
                @"\p{Mn}", string.Empty).ToUpperInvariant();

            string soloLetras = Regex.Replace(texto, @"[ '\-]", string.Empty);
            if (soloLetras.Length >= 2 &&
                soloLetras.All(c => c == soloLetras[0]))
                return true;

            return Regex.Split(texto, @"[ '\-]+")
                .Any(palabra => palabra.Length >= 3 &&
                               palabra.All(c => c == palabra[0]));
        }

        private static bool DatosValidos(
            string identidad,
            string nombres,
            string apellidos,
            DateTime fechaNacimiento,
            string genero,
            string telefono)
        {
            return Regex.IsMatch(
                    identidad ?? "",
                    @"^[0-9]{4}-[0-9]{4}-[0-9]{5}$")
                && ClinicSyncServer.Common.ValidacionIdentidad.SonDigitosValidos(
                    ClinicSyncServer.Common.ValidacionIdentidad.Normalizar(identidad))
                && !string.IsNullOrWhiteSpace(nombres)
                && nombres.Count(char.IsLetter) >= 2
                && nombres.Length <= 50
                && Regex.IsMatch(
                    nombres,
                    @"^[\p{L}]+(?:[ '\-][\p{L}]+)*$")
                && !TieneLetrasRepetidas(nombres)
                && !string.IsNullOrWhiteSpace(apellidos)
                && apellidos.Count(char.IsLetter) >= 2
                && apellidos.Length <= 50
                && Regex.IsMatch(
                    apellidos,
                    @"^[\p{L}]+(?:[ '\-][\p{L}]+)*$")
                && !TieneLetrasRepetidas(apellidos)
                && fechaNacimiento.Date >= new DateTime(1900, 1, 1)
                && fechaNacimiento.Date <= DateTime.Today
                && (genero == "M" || genero == "F")
                && Regex.IsMatch(
                    telefono ?? "",
                    @"^[23789][0-9]{3}-[0-9]{4}$");
        }

        public static void MapPacientesEndpoints(
            this WebApplication app)
        {
            var grupo = app
                .MapGroup("/api/pacientes")
                .RequireAuthorization();

            grupo.MapGet("/", async (
                IPacientesService service,
                CancellationToken ct) =>
            {
                var pacientes = await service.ListarAsync(ct);

                return Results.Ok(pacientes);
            })
            .RequireAuthorization(PermisosSeguridad.PacientesLeer);

            grupo.MapPost("/", async (
                [FromBody] RegistrarPacienteRequest p,
                IPacientesService service,
                CancellationToken ct) =>
            {
                if (!DatosValidos(
                    p.Identidad,
                    p.Nombres,
                    p.Apellidos,
                    p.FechaNacimiento,
                    p.Genero,
                    p.Telefono))
                {
                    return Results.BadRequest(new
                    {
                        Mensaje = "Datos del paciente no válidos."
                    });
                }

                try
                {
                    await service.InsertarAsync(p, ct);

                    return Results.StatusCode(201);
                }
                catch (SqlException ex)
                    when (ex.Number == 2601 ||
                          ex.Number == 2627)
                {
                    return Results.Conflict(new
                    {
                        Mensaje =
                            "Ya existe un paciente con esta identidad."
                    });
                }
            })
            .RequireAuthorization(PermisosSeguridad.PacientesCrear);

            grupo.MapPut("/{idPaciente:int}", async (
                int idPaciente,
                [FromBody] ModificarPacienteRequest p,
                IPacientesService service,
                CancellationToken ct) =>
            {
                if (idPaciente <= 0)
                {
                    return Results.BadRequest(new
                    {
                        Mensaje = "El ID del paciente no es válido."
                    });
                }

                if (!DatosValidos(
                    p.Identidad,
                    p.Nombres,
                    p.Apellidos,
                    p.FechaNacimiento,
                    p.Genero,
                    p.Telefono))
                {
                    return Results.BadRequest(new
                    {
                        Mensaje = "Datos del paciente no válidos."
                    });
                }

                try
                {
                    await service.ModificarAsync(
                        idPaciente, p, ct);

                    return Results.NoContent();
                }
                catch (SqlException ex)
                    when (ex.Number == 2601 ||
                          ex.Number == 2627)
                {
                    return Results.Conflict(new
                    {
                        Mensaje =
                            "Ya existe un paciente con esta identidad."
                    });
                }
                catch (SqlException ex)
                    when (ex.Number == 50006)
                {
                    return Results.Conflict(new
                    {
                        Mensaje =
                            "El paciente no existe o está inactivo."
                    });
                }
            })
            .RequireAuthorization(PermisosSeguridad.PacientesModificar);

            grupo.MapPatch("/{idPaciente:int}/estado",
                async (
                    int idPaciente,
                    [FromBody] CambiarEstadoPacienteRequest p,
                    IPacientesService service,
                    CancellationToken ct) =>
                {
                    try
                    {
                        await service.CambiarEstadoAsync(
                            idPaciente,
                            p.Activo,
                            ct);

                        return Results.NoContent();
                    }
                    catch (SqlException ex)
                        when (ex.Number == 50001)
                    {
                        return Results.NotFound(new
                        {
                            Mensaje = "El paciente no existe."
                        });
                }
            })
            .RequireAuthorization(PermisosSeguridad.PacientesEstado);
        }
    }
}
