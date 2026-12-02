using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace B2B_Supply_Web.Services;

public record ApiCallResult<T>(bool Sucesso, T? Dados, string? Erro, int StatusCode);

public class B2BApiClient
{
    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    public B2BApiClient(HttpClient http, IHttpContextAccessor httpContextAccessor)
    {
        _http = http;
        _httpContextAccessor = httpContextAccessor;
    }

    private void AttachToken()
    {
        var token = _httpContextAccessor.HttpContext?.Session.GetString("JwtToken");
        _http.DefaultRequestHeaders.Authorization = !string.IsNullOrWhiteSpace(token)
            ? new AuthenticationHeaderValue("Bearer", token)
            : null;
    }

    public async Task<ApiCallResult<T>> GetAsync<T>(string endpoint)
    {
        AttachToken();
        try
        {
            using var resp = await _http.GetAsync(endpoint);
            return await ParseResponseAsync<T>(resp);
        }
        catch (Exception ex)
        {
            return new ApiCallResult<T>(false, default, $"Erro ao comunicar com a API: {ex.Message}", 503);
        }
    }

    public async Task<ApiCallResult<T>> PostAsync<T>(string endpoint, object? body = null)
    {
        AttachToken();
        try
        {
            using var resp = body is null
                ? await _http.PostAsync(endpoint, null)
                : await _http.PostAsJsonAsync(endpoint, body);

            return await ParseResponseAsync<T>(resp);
        }
        catch (Exception ex)
        {
            return new ApiCallResult<T>(false, default, $"Erro ao comunicar com a API: {ex.Message}", 503);
        }
    }

    public async Task<ApiCallResult<string>> GetRawJsonAsync(string endpoint)
    {
        AttachToken();
        try
        {
            using var resp = await _http.GetAsync(endpoint);
            var content = await resp.Content.ReadAsStringAsync();
            return new ApiCallResult<string>(resp.IsSuccessStatusCode, content, resp.IsSuccessStatusCode ? null : content, (int)resp.StatusCode);
        }
        catch (Exception ex)
        {
            return new ApiCallResult<string>(false, null, ex.Message, 503);
        }
    }

    private static async Task<ApiCallResult<T>> ParseResponseAsync<T>(HttpResponseMessage resp)
    {
        var status = (int)resp.StatusCode;
        var raw = await resp.Content.ReadAsStringAsync();

        if (!resp.IsSuccessStatusCode)
        {
            var erro = ExtrairMensagemErro(raw, status);
            return new ApiCallResult<T>(false, default, erro, status);
        }

        if (string.IsNullOrWhiteSpace(raw))
            return new ApiCallResult<T>(true, default, null, status);

        var data = JsonSerializer.Deserialize<T>(raw, JsonOpts);
        return new ApiCallResult<T>(true, data, null, status);
    }

    private static string ExtrairMensagemErro(string raw, int status)
    {
        if (status == 401)
            return "Não autenticado. Selecione um perfil de acesso para continuar.";
        if (status == 403 && string.IsNullOrWhiteSpace(raw))
            return "Acesso negado para o perfil atual.";

        try
        {
            using var doc = JsonDocument.Parse(raw);
            if (doc.RootElement.TryGetProperty("mensagem", out var msg))
                return msg.GetString() ?? raw;
            if (doc.RootElement.TryGetProperty("title", out var title))
                return title.GetString() ?? raw;
        }
        catch
        {
            // ignore parse errors
        }

        return string.IsNullOrWhiteSpace(raw) ? $"Erro HTTP {status}." : raw;
    }
}
