using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NiN3.Core.Models;
using NiN3.Core.Models.DTOs;
using NiN3.Infrastructure.DbContexts;

namespace NiN3.Tests.Api;

public class NiN3DataSourceTests
{
    [Fact]
    public async Task EachApiVersionUsesItsOwnDatabaseAndExcelFile()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"nin3-datakilder-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        try
        {
            var database30 = Path.Combine(directory, "30.db");
            var database2026 = Path.Combine(directory, "2026.db");
            var report30 = Path.Combine(directory, "30.xlsx");
            var report2026 = Path.Combine(directory, "2026.xlsx");
            CreateDatabase(database30, "Datagrunnlag30");
            CreateDatabase(database2026, "Datagrunnlag2026");
            await File.WriteAllTextAsync(report30, "Excel 3.0");
            await File.WriteAllTextAsync(report2026, "Excel 2026");

            using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");
                builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["ConnectionStrings:NiN3"] = new SqliteConnectionStringBuilder { DataSource = database30, Mode = SqliteOpenMode.ReadOnly, Pooling = false }.ToString(),
                        ["ConnectionStrings:NiN3V2026"] = new SqliteConnectionStringBuilder { DataSource = database2026, Mode = SqliteOpenMode.ReadOnly, Pooling = false }.ToString(),
                        ["Rapportfiler:NiN3"] = report30,
                        ["Rapportfiler:NiN3V2026"] = report2026
                    }));
            });
            using var client = factory.CreateClient();

            await Task.WhenAll(
                VerifyVersion(client, "v3.0", "v3.0", "Datagrunnlag30", "Excel 3.0", "30.xlsx"),
                VerifyVersion(client, "v3.0-v2026", "v3.0-v2026", "Datagrunnlag2026", "Excel 2026", "2026.xlsx"),
                VerifyVersion(client, "v3", "v3.0", "Datagrunnlag30", "Excel 3.0", "30.xlsx"));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Theory]
    [InlineData("ConnectionStrings:NiN3V2026", "NiN3V2026")]
    [InlineData("Rapportfiler:NiN3V2026", "Rapportfiler:NiN3V2026")]
    public async Task MissingVersionConfigurationDoesNotFallBackToOriginalData(string key, string expectedError)
    {
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                new Dictionary<string, string?> { [key] = "" }));
        });
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/v3.0-v2026/rapporter/exceldata");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Contains(expectedError, await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task MissingDatabaseDoesNotFallBackOrCreateAnEmptyDatabase()
    {
        var missingFile = Path.Combine(Path.GetTempPath(), $"missing-{Guid.NewGuid():N}.db");
        var connectionString = new SqliteConnectionStringBuilder { DataSource = missingFile, Mode = SqliteOpenMode.ReadOnly }.ToString();
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConnectionStrings:NiN3V2026"] = connectionString }));
        });
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/v3.0-v2026/rapporter/dataDateTime");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.False(File.Exists(missingFile));
    }

    [Fact]
    public async Task MissingExcelFileDoesNotFallBackToOriginalFile()
    {
        var missingFile = Path.Combine(Path.GetTempPath(), $"missing-{Guid.NewGuid():N}.xlsx");
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                new Dictionary<string, string?> { ["Rapportfiler:NiN3V2026"] = missingFile }));
        });
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/v3.0-v2026/rapporter/exceldata");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Contains(Path.GetFileName(missingFile), await response.Content.ReadAsStringAsync());
    }

    private static void CreateDatabase(string path, string marker)
    {
        var connectionString = new SqliteConnectionStringBuilder { DataSource = path, Pooling = false }.ToString();
        var options = new DbContextOptionsBuilder<NiN3DbContext>().UseSqlite(connectionString).Options;
        using var context = new NiN3DbContext(options);
        context.Database.EnsureCreated();
        var version = new Versjon { Navn = "3.0" };
        context.Versjon.Add(version);
        context.Type.Add(new NiN3.Core.Models.Type { Versjon = version, Navn = marker, Kode = "A", Langkode = "NIN-3-T-A-LV-EL" });
        context.Variabel.Add(new Variabel { Versjon = version, Navn = marker, Kode = "B", Langkode = "NIN-3-V-B-M" });
        context.SaveChanges();
        context.Database.ExecuteSqlRaw("CREATE TABLE db_info (Verdi TEXT NOT NULL)");
        context.Database.ExecuteSqlInterpolated($"INSERT INTO db_info (Verdi) VALUES ({marker})");
        context.Database.ExecuteSqlInterpolated($"INSERT INTO AlleLangkoderView (Klasse, Kode, Langkode, Navn) VALUES ('Type', 'A', 'A', {marker})");
    }

    private static async Task VerifyVersion(HttpClient client, string version, string linkVersion, string marker, string excel, string filename)
    {
        using var typeResponse = await client.GetAsync($"/{version}/typer/allekoder");
        Assert.True(typeResponse.IsSuccessStatusCode, await typeResponse.Content.ReadAsStringAsync());
        var types = await typeResponse.Content.ReadFromJsonAsync<VersjonDto>();
        var type = Assert.Single(types!.Typer);
        Assert.Equal(marker, type.Navn);
        Assert.Contains($"/{linkVersion}/typer/", type.Kode.Definisjon);
        var variables = await client.GetFromJsonAsync<VersjonDto>($"/{version}/variabler/allekoder");
        var variable = Assert.Single(variables!.Variabler);
        Assert.Equal(marker, variable.Navn);
        Assert.Contains($"/{linkVersion}/variabler/", variable.Kode.Definisjon);
        var search = await client.GetFromJsonAsync<JsonElement>($"/{version}/soek/enkeltSoek?searchTerm=Datagrunnlag&klasseEnum=T&searchMethodEnum=SW");
        Assert.Equal(marker, Assert.Single(search.EnumerateArray()).GetProperty("navn").GetString());
        var date = await client.GetStringAsync($"/{version}/rapporter/dataDateTime");
        Assert.Equal(marker, date);
        var csv = await client.GetStringAsync($"/{version}/rapporter/kodeoversikt");
        Assert.Contains(marker, csv);
        using var response = await client.GetAsync($"/{version}/rapporter/exceldata");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(filename, response.Content.Headers.ContentDisposition?.FileName?.Trim('"'));
        Assert.Equal(excel, await response.Content.ReadAsStringAsync());
    }
}
