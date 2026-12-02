using System.Security.Claims;
using B2B_Supply_API.Data;
using B2B_Supply_API.DTOs;
using B2B_Supply_API.Models.Enums;
using B2B_Supply_API.Models.Pedidos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace B2B_Supply_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PedidosController : ControllerBase
{
    private readonly AppDbContext _db;

    public PedidosController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var query = _db.Pedidos
            .Include(p => p.Fornecedor)
            .Include(p => p.Comprador)
            .Include(p => p.CondicaoPagamento)
            .Include(p => p.Itens)
                .ThenInclude(i => i.ItemCatalogo)
            .Include(p => p.Aprovacao)
                .ThenInclude(a => a!.Aprovador)
            .Include(p => p.CompromissoFinanceiro)
            .AsQueryable();

        if (User.IsInRole("Fornecedor") && Guid.TryParse(User.FindFirstValue("FornecedorId"), out var fnId))
            query = query.Where(p => p.FornecedorId == fnId);

        var pedidos = await query
            .OrderByDescending(p => p.CriadoEm)
            .Select(p => new
            {
                p.Id,
                p.NumeroPedido,
                Status = p.Status.ToString(),
                p.ValorTotal,
                p.CriadoEm,
                FornecedorId = p.FornecedorId,
                Fornecedor = p.Fornecedor!.RazaoSocial,
                Comprador = p.Comprador!.Nome,
                CondicaoPagamento = p.CondicaoPagamento!.Descricao,
                QuantidadeItens = p.Itens.Count,
                Aprovacao = p.Aprovacao == null ? null : new
                {
                    p.Aprovacao.Aprovado,
                    Aprovador = p.Aprovacao.Aprovador!.Nome,
                    p.Aprovacao.Justificativa,
                    p.Aprovacao.DataDecisao
                },
                CompromissoFinanceiroId = p.CompromissoFinanceiro != null ? p.CompromissoFinanceiro.Id : (Guid?)null
            })
            .ToListAsync();

        return Ok(pedidos);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var p = await _db.Pedidos
            .Include(x => x.Fornecedor)
            .Include(x => x.Comprador)
            .Include(x => x.CondicaoPagamento)
            .Include(x => x.Itens)
                .ThenInclude(i => i.ItemCatalogo)
            .Include(x => x.HistoricoStatus)
            .Include(x => x.Aprovacao)
                .ThenInclude(a => a!.Aprovador)
            .Include(x => x.CompromissoFinanceiro)
                .ThenInclude(c => c!.Parcelas)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (p is null)
            return NotFound(new { mensagem = "Pedido não encontrado." });

        if (User.IsInRole("Fornecedor") &&
            Guid.TryParse(User.FindFirstValue("FornecedorId"), out var fnId) &&
            p.FornecedorId != fnId)
        {
            return Forbid();
        }

        return Ok(new
        {
            p.Id,
            p.NumeroPedido,
            Status = p.Status.ToString(),
            p.ValorTotal,
            p.CriadoEm,
            Fornecedor = new { p.FornecedorId, p.Fornecedor!.RazaoSocial, p.Fornecedor.Cnpj },
            Comprador = new { p.CompradorId, p.Comprador!.Nome, p.Comprador.Departamento },
            CondicaoPagamento = new
            {
                p.CondicaoPagamentoId,
                p.CondicaoPagamento!.Descricao,
                p.CondicaoPagamento.QuantidadeParcelas
            },
            Itens = p.Itens.Select(i => new
            {
                i.Id,
                i.ItemCatalogoId,
                Sku = i.ItemCatalogo!.Sku,
                NomeItem = i.ItemCatalogo.Nome,
                i.Quantidade,
                i.PrecoUnitarioSnapshot,
                i.Subtotal
            }),
            HistoricoStatus = p.HistoricoStatus
                .OrderBy(h => h.RegistradoEm)
                .Select(h => new
                {
                    StatusAnterior = h.StatusAnterior.ToString(),
                    StatusNovo = h.StatusNovo.ToString(),
                    h.Observacao,
                    h.RegistradoEm
                }),
            Aprovacao = p.Aprovacao == null ? null : new
            {
                p.Aprovacao.Id,
                p.Aprovacao.Aprovado,
                Aprovador = p.Aprovacao.Aprovador?.Nome,
                p.Aprovacao.Justificativa,
                p.Aprovacao.DataDecisao
            },
            CompromissoFinanceiro = p.CompromissoFinanceiro == null ? null : new
            {
                p.CompromissoFinanceiro.Id,
                p.CompromissoFinanceiro.ValorTotal,
                Status = p.CompromissoFinanceiro.Status.ToString(),
                p.CompromissoFinanceiro.GeradoEm,
                Parcelas = p.CompromissoFinanceiro.Parcelas
                    .OrderBy(pf => pf.NumeroParcela)
                    .Select(pf => new
                    {
                        pf.NumeroParcela,
                        pf.Valor,
                        pf.DataVencimento,
                        pf.Paga
                    })
            }
        });
    }

    [HttpPost]
    [Authorize(Roles = "Comprador,Administrador")]
    public async Task<IActionResult> Emitir([FromBody] CriarPedidoDto dto)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var comprador = await _db.Compradores.FindAsync(userId)
            ?? await _db.Compradores.FirstOrDefaultAsync(c => c.Ativo);

        if (comprador is null)
            return BadRequest(new { mensagem = "Nenhum comprador ativo disponível para emitir o pedido." });

        var fornecedor = await _db.Fornecedores.FindAsync(dto.FornecedorId);
        if (fornecedor is null)
            return NotFound(new { mensagem = "Fornecedor não encontrado." });

        var condicao = await _db.CondicoesPagamento.FindAsync(dto.CondicaoPagamentoId);
        if (condicao is null)
            return NotFound(new { mensagem = "Condição de pagamento não encontrada." });

        var numero = $"PED-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";

        Pedido pedido;
        try
        {
            pedido = comprador.CriarPedido(numero, fornecedor, condicao);
        }
        catch (InvalidOperationException ex)
        {
            return UnprocessableEntity(new { mensagem = ex.Message });
        }

        foreach (var itemReq in dto.Itens)
        {
            var itemCatalogo = await _db.ItensCatalogo.FirstOrDefaultAsync(
                i => i.Id == itemReq.ItemCatalogoId && i.FornecedorId == fornecedor.Id && i.Ativo);

            if (itemCatalogo is null)
                return BadRequest(new { mensagem = $"Item de catálogo {itemReq.ItemCatalogoId} inválido ou não pertence ao fornecedor selecionado." });

            pedido.AdicionarItem(new ItemPedido
            {
                ItemCatalogoId = itemCatalogo.Id,
                Quantidade = itemReq.Quantidade,
                PrecoUnitarioSnapshot = itemCatalogo.PrecoUnitario
            });
        }

        pedido.HistoricoStatus.Add(new HistoricoStatusPedido
        {
            PedidoId = pedido.Id,
            StatusAnterior = StatusPedido.Rascunho,
            StatusNovo = StatusPedido.Rascunho,
            Observacao = $"Pedido criado por {comprador.Nome}.",
            RegistradoEm = DateTime.UtcNow
        });

        _db.Pedidos.Add(pedido);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(ObterPorId), new { id = pedido.Id }, new
        {
            pedido.Id,
            pedido.NumeroPedido,
            Status = pedido.Status.ToString(),
            pedido.ValorTotal
        });
    }

    [HttpPost("{id:guid}/submeter")]
    [Authorize(Roles = "Comprador,Administrador")]
    public async Task<IActionResult> Submeter(Guid id)
    {
        var pedido = await _db.Pedidos
            .Include(p => p.Itens)
            .Include(p => p.HistoricoStatus)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pedido is null)
            return NotFound(new { mensagem = "Pedido não encontrado." });

        try
        {
            pedido.SubmeterAprovacao();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }

        await _db.SaveChangesAsync();
        return Ok(new
        {
            pedido.Id,
            pedido.NumeroPedido,
            Status = pedido.Status.ToString(),
            pedido.ValorTotal
        });
    }

    [HttpPost("{id:guid}/aprovar")]
    [Authorize(Roles = "Aprovador")]
    public async Task<IActionResult> Aprovar(Guid id, [FromBody] DecisaoAprovacaoDto? dto)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var aprovadorId))
            return Unauthorized();

        var aprovador = await _db.Aprovadores.FindAsync(aprovadorId);
        if (aprovador is null || !aprovador.Ativo)
            return Forbid();

        var pedido = await _db.Pedidos
            .Include(p => p.CondicaoPagamento)
            .Include(p => p.Aprovacao)
            .Include(p => p.CompromissoFinanceiro)
            .Include(p => p.HistoricoStatus)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pedido is null)
            return NotFound(new { mensagem = "Pedido não encontrado." });

        if (pedido.Status == StatusPedido.Aprovado || pedido.CompromissoFinanceiro is not null)
        {
            return Conflict(new
            {
                mensagem = "Este pedido já foi aprovado anteriormente e não pode ser liberado novamente."
            });
        }

        if (!aprovador.PodeAprovar(pedido.ValorTotal))
        {
            return StatusCode(StatusCodes.Status403Forbidden, new
            {
                mensagem = $"Aprovador '{aprovador.Nome}' possui alçada de R$ {aprovador.LimiteAlcada:N2}, insuficiente para o valor do pedido (R$ {pedido.ValorTotal:N2})."
            });
        }

        try
        {
            var compromisso = pedido.AprovarUnicaVez(aprovador, dto?.Justificativa);
            _db.CompromissosFinanceiros.Add(compromisso);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                mensagem = "Pedido aprovado com sucesso. Compromisso financeiro gerado.",
                pedido.Id,
                pedido.NumeroPedido,
                Status = pedido.Status.ToString(),
                CompromissoFinanceiroId = compromisso.Id,
                compromisso.ValorTotal,
                QuantidadeParcelas = compromisso.Parcelas.Count
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }

    [HttpPost("{id:guid}/rejeitar")]
    [Authorize(Roles = "Aprovador")]
    public async Task<IActionResult> Rejeitar(Guid id, [FromBody] RejeitarPedidoDto dto)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var aprovadorId))
            return Unauthorized();

        var aprovador = await _db.Aprovadores.FindAsync(aprovadorId);
        if (aprovador is null || !aprovador.Ativo)
            return Forbid();

        var pedido = await _db.Pedidos
            .Include(p => p.Aprovacao)
            .Include(p => p.HistoricoStatus)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pedido is null)
            return NotFound(new { mensagem = "Pedido não encontrado." });

        try
        {
            pedido.Rejeitar(aprovador, dto.Motivo, dto.DevolverParaAjuste);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                pedido.Id,
                pedido.NumeroPedido,
                Status = pedido.Status.ToString()
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }
}
