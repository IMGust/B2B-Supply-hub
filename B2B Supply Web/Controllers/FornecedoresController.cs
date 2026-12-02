using B2B_Supply_Web.Filters;
using B2B_Supply_Web.Models;
using B2B_Supply_Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace B2B_Supply_Web.Controllers;

[RoleAuthorize("Comprador", "Administrador")]
public class FornecedoresController : Controller
{
    private readonly B2BApiClient _api;

    public FornecedoresController(B2BApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var resp = await _api.GetAsync<List<FornecedorDetalheVm>>("api/fornecedores");
        if (!resp.Sucesso)
        {
            TempData["Erro"] = resp.Erro;
            return View(new List<FornecedorDetalheVm>());
        }

        return View(resp.Dados ?? new List<FornecedorDetalheVm>());
    }

    public IActionResult Create()
    {
        return View(new CriarFornecedorVm());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CriarFornecedorVm model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var resp = await _api.PostAsync<object>("api/fornecedores", model);
        if (!resp.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resp.Erro ?? "Erro ao cadastrar fornecedor.");
            return View(model);
        }

        TempData["Sucesso"] = "Fornecedor cadastrado com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ConsultarCnpj(string cnpj)
    {
        var resp = await _api.GetRawJsonAsync($"api/integracao/brasilapi/cnpj/{Uri.EscapeDataString(cnpj ?? "")}");
        return StatusCode(resp.StatusCode, resp.Dados ?? resp.Erro);
    }

    [HttpGet]
    public async Task<IActionResult> ConsultarCep(string cep)
    {
        var resp = await _api.GetRawJsonAsync($"api/integracao/brasilapi/cep/{Uri.EscapeDataString(cep ?? "")}");
        return StatusCode(resp.StatusCode, resp.Dados ?? resp.Erro);
    }

    [HttpPost]
    public async Task<IActionResult> Qualificar(
        Guid id,
        int pontuacao,
        string tipoDocumento,
        string numeroDocumento,
        string? observacoes,
        bool normalizarViaBrasilApi = true)
    {
        var resp = await _api.PostAsync<object>($"api/fornecedores/{id}/qualificar", new
        {
            Pontuacao = pontuacao,
            Observacoes = observacoes,
            TipoDocumento = tipoDocumento,
            NumeroDocumento = numeroDocumento,
            ValidoAte = DateTime.UtcNow.AddDays(180),
            NormalizarViaBrasilApi = normalizarViaBrasilApi
        });

        if (!resp.Sucesso)
            TempData["Erro"] = resp.Erro ?? "Não foi possível qualificar o fornecedor.";
        else
            TempData["Sucesso"] = "Fornecedor qualificado e município normalizado com sucesso!";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Logs()
    {
        var resp = await _api.GetAsync<List<LogIntegracaoVm>>("api/integracao/logs");
        if (!resp.Sucesso)
        {
            TempData["Erro"] = resp.Erro;
            return View(new List<LogIntegracaoVm>());
        }

        return View(resp.Dados ?? new List<LogIntegracaoVm>());
    }
}
