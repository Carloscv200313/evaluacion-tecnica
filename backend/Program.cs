using Beneficiarios.Api.Data;
using Beneficiarios.Api.Interfaces;
using Beneficiarios.Api.Middleware;
using Beneficiarios.Api.Repositories;
using Beneficiarios.Api.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState.Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(entry => entry.Key, entry => entry.Value!.Errors
                .Select(error => string.IsNullOrEmpty(error.ErrorMessage) || error.Exception is not null
                    || entry.Key.StartsWith('$') || error.ErrorMessage.StartsWith("The ")
                    ? "El valor ingresado no es válido. Revisa el formato y los campos obligatorios."
                    : error.ErrorMessage).ToArray());
        var problem = new ValidationProblemDetails(errors)
        {
            Status = 400,
            Title = "Revisa los datos ingresados.",
            Instance = context.HttpContext.Request.Path
        };
        problem.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
        return new BadRequestObjectResult(problem);
    };
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(builder.Configuration["Frontend:Origin"] ?? "http://localhost:5173")
    .AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<SqlConnectionFactory>();
builder.Services.AddScoped<IBeneficiarioRepository, BeneficiarioRepository>();
builder.Services.AddScoped<IDocumentoIdentidadRepository, DocumentoIdentidadRepository>();
builder.Services.AddScoped<IBeneficiarioService, BeneficiarioService>();
builder.Services.AddScoped<IDocumentoIdentidadService, DocumentoIdentidadService>();

var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors();
app.MapControllers();
app.Run();

public partial class Program;
