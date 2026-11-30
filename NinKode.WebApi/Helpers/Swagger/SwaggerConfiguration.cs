using System.Reflection;
using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using NinKode.WebApi.Filters;

namespace NinKode.WebApi.Helpers.Swagger;

public static class SwaggerConfiguration
{
    public static void AddSwagger(this IServiceCollection services)
    {
        services.AddTransient<IApiDescriptionProvider, VersionedApiDescriptionCompatibility>();
        services.AddSwaggerGen(options =>
        {
            var docs = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
            options.IncludeXmlComments(docs, includeControllerXmlComments: true);
            options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "NiN3.Core.xml"));
            options.SchemaFilter<EnumDescriptionSchemaFilter>();
            options.ParameterFilter<EnumDescriptionSchemaFilter>();
            options.OperationFilter<SwaggerDefaultValues>();
        });
    }

    public static void ConfigureSwagger(this WebApplication app)
    {
        app.UseSwagger();

        var versionDescriptionProvider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

        app.UseSwaggerUI(options =>
        {
            options.HeadContent = "<style>.swagger-ui .parameters-col_description:has([aria-label='Available enum values with descriptions']) .parameter__enum { display: none; }</style>";
            //turn of syntaxhighlight in swagger for better responsetime
            if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
            {
                options.ConfigObject.AdditionalItems["syntaxHighlight"] = new Dictionary<string, object>
                {
                    ["activated"] = false
                };
            }

            var descriptions = versionDescriptionProvider.ApiVersionDescriptions.Reverse().ToList();

            foreach (var description in descriptions)
            {
                var groupName = VersionedApiDescriptionCompatibility.PublicGroupName(description.GroupName);
                options.SwaggerEndpoint($"/swagger/{groupName}/swagger.json",
                    groupName.ToUpperInvariant());
            }
            options.RoutePrefix = "swagger";
            options.DisplayRequestDuration();
        });
    }
}