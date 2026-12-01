namespace Beneficiarios.Api.Exceptions;

public sealed class BusinessValidationException(IDictionary<string, string[]> errors) : Exception("Revisa los datos ingresados.")
{
    public IDictionary<string, string[]> Errors { get; } = errors;
}
