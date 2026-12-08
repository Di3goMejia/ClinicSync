using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;

namespace ClinicSyncDesktop.Validations;

/// <summary>
/// 
/// </summary>
public static class ReglasExtensiones
{
    /// <summary>
    /// The patron telefono e164
    /// </summary>
    private const string PatronTelefonoE164 = @"^\+[1-9]\d{6,14}$";
    /// <summary>
    /// The patron telefono local
    /// </summary>
    private const string PatronTelefonoLocal = @"^[23789]\d{7}$";
    /// <summary>
    /// The municipios por departamento
    /// </summary>
    private static readonly int[] MunicipiosPorDepartamento =
    [
        0, 8, 10, 21, 23, 12, 16, 19, 28, 6, 17,
        4, 19, 28, 16, 23, 28, 9, 11
    ];

    /// <summary>
    /// Normalizars the identidad.
    /// </summary>
    /// <param name="identidad">The identidad.</param>
    /// <returns></returns>
    public static string NormalizarIdentidad(string? identidad) =>
        string.IsNullOrWhiteSpace(identidad)
            ? string.Empty
            : Regex.Replace(identidad.Trim(), @"[ \-]", "");

    /// <summary>
    /// Eses the identidad hondurena valida.
    /// </summary>
    /// <param name="digitos">The digitos.</param>
    /// <returns></returns>
    public static bool EsIdentidadHondurenaValida(string? digitos)
    {
        if (string.IsNullOrWhiteSpace(digitos) ||
            digitos.Length != 13 ||
            !digitos.All(char.IsDigit) ||
            digitos.Distinct().Count() == 1)
        {
            return false;
        }

        int departamento = int.Parse(digitos[..2]);
        int municipio = int.Parse(digitos[2..4]);
        int anio = int.Parse(digitos[4..8]);
        int correlativo = int.Parse(digitos[8..13]);

        return departamento is >= 1 and <= 18
            && municipio >= 1 && municipio <= MunicipiosPorDepartamento[departamento]
            && anio >= 1900 && anio <= DateTime.Today.Year
            && correlativo >= 1;
    }

    /// <summary>
    /// Normalizars the telefono.
    /// </summary>
    /// <param name="telefono">The telefono.</param>
    /// <returns></returns>
    public static string NormalizarTelefono(string? telefono)
    {
        if (string.IsNullOrWhiteSpace(telefono))
            return string.Empty;

        return Regex.Replace(telefono.Trim(), @"[\s\-()]", "");
    }

    /// <summary>
    /// Eses the telefono valido.
    /// </summary>
    /// <param name="telefono">The telefono.</param>
    /// <returns></returns>
    public static bool EsTelefonoValido(string? telefono)
    {
        var normalizado = NormalizarTelefono(telefono);
        return Regex.IsMatch(normalizado, PatronTelefonoE164) ||
            Regex.IsMatch(normalizado, PatronTelefonoLocal);
    }

    /// <summary>
    /// Eses the password segura.
    /// </summary>
    /// <param name="password">The password.</param>
    /// <returns></returns>
    public static bool EsPasswordSegura(string password) =>
        password.Length >= 8 &&
        password.Any(char.IsUpper) &&
        password.Any(char.IsLower) &&
        password.Any(char.IsDigit) &&
        password.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c));

    /// <summary>
    /// Identidads the hondurena.
    /// </summary>
    /// <param name="campo">The campo.</param>
    /// <param name="mensaje">The mensaje.</param>
    /// <returns></returns>
    public static ReglaCampo<string?> IdentidadHondurena(
        this ReglaCampo<string?> campo,
        string mensaje)
    {
        if (string.IsNullOrWhiteSpace(campo.Valor))
            return campo;

        var valor = campo.Valor.Trim();
        var digitos = NormalizarIdentidad(valor);
        if (!Regex.IsMatch(valor, @"^[\d \-]+$") || !EsIdentidadHondurenaValida(digitos))
            campo.AgregarError(mensaje);

        return campo;
    }
    /// <summary>
    /// Correoes the valido.
    /// </summary>
    /// <param name="campo">The campo.</param>
    /// <param name="mensaje">The mensaje.</param>
    /// <returns></returns>
    public static ReglaCampo<string?> CorreoValido(
        this ReglaCampo<string?> campo,
        string mensaje)
    {
        if (!string.IsNullOrWhiteSpace(campo.Valor) &&
            !System.Net.Mail.MailAddress.TryCreate(campo.Valor.Trim(), out _))
            campo.AgregarError(mensaje);

        return campo;
    }

    /// <summary>
    /// Codigoes the numerico.
    /// </summary>
    /// <param name="campo">The campo.</param>
    /// <param name="longitud">The longitud.</param>
    /// <param name="mensaje">The mensaje.</param>
    /// <returns></returns>
    public static ReglaCampo<string?> CodigoNumerico(
        this ReglaCampo<string?> campo,
        int longitud,
        string mensaje)
    {
        if (!string.IsNullOrWhiteSpace(campo.Valor) &&
            (campo.Valor.Length != longitud || !campo.Valor.All(char.IsDigit)))
            campo.AgregarError(mensaje);
        return campo;
    }

    /// <summary>
    /// Complejidads the password.
    /// </summary>
    /// <param name="campo">The campo.</param>
    /// <param name="mensaje">The mensaje.</param>
    /// <returns></returns>
    public static ReglaCampo<string?> ComplejidadPassword(
        this ReglaCampo<string?> campo,
        string mensaje)
    {
        if (!string.IsNullOrWhiteSpace(campo.Valor) && !EsPasswordSegura(campo.Valor))
            campo.AgregarError(mensaje);
        return campo;
    }

    /// <summary>
    /// Iguals a.
    /// </summary>
    /// <param name="campo">The campo.</param>
    /// <param name="esperado">The esperado.</param>
    /// <param name="mensaje">The mensaje.</param>
    /// <returns></returns>
    public static ReglaCampo<string?> IgualA(
        this ReglaCampo<string?> campo,
        string esperado,
        string mensaje)
    {
        if (campo.Valor != esperado)
            campo.AgregarError(mensaje);
        return campo;
    }

    /// <summary>
    /// Valors the no negativo.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="campo">The campo.</param>
    /// <param name="mensaje">The mensaje.</param>
    /// <returns></returns>
    public static ReglaCampo<T> ValorNoNegativo<T>(
        this ReglaCampo<T> campo,
        string mensaje) where T : INumber<T>
    {
        if (campo.Valor < T.Zero)
            campo.AgregarError(mensaje);

        return campo;
    }

    /// <summary>
    /// Noes the futuro.
    /// </summary>
    /// <param name="campo">The campo.</param>
    /// <param name="mensaje">The mensaje.</param>
    /// <returns></returns>
    public static ReglaCampo<DateTime> NoFuturo(
        this ReglaCampo<DateTime> campo,
        string mensaje)
    {
        if (campo.Valor > DateTime.Now)
            campo.AgregarError(mensaje);

        return campo;
    }

    /// <summary>
    /// Seleccionadoes the specified mensaje.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="campo">The campo.</param>
    /// <param name="mensaje">The mensaje.</param>
    /// <returns></returns>
    public static ReglaCampo<T?> Seleccionado<T>(
        this ReglaCampo<T?> campo,
        string mensaje) where T : class
    {
        if (campo.Valor is null)
            campo.AgregarError(mensaje);

        return campo;
    }

    /// <summary>
    /// Requeridoes the specified mensaje.
    /// </summary>
    /// <param name="campo">The campo.</param>
    /// <param name="mensaje">The mensaje.</param>
    /// <returns></returns>
    public static ReglaCampo<string?> Requerido(
        this ReglaCampo<string?> campo,
        string mensaje)
    {
        if (string.IsNullOrWhiteSpace(campo.Valor))
            campo.AgregarError(mensaje);

        return campo;
    }


    /// <summary>
    /// Longituds the minima.
    /// </summary>
    /// <param name="campo">The campo.</param>
    /// <param name="minimo">The minimo.</param>
    /// <param name="mensaje">The mensaje.</param>
    /// <returns></returns>
    public static ReglaCampo<string?> LongitudMinima(
        this ReglaCampo<string?> campo,
        int minimo,
        string mensaje)
    {
        if (!string.IsNullOrWhiteSpace(campo.Valor) && campo.Valor.Trim().Length < minimo)
            campo.AgregarError(mensaje);

        return campo;
    }

    /// <summary>
    /// Longituds the maxima.
    /// </summary>
    /// <param name="campo">The campo.</param>
    /// <param name="maximo">The maximo.</param>
    /// <param name="mensaje">The mensaje.</param>
    /// <returns></returns>
    public static ReglaCampo<string?> LongitudMaxima(
        this ReglaCampo<string?> campo,
        int maximo,
        string mensaje)
    {
        if (!string.IsNullOrWhiteSpace(campo.Valor) && campo.Valor.Trim().Length > maximo)
            campo.AgregarError(mensaje);

        return campo;
    }

    /// <summary>
    /// Valors the positivo.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="campo">The campo.</param>
    /// <param name="mensaje">The mensaje.</param>
    /// <returns></returns>
    public static ReglaCampo<T> ValorPositivo<T>(
        this ReglaCampo<T> campo,
        string mensaje) where T : INumber<T>
    {
        if (campo.Valor <= T.Zero)
            campo.AgregarError(mensaje);

        return campo;
    }

    /// <summary>
    /// Valors the maximo.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="campo">The campo.</param>
    /// <param name="maximo">The maximo.</param>
    /// <param name="mensaje">The mensaje.</param>
    /// <returns></returns>
    public static ReglaCampo<T> ValorMaximo<T>(
        this ReglaCampo<T> campo,
        T maximo,
        string mensaje) where T : INumber<T>
    {
        if (campo.Valor > maximo)
            campo.AgregarError(mensaje);

        return campo;
    }

    /// <summary>
    /// Maximoes the decimales.
    /// </summary>
    /// <param name="campo">The campo.</param>
    /// <param name="maxDecimales">The maximum decimales.</param>
    /// <param name="mensaje">The mensaje.</param>
    /// <returns></returns>
    public static ReglaCampo<decimal> MaximoDecimales(
        this ReglaCampo<decimal> campo,
        int maxDecimales,
        string mensaje)
    {
        if (decimal.Round(campo.Valor, maxDecimales) != campo.Valor)
            campo.AgregarError(mensaje);

        return campo;
    }

    /// <summary>
    /// Nombres the tratamiento valido.
    /// </summary>
    /// <param name="campo">The campo.</param>
    /// <param name="mensaje">The mensaje.</param>
    /// <returns></returns>
    public static ReglaCampo<string?> NombreTratamientoValido(
    this ReglaCampo<string?> campo,
    string mensaje)
    {
        if (string.IsNullOrWhiteSpace(campo.Valor))
            return campo;

        string nombre = campo.Valor.Trim();

        if (!nombre.Any(char.IsLetter))
        {
            campo.AgregarError(mensaje);
            return campo;
        }

        bool contienePalabraRepetida = nombre
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Any(palabra =>
                palabra.Length >= 2 &&
                palabra.All(c => char.ToUpperInvariant(c) ==
                                 char.ToUpperInvariant(palabra[0])));

        if (contienePalabraRepetida)
            campo.AgregarError(mensaje);

        return campo;
    }


    /// <summary>
    /// Nombres the material valido.
    /// </summary>
    /// <param name="campo">The campo.</param>
    /// <param name="mensaje">The mensaje.</param>
    /// <returns></returns>
    public static ReglaCampo<string?> NombreMaterialValido(
        this ReglaCampo<string?> campo,
        string mensaje)
    {
        if (string.IsNullOrWhiteSpace(campo.Valor))
            return campo;

        string nombre = campo.Valor.Trim();

        if (!nombre.Any(char.IsLetter))
        {
            campo.AgregarError(mensaje);
            return campo;
        }

        bool contienePalabrasRepetidas = nombre
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Any(palabra =>
                palabra.Length >= 2 &&
                palabra.All(c => char.ToUpperInvariant(c) ==
                                 char.ToUpperInvariant(palabra[0])));

        if (contienePalabrasRepetidas)
            campo.AgregarError(mensaje);

        return campo;
    }


    /// <summary>
    /// Decimals the valido.
    /// </summary>
    /// <param name="campo">The campo.</param>
    /// <param name="valor">The valor.</param>
    /// <param name="mensaje">The mensaje.</param>
    /// <returns></returns>
    public static ReglaCampo<string?> DecimalValido(
        this ReglaCampo<string?> campo,
        out decimal valor,
        string mensaje = "El valor ingresado no es un número decimal válido.")
    {
        valor = 0m;

        if (string.IsNullOrWhiteSpace(campo.Valor))
            return campo;

        string normalizado = campo.Valor.Replace(',', '.');

        if (!decimal.TryParse(
            normalizado,
            NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out valor))
        {
            campo.AgregarError(mensaje);
        }

        return campo;
    }
}