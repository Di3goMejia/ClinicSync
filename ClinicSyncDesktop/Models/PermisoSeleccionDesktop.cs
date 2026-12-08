namespace ClinicSyncDesktop.Models;

/// <summary>
/// 
/// </summary>
public sealed class PermisoFilaDesktop(
    string codigo,
    string modulo,
    string nombre,
    bool seleccionado = false,
    bool puedeEditar = true,
    IReadOnlyList<string>? requiere = null)
{
    /// <summary>
    /// Gets the codigo.
    /// </summary>
    /// <value>
    /// The codigo.
    /// </value>
    public string Codigo { get; } = codigo;
    /// <summary>
    /// Gets the modulo.
    /// </summary>
    /// <value>
    /// The modulo.
    /// </value>
    public string Modulo { get; } = modulo;
    /// <summary>
    /// Gets the nombre.
    /// </summary>
    /// <value>
    /// The nombre.
    /// </value>
    public string Nombre { get; } = nombre;
    /// <summary>
    /// Gets or sets a value indicating whether this <see cref="PermisoFilaDesktop" /> is seleccionado.
    /// </summary>
    /// <value>
    ///   <c>true</c> if seleccionado; otherwise, <c>false</c>.
    /// </value>
    public bool Seleccionado { get; set; } = seleccionado;
    /// <summary>
    /// Gets a value indicating whether [puede editar].
    /// </summary>
    /// <value>
    ///   <c>true</c> if [puede editar]; otherwise, <c>false</c>.
    /// </value>
    public bool PuedeEditar { get; } = puedeEditar;
    /// <summary>
    /// Gets the requiere.
    /// </summary>
    /// <value>
    /// The requiere.
    /// </value>
    public IReadOnlyList<string> Requiere { get; } = requiere ?? [];
}

/// <summary>
/// 
/// </summary>
public sealed class PermisoGrupoDesktop
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PermisoGrupoDesktop" /> class.
    /// </summary>
    /// <param name="nombre">The nombre.</param>
    /// <param name="permisos">The permisos.</param>
    /// <param name="puedeEditar">if set to <c>true</c> [puede editar].</param>
    public PermisoGrupoDesktop(string nombre, IEnumerable<PermisoFilaDesktop> permisos, bool puedeEditar = true)
    {
        Nombre = nombre;
        Permisos = [.. permisos];
        PuedeEditar = puedeEditar;
        ActualizarEstado();
    }

    /// <summary>
    /// Gets the nombre.
    /// </summary>
    /// <value>
    /// The nombre.
    /// </value>
    public string Nombre { get; }
    /// <summary>
    /// Gets the permisos.
    /// </summary>
    /// <value>
    /// The permisos.
    /// </value>
    public IReadOnlyList<PermisoFilaDesktop> Permisos { get; }
    /// <summary>
    /// Gets a value indicating whether [puede editar].
    /// </summary>
    /// <value>
    ///   <c>true</c> if [puede editar]; otherwise, <c>false</c>.
    /// </value>
    public bool PuedeEditar { get; }
    /// <summary>
    /// Gets or sets a value indicating whether [esta expandido].
    /// </summary>
    /// <value>
    ///   <c>true</c> if [esta expandido]; otherwise, <c>false</c>.
    /// </value>
    public bool EstaExpandido { get; set; } = true;
    /// <summary>
    /// Gets the todos seleccionados.
    /// </summary>
    /// <value>
    /// The todos seleccionados.
    /// </value>
    public bool? TodosSeleccionados { get; private set; }

    /// <summary>
    /// Actualizars the estado.
    /// </summary>
    public void ActualizarEstado()
    {
        TodosSeleccionados = Permisos.Count > 0 && Permisos.All(p => p.Seleccionado)
            ? true
            : Permisos.Any(p => p.Seleccionado) ? null : false;
    }

    /// <summary>
    /// Aplicars the dependencias.
    /// </summary>
    /// <param name="todos">The todos.</param>
    /// <param name="modificado">The modificado.</param>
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
