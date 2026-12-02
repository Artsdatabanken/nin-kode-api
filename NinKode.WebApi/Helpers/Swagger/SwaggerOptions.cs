using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using NinKode.Common.Utilities;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace NinKode.WebApi.Helpers.Swagger;

public class SwaggerOptions : IConfigureOptions<SwaggerGenOptions>
{
    private readonly IApiVersionDescriptionProvider _provider;

    public SwaggerOptions(IApiVersionDescriptionProvider provider) => _provider = provider;

    public void Configure(SwaggerGenOptions options)
    {
        foreach (var description in _provider.ApiVersionDescriptions)
        {
            options.SwaggerDoc(VersionedApiDescriptionCompatibility.PublicGroupName(description.GroupName), CreateInfoForApiVersion(description));
        }
    }

    private static OpenApiInfo CreateInfoForApiVersion(ApiVersionDescription description)
    {
        var group = VersionedApiDescriptionCompatibility.PublicGroupName(description.GroupName);
        var introduction = group switch
        {
            "v2.1b" => "Historisk versjon av NiN-kode-API-et. Den eksisterende v2.1b-ruten er beholdt av hensyn til kompatibilitet.",
            "v3.0-v2026" => "NiN-kode-API-et for v3.0-v2026. Versjonen bruker en egen database og Excel-rapport.",
            "v3.0-v2027" => "NiN-kode-API-et for v3.0-v2027. Data er i dag identisk med det som eksponeres som v3.0.",
            _ => $"Dokumentasjon for NiN-kode-API-et, versjon {group}."
        };
        var info = new OpenApiInfo
        {
            Title = "NinKode API",
            Version = description.ApiVersion.ToString(),
            Description =
                $"{introduction}\n\n<i>BuildTime: {NorwayDateTime.Convert(File.GetLastWriteTimeUtc(Assembly.GetExecutingAssembly().Location)):yyyy-MM-dd HH:mm:ss}</i>"
        };

        if (description.IsDeprecated)
        {
            info.Description += " This API version has been deprecated.";
        }

        return info;
    }
}