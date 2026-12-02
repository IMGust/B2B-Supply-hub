using B2B_Supply_Web.Filters;
using B2B_Supply_Web.Models;
using B2B_Supply_Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace B2B_Supply_Web.Controllers;

[RoleAuthorize("Comprador", "Aprovador", "Fornecedor", "Administrador")]
public class PedidosController : Controller
{
    private readonly B2BApiClient _api;

    public PedidosController(B2BApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var resp = await _api.GetAsync<List<PedidoResumoVm>>("api/pedidos");
        if (!resp.Sucesso)
        {
            TempData["Erro"] = resp.Erro;
            return View(new List<PedidoResumoVm>());
        }

        return View(resp.Dados ?? new List<PedidoResumoVm>());
    }

    [RoleAuthorize("Comprador", "Administrador")]
    public async Task<IActionResult> Create()
    {
        await CarregarSelectsAsync();
        return View(new CriarPedidoFormVm { Quantidade = 2 });
    }

    [HttpPost]
    [RoleAuthorize("Comprador", "Administrador")]
    public async Task<IActionResult> Create(CriarPedidoFormVm model)
    {
        if (!ModelState.IsValid)
        {
            await CarregarSelectsAsync();
            return View(model);
        }

        var payload = new
        {
            model.FornecedorId,
            model.CondicaoPagamentoId,
            Itens = new[] { new { model.ItemCatalogoId, model.Quantidade } }
        };

        var resp = await _api.PostAsync<PedidoResumoVm>("api/pedidos", payload);
        if (!resp.Sucesso || resp.Dados is null)
        {
            TempData["Erro"] = resp.Erro ?? "Erro ao emitir pedido.";
            await CarregarSelectsAsync();
            return View(model);
        }

        TempData["Sucesso"] = $"Pedido {resp.Dados.NumeroPedido} emitido em Rascunho (R$ {resp.Dados.ValorTotal:N2}).";
        return RedirectToAction(nameof(Details), new { id = resp.Dados.Id });
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var resp = await _api.GetAsync<PedidoDetalheVm>($"api/pedidos/{id}");
        if (!resp.Sucesso || resp.Dados is null)
        {
            TempData["Erro"] = resp.Erro ?? "Pedido não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        return View(resp.Dados);
    }

    [HttpPost]
    [RoleAuthorize("Comprador", "Administrador")]
    public async Task<IActionResult> Submeter(Guid id)
    {
        var resp = await _api.PostAsync<object>($"api/pedidos/{id}/submeter");
        if (!resp.Sucesso)
            TempData["Erro"] = resp.Erro;
        else
            TempData["Sucesso"] = "Pedido submetido para aprovação!";

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [RoleAuthorize("Aprovador")]
    public async Task<IActionResult> Aprovar(Guid id, string? justificativa)
    {
        var resp = await _api.PostAsync<object>($"api/pedidos/{id}/aprovar", new { Justificativa = justificativa });
        if (!resp.Sucesso)
            TempData["Erro"] = resp.Erro;
        else
            TempData["Sucesso"] = "Pedido aprovado! Compromisso financeiro e parcelas gerados.";

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [RoleAuthorize("Aprovador")]
    public async Task<IActionResult> Rejeitar(Guid id, string motivo, bool devolverParaAjuste = false)
    {
        var resp = await _api.PostAsync<object>($"api/pedidos/{id}/rejeitar", new
        {
            Motivo = string.IsNullOrWhiteSpace(motivo) ? "Ajuste solicitado pelo aprovador." : motivo,
            DevolverParaAjuste = devolverParaAjuste
        });

        if (!resp.Sucesso)
            TempData["Erro"] = resp.Erro;
        else
            TempData["Sucesso"] = devolverParaAjuste ? "Pedido devolvido para ajuste." : "Pedido rejeitado.";

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task CarregarSelectsAsync()
    {
        var fornResp = await _api.GetAsync<List<FornecedorDetalheVm>>("api/fornecedores");
        ViewBag.Fornecedores = fornResp.Dados ?? new List<FornecedorDetalheVm>();

        var paramResp = await _api.GetAsync<ParametrosVm>("api/publico/parametros");
        ViewBag.Condicoes = paramResp.Dados?.CondicoesPagamento ?? new List<CondicaoPagamentoVm>();

        var catResp = await _api.GetAsync<List<ItemCatalogoAdminVm>>("api/catalogo");
        ViewBag.ItensCatalogo = (catResp.Dados ?? new List<ItemCatalogoAdminVm>()).Where(i => i.Ativo).ToList();
    }
}
