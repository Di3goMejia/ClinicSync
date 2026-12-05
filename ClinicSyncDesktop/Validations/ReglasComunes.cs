using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;

namespace ClinicSyncDesktop.Validations;

public static class ReglasExtensiones
{
    private const string PatronTelefonoE164 = @"^\+[1-9]\d{6,14}$";
    private const string PatronTelefonoLocal = @"^[23789]\d{7}$";
    // Municipios por departamento (01 a 18), según INE Honduras.
    private static readonly int[] MunicipiosPorDepartamento =
    [
        0, 8, 10, 21, 23, 12, 16, 19, 28, 6, 17,
        4, 19, 28, 16, 23, 28, 9, 11
    ];

    public static string NormalizarIdentidad(string? identidad) =>
        string.IsNullOrWhiteSpace(identidad)
            ? string.Empty
            : Regex.Replace(identidad.Trim(), @"[ \-]", "");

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

    public static string NormalizarTelefono(string? telefono)
    {
        if (string.IsNullOrWhiteSpace(telefono))
            return string.Empty;

        return Regex.Replace(telefono.Trim(), @"[\s\-()]", "");
    }

    public static bool EsTelefonoValido(string? telefono)
    {
        var normalizado = NormalizarTelefono(telefono);
        return Regex.IsMatch(normalizado, PatronTelefonoE164) ||
            Regex.IsMatch(normalizado, PatronTelefonoLocal);
    }

    public static bool EsPasswordSegura(string password) =>
        password.Length >= 8 &&
        password.Any(char.IsUpper) &&
        password.Any(char.IsLower) &&
        password.Any(char.IsDigit) &&
        password.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c));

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
    public static ReglaCampo<string?> CorreoValido(
        this ReglaCampo<string?> campo,
        string mensaje)
    {
        if (!string.IsNullOrWhiteSpace(campo.Valor) &&
            !System.Net.Mail.MailAddress.TryCreate(campo.Valor.Trim(), out _))
            campo.AgregarError(mensaje);

        return campo;
    }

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

    public static ReglaCampo<string?> ComplejidadPassword(
        this ReglaCampo<string?> campo,
        string mensaje)
    {
        if (!string.IsNullOrWhiteSpace(campo.Valor) && !EsPasswordSegura(campo.Valor))
            campo.AgregarError(mensaje);
        return campo;
    }

    public static ReglaCampo<string?> IgualA(
        this ReglaCampo<string?> campo,
        string esperado,
        string mensaje)
    {
        if (campo.Valor != esperado)
            campo.AgregarError(mensaje);
        return campo;
    }

    public static ReglaCampo<T> ValorNoNegativo<T>(
        this ReglaCampo<T> campo,
        string mensaje) where T : INumber<T>
    {
        if (campo.Valor < T.Zero)
            campo.AgregarError(mensaje);

        return campo;
    }

    public static ReglaCampo<DateTime> NoFuturo(
        this ReglaCampo<DateTime> campo,
        string mensaje)
    {
        if (campo.Valor > DateTime.Now)
            campo.AgregarError(mensaje);

        return campo;
    }

    public static ReglaCampo<T?> Seleccionado<T>(
        this ReglaCampo<T?> campo,
        string mensaje) where T : class
    {
        if (campo.Valor is null)
            campo.AgregarError(mensaje);

        return campo;
    }

    public static ReglaCampo<string?> Requerido(
        this ReglaCampo<string?> campo,
        string mensaje)
    {
        if (string.IsNullOrWhiteSpace(campo.Valor))
            campo.AgregarError(mensaje);

        return campo;
    }


    public static ReglaCampo<string?> LongitudMinima(
        this ReglaCampo<string?> campo,
        int minimo,
        string mensaje)
    {
        if (!string.IsNullOrWhiteSpace(campo.Valor) && campo.Valor.Trim().Length < minimo)
            campo.AgregarError(mensaje);

        return campo;
    }

    public static ReglaCampo<string?> LongitudMaxima(
        this ReglaCampo<string?> campo,
        int maximo,
        string mensaje)
    {
        if (!string.IsNullOrWhiteSpace(campo.Valor) && campo.Valor.Trim().Length > maximo)
            campo.AgregarError(mensaje);

        return campo;
    }

    public static ReglaCampo<T> ValorPositivo<T>(
        this ReglaCampo<T> campo,
        string mensaje) where T : INumber<T>
    {
        if (campo.Valor <= T.Zero)
            campo.AgregarError(mensaje);

        return campo;
    }

    public static ReglaCampo<T> ValorMaximo<T>(
        this ReglaCampo<T> campo,
        T maximo,
        string mensaje) where T : INumber<T>
    {
        if (campo.Valor > maximo)
            campo.AgregarError(mensaje);

        return campo;
    }

    public static ReglaCampo<decimal> MaximoDecimales(
        this ReglaCampo<decimal> campo,
        int maxDecimales,
        string mensaje)
    {
        if (decimal.Round(campo.Valor, maxDecimales) != campo.Valor)
            campo.AgregarError(mensaje);

        return campo;
    }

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