using System.Security.Claims;
using B2B_Supply_API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace B2B_Supply_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Aprovador,Administrador,Fornecedor")]
public class FinanceiroController : ControllerBase
{
    private readonly AppDbContext _db;

    public FinanceiroController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("compromissos")]
    public async Task<IActionResult> ListarCompromissos()
    {
        var query = _db.CompromissosFinanceiros
            .Include(c => c.Pedido)
            .Include(c => c.Fornecedor)
            .Include(c => c.Parcelas)
            .AsQueryable();

        if (User.IsInRole("Fornecedor") && Guid.TryParse(User.FindFirstValue("FornecedorId"), out var fnId))
            query = query.Where(c => c.FornecedorId == fnId);

        var compromissos = await query
            .OrderByDescending(c => c.GeradoEm)
            .Select(c => new
            {
                c.Id,
                c.PedidoId,
                NumeroPedido = c.Pedido!.NumeroPedido,
                Fornecedor = c.Fornecedor!.RazaoSocial,
                FornecedorCnpj = c.Fornecedor.Cnpj,
                c.ValorTotal,
                Status = c.Status.ToString(),
                c.GeradoEm,
                Parcelas = c.Parcelas
                    .OrderBy(p => p.NumeroParcela)
                    .Select(p => new
                    {
                        p.Id,
                        p.NumeroParcela,
                        p.Valor,
                        p.DataVencimento,
                        p.Paga
                    })
                    .ToList()
            })
            .ToListAsync();

        return Ok(compromissos);
    }
}
