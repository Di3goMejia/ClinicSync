namespace ClinicSyncDesktop.Validations;

/// <summary>
/// 
/// </summary>
/// <seealso cref="System.IEquatable&lt;ClinicSyncDesktop.Validations.EntradaNuevaContrasena&gt;" />
public record EntradaNuevaContrasena(string Nueva, string Confirmacion);

/// <summary>
/// 
/// </summary>
public sealed class ValidadorNuevaContrasena
{
    /// <summary>
    /// Validars the nueva.
    /// </summary>
    /// <param name="nueva">The nueva.</param>
    /// <returns></returns>
    public ResultadoValidacion ValidarNueva(string nueva)
    {
        var resultado = new ResultadoValidacion();
        resultado.Campo<string?>(nameof(EntradaNuevaContrasena.Nueva), nueva)
            .Requerido("La nueva contraseña es obligatoria.");
        if (!string.IsNullOrWhiteSpace(nueva))
        {
            if (!ReglasExtensiones.EsPasswordSegura(nueva))
                resultado.RegistrarError(nameof(EntradaNuevaContrasena.Nueva),
                    "La contraseña debe tener al menos 8 caracteres, una mayúscula, una minúscula, un número y un símbolo especial.");
        }
        return resultado;
    }

    /// <summary>
    /// Validars the confirmacion.
    /// </summary>
    /// <param name="entrada">The entrada.</param>
    /// <returns></returns>
    public ResultadoValidacion ValidarConfirmacion(EntradaNuevaContrasena entrada)
    {
        var resultado = new ResultadoValidacion();
        resultado.Campo<string?>(nameof(entrada.Confirmacion), entrada.Confirmacion)
            .Requerido("Debe confirmar la contraseña.")
            .IgualA(entrada.Nueva, "Las contraseñas no coinciden.");
        return resultado;
    }
}
