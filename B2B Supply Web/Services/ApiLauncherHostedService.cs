using System.Diagnostics;

namespace B2B_Supply_Web.Services;

public class ApiLauncherHostedService : IHostedService
{
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _config;
    private readonly ILogger<ApiLauncherHostedService> _logger;
    private Process? _apiProcess;

    public ApiLauncherHostedService(
        IWebHostEnvironment env,
        IConfiguration config,
        ILogger<ApiLauncherHostedService> logger)
    {
        _env = env;
        _config = config;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var baseUrl = (_config["ApiSettings:BaseUrl"] ?? "http://localhost:5159/").TrimEnd('/');
        if (await IsApiAliveAsync(baseUrl, cancellationToken))
        {
            _logger.LogInformation("B2B Supply API já está em execução em {BaseUrl}.", baseUrl);
            return;
        }

        var apiProjectDir = Path.GetFullPath(Path.Combine(_env.ContentRootPath, "..", "B2B Supply API"));
        var apiDll = Path.Combine(apiProjectDir, "bin", "Debug", "net10.0", "B2B Supply API.dll");

        if (!File.Exists(apiDll))
        {
            _logger.LogWarning("Assembly da API não encontrado em {ApiDll}. Tentando iniciar via dotnet run.", apiDll);
        }

        var args = File.Exists(apiDll)
            ? $"\"{apiDll}\" --urls {baseUrl}"
            : $"run --project \"{Path.Combine(apiProjectDir, "B2B Supply API.csproj")}\" --no-build --urls {baseUrl}";

        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = args,
            WorkingDirectory = apiProjectDir,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        startInfo.Environment["ASPNETCORE_ENVIRONMENT"] = _env.EnvironmentName;

        _apiProcess = Process.Start(startInfo);
        _logger.LogInformation("Iniciando B2B Supply API em {BaseUrl} (PID {Pid})...", baseUrl, _apiProcess?.Id);

        for (var i = 0; i < 30; i++)
        {
            if (cancellationToken.IsCancellationRequested || (_apiProcess?.HasExited ?? true))
                break;

            if (await IsApiAliveAsync(baseUrl, cancellationToken))
            {
                _logger.LogInformation("B2B Supply API pronta em {BaseUrl}.", baseUrl);
                return;
            }

            await Task.Delay(500, cancellationToken);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        if (_apiProcess is { HasExited: false })
        {
            try
            {
                _apiProcess.Kill(entireProcessTree: true);
                _logger.LogInformation("B2B Supply API encerrada.");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Erro ao encerrar processo da B2B Supply API.");
            }
        }

        return Task.CompletedTask;
    }

    private static async Task<bool> IsApiAliveAsync(string baseUrl, CancellationToken ct)
    {
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(1) };
            using var resp = await http.GetAsync($"{baseUrl}/api/publico/parametros", ct);
            return resp.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
