using Asp.Versioning;

namespace NinKode.WebApi.Helpers;

public sealed class NiN3DataSource
{
    public string ConnectionString { get; }
    public string ReportPath { get; }
    public string ApiVersion { get; }

    public NiN3DataSource(IHttpContextAccessor accessor, IConfiguration configuration)
    {
        var context = accessor.HttpContext
            ?? throw new InvalidOperationException("Valg av NiN3-datagrunnlag krever en HTTP-forespørsel.");
        var version = context.Features.Get<IApiVersioningFeature>()?.RequestedApiVersion;
        var key = version switch
        {
            var v when v == new ApiVersion(3, 0) => "NiN3",
            var v when v == new ApiVersion(3, 0, "v2027") => "NiN3",
            var v when v == new ApiVersion(3, 0, "v2026") => "NiN3V2026",
            _ => throw new InvalidOperationException($"Ingen NiN3-datakilde er konfigurert for API-versjon '{version}'.")
        };

        ApiVersion = key == "NiN3" ? "v3.0" : "v3.0-v2026";
        ConnectionString = configuration.GetConnectionString(key);
        if (string.IsNullOrWhiteSpace(ConnectionString))
            throw new InvalidOperationException($"Tilkoblingsstrengen '{key}' mangler.");

        ReportPath = configuration[$"Rapportfiler:{key}"];
        if (string.IsNullOrWhiteSpace(ReportPath))
            throw new InvalidOperationException($"Rapportfilen 'Rapportfiler:{key}' mangler i konfigurasjonen.");
    }
}
