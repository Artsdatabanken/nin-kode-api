using Microsoft.AspNetCore.Mvc.ApiExplorer;

namespace NinKode.WebApi.Helpers.Swagger;

public sealed class VersionedApiDescriptionCompatibility : IApiDescriptionProvider
{
    // Providers finish in reverse order, after the versioning provider has generated descriptions.
    public int Order => -1001;

    public static string PublicGroupName(string groupName) =>
        groupName == "v3.0v2026" ? "v3.0-v2026" : 
            (groupName == "v3.0v2027" ? "v3.0-v2027" : groupName);

    public void OnProvidersExecuting(ApiDescriptionProviderContext context) { }

    public void OnProvidersExecuted(ApiDescriptionProviderContext context)
    {
        foreach (var description in context.Results)
        {
            if (description.GroupName == "v3.0v2026")
            {
                description.GroupName = "v3.0-v2026";
                if (description.RelativePath?.StartsWith("3.0v2026/", StringComparison.Ordinal) == true)
                    description.RelativePath = "v3.0-v2026" + description.RelativePath["3.0v2026".Length..];
            }
            if (description.GroupName == "v3.0v2027")
            {
                description.GroupName = "v3.0-v2027";
                if (description.RelativePath?.StartsWith("3.0v2027/", StringComparison.Ordinal) == true)
                    description.RelativePath = "v3.0-v2027" + description.RelativePath["3.0v2027".Length..];
            }
            else if (description.GroupName == "v3.0" &&
                     description.RelativePath?.StartsWith("3.0/", StringComparison.Ordinal) == true)
            {
                description.RelativePath = "v" + description.RelativePath;
            }
        }
    }
}
