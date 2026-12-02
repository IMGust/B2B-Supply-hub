using System.Security.Claims;
using B2B_Supply_API.Data;
using B2B_Supply_API.DTOs;
using B2B_Supply_API.Models.Catalogo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace B2B_Supply_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CatalogoController : ControllerBase
{
    private readonly AppDbContext _db;

    public CatalogoController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] Guid? fornecedorId = null)
    {
        var query = _db.ItensCatalogo
            .Include(i => i.Fornecedor)
            .Include(i => i.CategoriaItem)
            .Include(i => i.Tags)
                .ThenInclude(t => t.TagItem)
            .AsQueryable();

        if (User.IsInRole("Fornecedor") && Guid.TryParse(User.FindFirstValue("FornecedorId"), out var fnId))
            query = query.Where(i => i.FornecedorId == fnId);
        else if (fornecedorId.HasValue)
            query = query.Where(i => i.FornecedorId == fornecedorId.Value);

        var itens = await query
            .OrderBy(i => i.Nome)
            .Select(i => new
            {
                i.Id,
                i.FornecedorId,
                Fornecedor = i.Fornecedor!.RazaoSocial,
                FornecedorStatus = i.Fornecedor.StatusQualificacao.ToString(),
                i.CategoriaItemId,
                Categoria = i.CategoriaItem!.Nome,
                i.Sku,
                i.Nome,
                i.UnidadeMedida,
                i.PrecoUnitario,
                i.Ativo,
                Tags = i.Tags.Select(t => new { t.TagItemId, t.TagItem!.Nome }).ToList()
            })
            .ToListAsync();

        return Ok(itens);
    }

    [HttpPost]
    [Authorize(Roles = "Fornecedor,Comprador,Administrador")]
    public async Task<IActionResult> Criar([FromBody] CriarItemCatalogoDto dto)
    {
        var fornecedorId = dto.FornecedorId;
        if (User.IsInRole("Fornecedor") && Guid.TryParse(User.FindFirstValue("FornecedorId"), out var fnId))
        {
            fornecedorId = fnId;
        }

        var fornecedor = await _db.Fornecedores.FindAsync(fornecedorId);
        if (fornecedor is null)
            return NotFound(new { mensagem = "Fornecedor não encontrado." });

        var categoria = await _db.CategoriasItem.FindAsync(dto.CategoriaItemId);
        if (categoria is null)
            return NotFound(new { mensagem = "Categoria não encontrada." });

        if (await _db.ItensCatalogo.AnyAsync(i => i.FornecedorId == fornecedorId && i.Sku == dto.Sku.Trim()))
            return Conflict(new { mensagem = "Já existe um item com este SKU para o fornecedor." });

        var item = new ItemCatalogo(dto.PrecoUnitario)
        {
            FornecedorId = fornecedorId,
            CategoriaItemId = dto.CategoriaItemId,
            Sku = dto.Sku.Trim(),
            Nome = dto.Nome.Trim(),
            UnidadeMedida = dto.UnidadeMedida.Trim()
        };

        if (dto.TagIds is { Count: > 0 })
        {
            foreach (var tagId in dto.TagIds.Distinct())
            {
                if (await _db.TagsItem.AnyAsync(t => t.Id == tagId))
                    item.Tags.Add(new ItemCatalogoTag { ItemCatalogoId = item.Id, TagItemId = tagId });
            }
        }

        _db.ItensCatalogo.Add(item);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Listar), new { fornecedorId = item.FornecedorId }, new
        {
            item.Id,
            item.Sku,
            item.Nome,
            item.PrecoUnitario,
            item.UnidadeMedida
        });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Fornecedor,Comprador,Administrador")]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarItemCatalogoDto dto)
    {
        var item = await _db.ItensCatalogo.FindAsync(id);
        if (item is null)
            return NotFound(new { mensagem = "Item de catálogo não encontrado." });

        item.CategoriaItemId = dto.CategoriaItemId;
        item.Nome = dto.Nome.Trim();
        item.UnidadeMedida = dto.UnidadeMedida.Trim();
        item.AtualizarPreco(dto.PrecoUnitario);
        item.Ativo = dto.Ativo;

        await _db.SaveChangesAsync();
        return Ok(new { mensagem = "Item atualizado com sucesso.", item.Id, item.PrecoUnitario });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Fornecedor,Comprador,Administrador")]
    public async Task<IActionResult> Excluir(Guid id)
    {
        var item = await _db.ItensCatalogo
            .Include(i => i.ItensPedido)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (item is null)
            return NotFound(new { mensagem = "Item de catálogo não encontrado." });

        if (item.ItensPedido.Count > 0)
            return Conflict(new { mensagem = "Item já vinculado a pedidos; desative-o em vez de excluir." });

        _db.ItensCatalogo.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
