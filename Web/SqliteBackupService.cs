using System.IO.Compression;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Data.Sqlite;

namespace SiteSyncTracker.Web;

internal sealed class SqliteBackupService(
    HttpClient httpClient, IConfiguration configuration, ILogger<SqliteBackupService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = TimeSpan.FromDays(1);
            try
            {
                await BackUpAsync(stoppingToken);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(exception, "SiteSync database backup failed.");
                delay = TimeSpan.FromMinutes(15);
            }

            await Task.Delay(delay, stoppingToken);
        }
    }

    private async Task BackUpAsync(CancellationToken cancellationToken)
    {
        var directory = Directory.CreateTempSubdirectory("sitesync-backup-");
        try
        {
            Snapshot("Inventory", Path.Combine(directory.FullName, "sitesync.db"));
            Snapshot("Identity", Path.Combine(directory.FullName, "sitesync-auth.db"));
            var archivePath = Path.Combine(directory.FullName, "database.zip");
            using (var archive = ZipFile.Open(archivePath, ZipArchiveMode.Create))
            {
                archive.CreateEntryFromFile(Path.Combine(directory.FullName, "sitesync.db"), "sitesync.db");
                archive.CreateEntryFromFile(Path.Combine(directory.FullName, "sitesync-auth.db"), "sitesync-auth.db");
            }

            var endpoint = Environment.GetEnvironmentVariable("IDENTITY_ENDPOINT");
            var header = Environment.GetEnvironmentVariable("IDENTITY_HEADER");
            using var tokenRequest = new HttpRequestMessage(HttpMethod.Get,
                $"{endpoint}?resource=https%3A%2F%2Fstorage.azure.com%2F&api-version=2019-08-01");
            tokenRequest.Headers.Add("X-IDENTITY-HEADER", header);
            using var tokenResponse = await httpClient.SendAsync(tokenRequest, cancellationToken);
            tokenResponse.EnsureSuccessStatusCode();
            using var token = JsonDocument.Parse(await tokenResponse.Content.ReadAsStringAsync(cancellationToken));

            var slot = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 86400 % 7;
            var container = new Uri(configuration["SiteSync:BackupContainer"]!.TrimEnd('/') + "/");
            using var output = File.OpenRead(archivePath);
            using var upload = new HttpRequestMessage(HttpMethod.Put, new Uri(container, $"sitesync-{slot}.zip"));
            upload.Headers.Authorization = new AuthenticationHeaderValue("Bearer",
                token.RootElement.GetProperty("access_token").GetString());
            upload.Headers.Add("x-ms-version", "2023-11-03");
            upload.Headers.Add("x-ms-date", DateTimeOffset.UtcNow.ToString("R"));
            upload.Headers.Add("x-ms-blob-type", "BlockBlob");
            upload.Content = new StreamContent(output);
            upload.Content.Headers.ContentType = new MediaTypeHeaderValue("application/zip");
            using var result = await httpClient.SendAsync(upload, cancellationToken);
            result.EnsureSuccessStatusCode();
            logger.LogInformation("Saved SiteSync database backup in slot {Slot}.", slot);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    private void Snapshot(string connectionName, string destinationPath)
    {
        var sourceSettings = new SqliteConnectionStringBuilder(configuration.GetConnectionString(connectionName))
        {
            Mode = SqliteOpenMode.ReadOnly,
            Pooling = false
        };
        var destinationSettings = new SqliteConnectionStringBuilder
        {
            DataSource = destinationPath,
            Pooling = false
        };
        using var source = new SqliteConnection(sourceSettings.ToString());
        using var destination = new SqliteConnection(destinationSettings.ToString());
        source.Open();
        destination.Open();
        source.BackupDatabase(destination);
    }
}
