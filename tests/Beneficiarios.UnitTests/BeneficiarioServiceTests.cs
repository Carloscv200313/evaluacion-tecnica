using Beneficiarios.Api.DTOs;
using Beneficiarios.Api.Exceptions;
using Beneficiarios.Api.Interfaces;
using Beneficiarios.Api.Models;
using Beneficiarios.Api.Services;
using Xunit;

namespace Beneficiarios.UnitTests;

public sealed class BeneficiarioServiceTests
{
    private readonly BeneficiarioRepositoryFake repository = new();
    private readonly DocumentoRepositoryFake documentos = new();
    private BeneficiarioService Service => new(repository, documentos, new FixedTimeProvider());

    private static BeneficiarioRequest ValidRequest => new()
    {
        Nombres = "  Ana María  ",
        Apellidos = "  Pérez López  ",
        DocumentoIdentidadId = 1,
        NumeroDocumento = "00123456",
        FechaNacimiento = new DateOnly(1992, 2, 29),
        Sexo = "F"
    };

    [Fact]
    public async Task CrearNormalizaNombresYConservaDocumentoYFecha()
    {
        var result = await Service.CrearAsync(ValidRequest, CancellationToken.None);
        Assert.Equal("Ana María", result.Nombres);
        Assert.Equal("Pérez López", result.Apellidos);
        Assert.Equal("00123456", result.NumeroDocumento);
        Assert.Equal(new DateOnly(1992, 2, 29), result.FechaNacimiento);
        Assert.Equal(1, repository.Writes);
    }

    [Theory]
    [InlineData("Nombres", "")]
    [InlineData("Nombres", "   ")]
    [InlineData("Apellidos", "\t\n")]
    [InlineData("Apellidos", "")]
    [InlineData("NumeroDocumento", "")]
    [InlineData("NumeroDocumento", "        ")]
    [InlineData("Sexo", "")]
    [InlineData("Sexo", "m")]
    [InlineData("Sexo", "X")]
    public async Task RechazaCamposObligatoriosInvalidos(string field, string value)
    {
        var request = field switch
        {
            "Nombres" => ValidRequest with { Nombres = value },
            "Apellidos" => ValidRequest with { Apellidos = value },
            "NumeroDocumento" => ValidRequest with { NumeroDocumento = value },
            _ => ValidRequest with { Sexo = value }
        };
        var exception = await Assert.ThrowsAsync<BusinessValidationException>(() => Service.CrearAsync(request, CancellationToken.None));
        Assert.Contains(field, exception.Errors.Keys);
        Assert.Equal(0, repository.Writes);
    }

    [Theory]
    [InlineData("Nombres")]
    [InlineData("Apellidos")]
    [InlineData("NumeroDocumento")]
    public async Task RechazaLongitudesMaximasExcedidas(string field)
    {
        var request = field switch
        {
            "Nombres" => ValidRequest with { Nombres = new string('A', 101) },
            "Apellidos" => ValidRequest with { Apellidos = new string('A', 101) },
            _ => ValidRequest with { NumeroDocumento = new string('1', 21) }
        };
        var exception = await Assert.ThrowsAsync<BusinessValidationException>(() => Service.CrearAsync(request, CancellationToken.None));
        Assert.Contains(field, exception.Errors.Keys);
        Assert.Equal(0, repository.Writes);
    }

    [Theory]
    [InlineData("1234567")]
    [InlineData("123456789")]
    [InlineData("1234567A")]
    [InlineData("１２３４５６７８")]
    public async Task RechazaFormatoNumericoIncorrecto(string number)
    {
        var exception = await Assert.ThrowsAsync<BusinessValidationException>(() => Service.CrearAsync(
            ValidRequest with { NumeroDocumento = number }, CancellationToken.None));
        Assert.Contains("NumeroDocumento", exception.Errors.Keys);
        Assert.Equal(0, repository.Writes);
    }

    [Theory]
    [InlineData("AB-!01234")]
    [InlineData("ABCDEFGHI")]
    [InlineData(" A B C D ")]
    public async Task DocumentoNoNumericoNoImponePatronesAdicionales(string number)
    {
        documentos.Documento.Longitud = 9;
        documentos.Documento.SoloNumeros = false;
        var response = await Service.CrearAsync(ValidRequest with { NumeroDocumento = number }, CancellationToken.None);
        Assert.Equal(number, response.NumeroDocumento);
    }

    [Fact]
    public async Task CambioDeConfiguracionEnRepositorioCambiaValidacionSinCondicionalesPorNombre()
    {
        documentos.Documento.Nombre = "Tipo arbitrario";
        documentos.Documento.Pais = "País de prueba";
        documentos.Documento.Longitud = 3;
        documentos.Documento.SoloNumeros = false;
        await Service.CrearAsync(ValidRequest with { NumeroDocumento = "A-B" }, CancellationToken.None);
        documentos.Documento.Longitud = 4;
        await Assert.ThrowsAsync<BusinessValidationException>(() => Service.CrearAsync(
            ValidRequest with { NumeroDocumento = "A-B" }, CancellationToken.None));
        Assert.Equal(1, repository.Writes);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(999)]
    public async Task RechazaDocumentoInexistente(int id)
    {
        var exception = await Assert.ThrowsAsync<BusinessValidationException>(() => Service.CrearAsync(
            ValidRequest with { DocumentoIdentidadId = id }, CancellationToken.None));
        Assert.Contains("DocumentoIdentidadId", exception.Errors.Keys);
        Assert.Equal(0, repository.Writes);
    }

    [Fact]
    public async Task RechazaDocumentoInactivo()
    {
        documentos.Documento.Activo = false;
        await Assert.ThrowsAsync<BusinessValidationException>(() => Service.CrearAsync(ValidRequest, CancellationToken.None));
        Assert.Equal(0, repository.Writes);
    }

    [Fact]
    public async Task RechazaFechaFutura()
    {
        var exception = await Assert.ThrowsAsync<BusinessValidationException>(() => Service.CrearAsync(
            ValidRequest with { FechaNacimiento = new DateOnly(2026, 12, 2) }, CancellationToken.None));
        Assert.Contains("FechaNacimiento", exception.Errors.Keys);
    }

    [Fact]
    public async Task AceptaFechaActualSinConversionDeDia()
    {
        var response = await Service.CrearAsync(ValidRequest with { FechaNacimiento = new DateOnly(2026, 12, 1) }, CancellationToken.None);
        Assert.Equal(new DateOnly(2026, 12, 1), response.FechaNacimiento);
    }

    [Fact]
    public async Task RechazaFechaAusente()
    {
        var exception = await Assert.ThrowsAsync<BusinessValidationException>(() => Service.CrearAsync(
            ValidRequest with { FechaNacimiento = null }, CancellationToken.None));
        Assert.Contains("FechaNacimiento", exception.Errors.Keys);
    }

    [Fact]
    public async Task ActualizaSinCambiarElDocumentoPropio()
    {
        repository.Current = BeneficiarioRepositoryFake.FromRequest(ValidRequest);
        var response = await Service.ActualizarAsync(1, ValidRequest with { Nombres = "Ana" }, CancellationToken.None);
        Assert.Equal("00123456", response.NumeroDocumento);
        Assert.Equal("Ana", response.Nombres);
    }

    [Fact]
    public async Task ActualizacionTambienRechazaFormatoInvalido()
    {
        repository.Current = BeneficiarioRepositoryFake.FromRequest(ValidRequest);
        await Assert.ThrowsAsync<BusinessValidationException>(() => Service.ActualizarAsync(
            1, ValidRequest with { NumeroDocumento = "1234567A" }, CancellationToken.None));
        Assert.Equal(0, repository.Writes);
    }

    [Fact]
    public async Task OperacionesSobreBeneficiarioInexistenteLanzanNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => Service.ObtenerPorIdAsync(99, CancellationToken.None));
        await Assert.ThrowsAsync<NotFoundException>(() => Service.ActualizarAsync(99, ValidRequest, CancellationToken.None));
        await Assert.ThrowsAsync<NotFoundException>(() => Service.EliminarAsync(99, CancellationToken.None));
        Assert.Equal(0, repository.Writes);
    }

    [Fact]
    public async Task PropagaCancellationTokenAlRepositorio()
    {
        using var source = new CancellationTokenSource();
        await Service.CrearAsync(ValidRequest, source.Token);
        Assert.Equal(source.Token, repository.LastToken);
        Assert.Equal(source.Token, documentos.LastToken);
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 12, 1, 18, 0, 0, TimeSpan.Zero);
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.CreateCustomTimeZone("Test-Lima", TimeSpan.FromHours(-5), "Test-Lima", "Test-Lima");
    }

    private sealed class DocumentoRepositoryFake : IDocumentoIdentidadRepository
    {
        public DocumentoIdentidad Documento { get; } = new()
        {
            Id = 1, Nombre = "Tipo configurable", Abreviatura = "TEST", Pais = "Prueba", Longitud = 8, SoloNumeros = true, Activo = true
        };
        public CancellationToken LastToken { get; private set; }
        public Task<IEnumerable<DocumentoIdentidad>> ListarActivosAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IEnumerable<DocumentoIdentidad>>(Documento.Activo ? [Documento] : []);
        public Task<DocumentoIdentidad?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
        {
            LastToken = cancellationToken;
            return Task.FromResult(id == Documento.Id ? Documento : null);
        }
    }

    private sealed class BeneficiarioRepositoryFake : IBeneficiarioRepository
    {
        public Beneficiario? Current { get; set; }
        public int Writes { get; private set; }
        public CancellationToken LastToken { get; private set; }

        public Task<IEnumerable<Beneficiario>> ListarAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IEnumerable<Beneficiario>>(Current is null ? [] : [Current]);
        public Task<Beneficiario?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken) => Task.FromResult(Current);
        public Task<Beneficiario> CrearAsync(BeneficiarioRequest request, CancellationToken cancellationToken)
        {
            LastToken = cancellationToken;
            Writes++;
            Current = FromRequest(request);
            return Task.FromResult(Current);
        }
        public Task<Beneficiario?> ActualizarAsync(int id, BeneficiarioRequest request, CancellationToken cancellationToken)
        {
            Writes++;
            Current = FromRequest(request);
            return Task.FromResult<Beneficiario?>(Current);
        }
        public Task<bool> EliminarAsync(int id, CancellationToken cancellationToken) => Task.FromResult(Current is not null);
        public static Beneficiario FromRequest(BeneficiarioRequest request) => new()
        {
            Id = 1, Nombres = request.Nombres, Apellidos = request.Apellidos, DocumentoIdentidadId = request.DocumentoIdentidadId,
            NumeroDocumento = request.NumeroDocumento, FechaNacimiento = request.FechaNacimiento!.Value.ToDateTime(TimeOnly.MinValue), Sexo = request.Sexo,
            DocumentoNombre = "Tipo configurable", DocumentoAbreviatura = "TEST", Pais = "Prueba"
        };
    }
}
