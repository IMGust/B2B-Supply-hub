using B2B_Supply_API.Data;
using B2B_Supply_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace B2B_Supply_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class IntegracaoController : ControllerBase
{
    private readonly IBrasilApiService _brasilApi;
    private readonly AppDbContext _db;

    public IntegracaoController(IBrasilApiService brasilApi, AppDbContext db)
    {
        _brasilApi = brasilApi;
        _db = db;
    }

    [HttpGet("brasilapi/cnpj/{cnpj}")]
    public async Task<IActionResult> ConsultarCnpj(string cnpj, CancellationToken ct)
    {
        var resultado = await _brasilApi.ConsultarCnpjAsync(cnpj, ct);
        if (!resultado.Sucesso)
            return StatusCode(resultado.StatusCode, new { mensagem = resultado.Mensagem });

        return Ok(resultado.Dados);
    }

    [HttpGet("brasilapi/cep/{cep}")]
    public async Task<IActionResult> ConsultarCep(string cep, CancellationToken ct)
    {
        var resultado = await _brasilApi.ConsultarCepAsync(cep, ct);
        if (!resultado.Sucesso)
            return StatusCode(resultado.StatusCode, new { mensagem = resultado.Mensagem });

        return Ok(resultado.Dados);
    }

    [HttpGet("logs")]
    public async Task<IActionResult> ListarLogs([FromQuery] int limite = 30)
    {
        var logs = await _db.LogsIntegracaoExterna
            .OrderByDescending(l => l.ConsultadoEm)
            .Take(Math.Clamp(limite, 1, 100))
            .ToListAsync();

        return Ok(logs);
    }
}
