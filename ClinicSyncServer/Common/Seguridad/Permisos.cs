
namespace ClinicSyncServer.Common.Seguridad
{
    public static class Permisos
    {
        public const string InventarioCrear = "INVENTARIO_CREAR";
        public const string InventarioLeer = "INVENTARIO_LEER";
        public const string InventarioModificar = "INVENTARIO_MODIFICAR";
        public const string InventarioEstado = "INVENTARIO_ESTADO";
        public const string InventarioConsultarMovimientos = "INVENTARIO_CONSULTAR_MOVIMIENTOS";
        public const string InventarioRegistrarMovimientos = "INVENTARIO_REGISTRAR_MOVIMIENTOS";

        public const string UsuariosCrear = "USUARIOS_CREAR";
        public const string UsuariosLeer = "USUARIOS_LEER";
        public const string UsuariosModificar = "USUARIOS_MODIFICAR";
        public const string UsuariosEstado = "USUARIOS_ESTADO";
        public const string UsuariosRestablecerClave = "USUARIOS_RESTABLECER_CLAVE";
        public const string UsuariosCerrarSesiones = "USUARIOS_CERRAR_SESIONES";

        public const string RolesCrear = "ROLES_CREAR";
        public const string RolesLeer = "ROLES_LEER";
        public const string RolesModificar = "ROLES_MODIFICAR";
        public const string RolesEstado = "ROLES_ESTADO";
        public const string RolesModificarPermisos = "ROLES_MODIFICAR_PERMISOS";

        public const string PacientesCrear = "PACIENTES_CREAR";
        public const string PacientesLeer = "PACIENTES_LEER";
        public const string PacientesModificar = "PACIENTES_MODIFICAR";
        public const string PacientesEstado = "PACIENTES_ESTADO";

        public const string ExpedientesLeer = "EXPEDIENTES_LEER";
        public const string ExpedientesModificar = "EXPEDIENTES_MODIFICAR";
        public const string ExpedientesVisitasCrear = "EXPEDIENTES_VISITAS_CREAR";
        public const string ExpedientesVisitasModificar = "EXPEDIENTES_VISITAS_MODIFICAR";
        public const string ExpedientesTratamientosModificar = "EXPEDIENTES_TRATAMIENTOS_MODIFICAR";

        public const string ArchivosLeer = "ARCHIVOS_LEER";
        public const string ArchivosSubir = "ARCHIVOS_SUBIR";
        public const string ArchivosDesactivar = "ARCHIVOS_DESACTIVAR";

        public const string TratamientosCrear = "TRATAMIENTOS_CREAR";
        public const string TratamientosLeer = "TRATAMIENTOS_LEER";
        public const string TratamientosModificar = "TRATAMIENTOS_MODIFICAR";
        public const string TratamientosEstado = "TRATAMIENTOS_ESTADO";

        public const string IngresosCrear = "INGRESOS_CREAR";
        public const string IngresosLeer = "INGRESOS_LEER";
        public const string IngresosModificar = "INGRESOS_MODIFICAR";

        public const string EgresosCrear = "EGRESOS_CREAR";
        public const string EgresosLeer = "EGRESOS_LEER";
        public const string EgresosModificar = "EGRESOS_MODIFICAR";

        public const string AgendaCrear = "AGENDA_CREAR";
        public const string AgendaLeer = "AGENDA_LEER";
        public const string AgendaModificar = "AGENDA_MODIFICAR";

        public const string BitacoraLeer = "BITACORA_LEER";

        public static readonly IReadOnlyList<string> Todos =
        [
            InventarioCrear,
            InventarioLeer,
            InventarioModificar,
            InventarioEstado,
            InventarioConsultarMovimientos,
            InventarioRegistrarMovimientos,

            UsuariosCrear,
            UsuariosLeer,
            UsuariosModificar,
            UsuariosEstado,
            UsuariosRestablecerClave,
            UsuariosCerrarSesiones,

            RolesCrear,
            RolesLeer,
            RolesModificar,
            RolesEstado,
            RolesModificarPermisos,

            PacientesCrear,
            PacientesLeer,
            PacientesModificar,
            PacientesEstado,

            ExpedientesLeer,
            ExpedientesModificar,
            ExpedientesVisitasCrear,
            ExpedientesVisitasModificar,
            ExpedientesTratamientosModificar,

            ArchivosLeer,
            ArchivosSubir,
            ArchivosDesactivar,

            TratamientosCrear,
            TratamientosLeer,
            TratamientosModificar,
            TratamientosEstado,

            IngresosCrear,
            IngresosLeer,
            IngresosModificar,

            EgresosCrear,
            EgresosLeer,
            EgresosModificar,

            AgendaCrear,
            AgendaLeer,
            AgendaModificar,

            BitacoraLeer
        ];

        public static readonly IReadOnlyDictionary<string, string[]> Dependencias =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                [InventarioCrear] = [InventarioLeer],
                [InventarioModificar] = [InventarioLeer],
                [InventarioEstado] = [InventarioLeer],
                [InventarioConsultarMovimientos] = [InventarioLeer],
                [InventarioRegistrarMovimientos] = [InventarioLeer, InventarioConsultarMovimientos],

                [UsuariosCrear] = [UsuariosLeer, RolesLeer],
                [UsuariosModificar] = [UsuariosLeer, RolesLeer],
                [UsuariosEstado] = [UsuariosLeer],
                [UsuariosRestablecerClave] = [UsuariosLeer],
                [UsuariosCerrarSesiones] = [UsuariosLeer],

                [RolesCrear] = [RolesLeer],
                [RolesModificar] = [RolesLeer],
                [RolesEstado] = [RolesLeer],
                [RolesModificarPermisos] = [RolesLeer, RolesModificar],

                [PacientesCrear] = [PacientesLeer],
                [PacientesModificar] = [PacientesLeer],
                [PacientesEstado] = [PacientesLeer],

                [ExpedientesLeer] = [PacientesLeer],
                [ExpedientesModificar] = [ExpedientesLeer],
                [ExpedientesVisitasCrear] = [ExpedientesLeer, TratamientosLeer],
                [ExpedientesVisitasModificar] = [ExpedientesLeer, TratamientosLeer],
                [ExpedientesTratamientosModificar] = [ExpedientesLeer, TratamientosLeer],
                [ArchivosLeer] = [ExpedientesLeer],
                [ArchivosSubir] = [ExpedientesLeer, ArchivosLeer],
                [ArchivosDesactivar] = [ExpedientesLeer, ArchivosLeer],

                [TratamientosCrear] = [TratamientosLeer],
                [TratamientosModificar] = [TratamientosLeer],
                [TratamientosEstado] = [TratamientosLeer],

                [IngresosCrear] = [IngresosLeer, PacientesLeer, TratamientosLeer],
                [IngresosModificar] = [IngresosLeer],

                [EgresosCrear] = [EgresosLeer, InventarioLeer],
                [EgresosModificar] = [EgresosLeer],

                [AgendaCrear] = [AgendaLeer, PacientesLeer],
                [AgendaModificar] = [AgendaLeer]
            };

        public static IReadOnlyList<string> ObtenerDependencias(string codigo)
        {
            var resultado = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var pendientes = new Queue<string>();
            pendientes.Enqueue(codigo);

            while (pendientes.Count > 0)
            {
                var actual = pendientes.Dequeue();
                if (!Dependencias.TryGetValue(actual, out var requeridos))
                    continue;

                foreach (var req in requeridos)
                {
                    if (resultado.Add(req))
                        pendientes.Enqueue(req);
                }
            }

            return resultado.ToList();
        }
    } 

    public static class ClaimsPersonalizados
    {
        public const string Rol = "rol";
        public const string Permiso = "permiso";
        public const string Proposito = "proposito";
    }
}
