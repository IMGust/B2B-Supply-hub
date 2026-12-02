using B2B_Supply_Web.Filters;
using B2B_Supply_Web.Models;
using B2B_Supply_Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace B2B_Supply_Web.Controllers;

[RoleAuthorize("Aprovador", "Fornecedor", "Administrador")]
public class FinanceiroController : Controller
{
    private readonly B2BApiClient _api;

    public FinanceiroController(B2BApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var resp = await _api.GetAsync<List<CompromissoFinanceiroVm>>("api/financeiro/compromissos");
        if (!resp.Sucesso)
        {
            TempData["Erro"] = resp.Erro;
            return View(new List<CompromissoFinanceiroVm>());
        }

        return View(resp.Dados ?? new List<CompromissoFinanceiroVm>());
    }
}
