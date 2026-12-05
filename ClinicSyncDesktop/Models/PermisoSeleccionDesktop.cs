namespace ClinicSyncDesktop.Models;

public sealed class PermisoFilaDesktop(
    string codigo,
    string modulo,
    string nombre,
    bool seleccionado = false,
    bool puedeEditar = true,
    IReadOnlyList<string>? requiere = null)
{
    public string Codigo { get; } = codigo;
    public string Modulo { get; } = modulo;
    public string Nombre { get; } = nombre;
    public bool Seleccionado { get; set; } = seleccionado;
    public bool PuedeEditar { get; } = puedeEditar;
    public IReadOnlyList<string> Requiere { get; } = requiere ?? [];
}

public sealed class PermisoGrupoDesktop
{
    public PermisoGrupoDesktop(string nombre, IEnumerable<PermisoFilaDesktop> permisos, bool puedeEditar = true)
    {
        Nombre = nombre;
        Permisos = [.. permisos];
        PuedeEditar = puedeEditar;
        ActualizarEstado();
    }

    public string Nombre { get; }
    public IReadOnlyList<PermisoFilaDesktop> Permisos { get; }
    public bool PuedeEditar { get; }
    public bool EstaExpandido { get; set; } = true;
    public bool? TodosSeleccionados { get; private set; }

    public void ActualizarEstado()
    {
        TodosSeleccionados = Permisos.Count > 0 && Permisos.All(p => p.Seleccionado)
            ? true
            : Permisos.Any(p => p.Seleccionado) ? null : false;
    }

    public static void AplicarDependencias(IEnumerable<PermisoFilaDesktop> todos, PermisoFilaDesktop modificado)
    {
        var lista = todos as IList<PermisoFilaDesktop> ?? todos.ToList();
        if (modificado.Seleccionado)
        {
            var requeridos = modificado.Requiere.ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var item in lista)
            {
                if (requeridos.Contains(item.Codigo))
                    item.Seleccionado = true;
            }

            return;
        }

        foreach (var item in lista)
        {
            if (item.Seleccionado && item.Requiere.Contains(modificado.Codigo, StringComparer.OrdinalIgnoreCase))
                item.Seleccionado = false;
        }
    }
}
