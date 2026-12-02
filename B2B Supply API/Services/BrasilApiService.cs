using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using B2B_Supply_API.Data;
using B2B_Supply_API.DTOs;
using B2B_Supply_API.Models.Auditoria;

namespace B2B_Supply_API.Services;

public interface IBrasilApiService
{
    Task<BrasilApiResult<BrasilApiCnpjResponseDto>> ConsultarCnpjAsync(string cnpj, CancellationToken ct = default);
    Task<BrasilApiResult<BrasilApiCepResponseDto>> ConsultarCepAsync(string cep, CancellationToken ct = default);
}

public class BrasilApiService : IBrasilApiService
{
    private readonly HttpClient _httpClient;
    private readonly AppDbContext _db;

    public BrasilApiService(HttpClient httpClient, AppDbContext db)
    {
        _httpClient = httpClient;
        _db = db;
    }

    public async Task<BrasilApiResult<BrasilApiCnpjResponseDto>> ConsultarCnpjAsync(string cnpj, CancellationToken ct = default)
    {
        var digitos = Regex.Replace(cnpj ?? string.Empty, @"\D", "");
        if (digitos.Length != 14)
        {
            const string msg = "CNPJ inválido. Informe exatamente 14 dígitos numéricos.";
            await RegistrarLogAsync("CNPJ:" + (cnpj ?? ""), false, 400, msg, null, ct);
            return new BrasilApiResult<BrasilApiCnpjResponseDto>(false, 400, msg, null);
        }

        return await ExecutarConsultaAsync<BrasilApiCnpjResponseDto>(
            $"cnpj/v1/{digitos}",
            $"CNPJ:{digitos}",
            dto => $"{dto.RazaoSocial} - {dto.Municipio}/{dto.Uf}",
            "CNPJ não encontrado na BrasilAPI.",
            ct);
    }

    public async Task<BrasilApiResult<BrasilApiCepResponseDto>> ConsultarCepAsync(string cep, CancellationToken ct = default)
    {
        var digitos = Regex.Replace(cep ?? string.Empty, @"\D", "");
        if (digitos.Length != 8)
        {
            const string msg = "CEP inválido. Informe exatamente 8 dígitos numéricos.";
            await RegistrarLogAsync("CEP:" + (cep ?? ""), false, 400, msg, null, ct);
            return new BrasilApiResult<BrasilApiCepResponseDto>(false, 400, msg, null);
        }

        return await ExecutarConsultaAsync<BrasilApiCepResponseDto>(
            $"cep/v2/{digitos}",
            $"CEP:{digitos}",
            dto => $"{dto.Street}, {dto.Neighborhood} - {dto.City}/{dto.State}",
            "CEP não encontrado na BrasilAPI.",
            ct);
    }

    private async Task<BrasilApiResult<T>> ExecutarConsultaAsync<T>(
        string relativeUrl,
        string chaveConsulta,
        Func<T, string> resumirPayload,
        string notFoundMessage,
        CancellationToken ct) where T : class
    {
        try
        {
            using var response = await _httpClient.GetAsync(relativeUrl, ct);
            var statusCode = (int)response.StatusCode;

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                await RegistrarLogAsync(chaveConsulta, false, 404, notFoundMessage, null, ct);
                return new BrasilApiResult<T>(false, 404, notFoundMessage, null);
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                const string badMsg = "Parâmetro rejeitado pelo serviço externo BrasilAPI.";
                await RegistrarLogAsync(chaveConsulta, false, 400, badMsg, null, ct);
                return new BrasilApiResult<T>(false, 400, badMsg, null);
            }

            if (!response.IsSuccessStatusCode)
            {
                var errMsg = $"Serviço externo BrasilAPI retornou status {statusCode}.";
                await RegistrarLogAsync(chaveConsulta, false, 503, errMsg, null, ct);
                return new BrasilApiResult<T>(false, 503, "Serviço externo BrasilAPI temporariamente indisponível.", null);
            }

            var dto = await response.Content.ReadFromJsonAsync<T>(cancellationToken: ct);
            if (dto is null)
            {
                const string emptyMsg = "Resposta vazia recebida da BrasilAPI.";
                await RegistrarLogAsync(chaveConsulta, false, 503, emptyMsg, null, ct);
                return new BrasilApiResult<T>(false, 503, emptyMsg, null);
            }

            var resumo = resumirPayload(dto);
            await RegistrarLogAsync(chaveConsulta, true, 200, null, resumo, ct);
            return new BrasilApiResult<T>(true, 200, "Consulta realizada com sucesso.", dto);
        }
        catch (TaskCanceledException)
        {
            const string timeoutMsg = "Tempo limite esgotado ao consultar a BrasilAPI.";
            await RegistrarLogAsync(chaveConsulta, false, 503, timeoutMsg, null, ct);
            return new BrasilApiResult<T>(false, 503, timeoutMsg, null);
        }
        catch (HttpRequestException ex)
        {
            var errMsg = $"Falha de comunicação com a BrasilAPI: {ex.Message}";
            await RegistrarLogAsync(chaveConsulta, false, 503, errMsg, null, ct);
            return new BrasilApiResult<T>(false, 503, "Serviço externo BrasilAPI indisponível no momento.", null);
        }
    }

    private async Task RegistrarLogAsync(
        string chave,
        bool sucesso,
        int? statusHttp,
        string? erro,
        string? resumo,
        CancellationToken ct)
    {
        _db.LogsIntegracaoExterna.Add(new LogIntegracaoExterna
        {
            Provedor = "BrasilAPI",
            ChaveConsulta = chave.Length > 80 ? chave[..80] : chave,
            Sucesso = sucesso,
            CodigoStatusHttp = statusHttp,
            MensagemErro = erro is { Length: > 500 } ? erro[..500] : erro,
            PayloadResumo = resumo is { Length: > 2000 } ? resumo[..2000] : resumo,
            ConsultadoEm = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);
    }
}
