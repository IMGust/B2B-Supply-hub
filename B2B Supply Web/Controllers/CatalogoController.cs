using B2B_Supply_Web.Filters;
using B2B_Supply_Web.Models;
using B2B_Supply_Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace B2B_Supply_Web.Controllers;

[RoleAuthorize("Fornecedor", "Comprador", "Administrador")]
public class CatalogoController : Controller
{
    private readonly B2BApiClient _api;

    public CatalogoController(B2BApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var resp = await _api.GetAsync<List<ItemCatalogoAdminVm>>("api/catalogo");
        if (!resp.Sucesso)
        {
            TempData["Erro"] = resp.Erro;
            return View(new List<ItemCatalogoAdminVm>());
        }

        return View(resp.Dados ?? new List<ItemCatalogoAdminVm>());
    }

    public async Task<IActionResult> Create()
    {
        await CarregarSelectsAsync();
        var model = new CriarItemCatalogoVm { PrecoUnitario = 100.00m };

        if (Guid.TryParse(HttpContext.Session.GetString("UserFornecedorId"), out var fnId))
            model.FornecedorId = fnId;

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CriarItemCatalogoVm model)
    {
        if (Guid.TryParse(HttpContext.Session.GetString("UserFornecedorId"), out var fnId))
            model.FornecedorId = fnId;

        if (!ModelState.IsValid)
        {
            await CarregarSelectsAsync();
            return View(model);
        }

        var resp = await _api.PostAsync<object>("api/catalogo", model);
        if (!resp.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resp.Erro ?? "Erro ao cadastrar produto.");
            await CarregarSelectsAsync();
            return View(model);
        }

        TempData["Sucesso"] = "Produto cadastrado no catálogo do fornecedor!";
        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarSelectsAsync()
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (!string.Equals(role, "Fornecedor", StringComparison.OrdinalIgnoreCase))
        {
            var fornResp = await _api.GetAsync<List<FornecedorDetalheVm>>("api/fornecedores");
            ViewBag.Fornecedores = fornResp.Dados ?? new List<FornecedorDetalheVm>();
        }
        else
        {
            ViewBag.Fornecedores = new List<FornecedorDetalheVm>();
        }

        var paramResp = await _api.GetAsync<ParametrosVm>("api/publico/parametros");
        ViewBag.Categorias = paramResp.Dados?.Categorias ?? new List<CategoriaItemVm>();
        ViewBag.Tags = paramResp.Dados?.Tags ?? new List<TagItemVm>();
    }
}
