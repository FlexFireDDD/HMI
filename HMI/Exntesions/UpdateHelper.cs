using HMI.Models.Frameworks;
using Microsoft.Extensions.Configuration;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;

namespace HMI.Exntesions;

public static class UpdateHelper
{
    public static async Task<string> GetServerVersionAsync()
    {
        var serverUrl = App.Configuration.GetValue("UpdateConfig:GetServerVersionUrl", "http://example.com/version.txt");
        using var client = new HttpClient();
        var serverVersionDto = await client.GetFromJsonAsync<ServerVersionDto>(serverUrl);
        return serverVersionDto is null ? "" : serverVersionDto.Version;
    }

    public static async Task DownloadUpdateAsync()
    {
        var serverUrl = App.Configuration.GetValue("UpdateConfig:DownloadUpdateZipUrl", "http://example.com/update.zip");
        using var client = new HttpClient();
        var response = await client.GetAsync(serverUrl);
        await using var fs = new FileStream("update.zip", FileMode.Create);
        await response.Content.CopyToAsync(fs);
    }

    public static void InstallUpdate(System.Windows.Application mainApp)
    {
        Process.Start(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "updater.exe"));
        mainApp.Shutdown();
    }
}
