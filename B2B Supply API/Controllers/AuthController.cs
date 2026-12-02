using B2B_Supply_API.Data;
using B2B_Supply_API.DTOs;
using B2B_Supply_API.Models.Usuarios;
using B2B_Supply_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace B2B_Supply_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtTokenService _jwtService;

    public AuthController(AppDbContext db, JwtTokenService jwtService)
    {
        _db = db;
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
    {
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == request.Email.Trim());
        if (usuario is null || !usuario.Ativo || !usuario.ValidarSenha(request.Senha))
            return Unauthorized(new { mensagem = "Credenciais inválidas ou usuário inativo." });

        var (token, perfil, expiraEm) = _jwtService.GerarToken(usuario);
        var limite = usuario is Aprovador aprovador ? aprovador.LimiteAlcada : (decimal?)null;
        var fornecedorId = usuario is FornecedorUsuario fu ? fu.FornecedorId : (Guid?)null;

        return Ok(new LoginResponseDto(
            usuario.Id,
            usuario.Nome,
            usuario.Email,
            perfil,
            limite,
            fornecedorId,
            token,
            expiraEm));
    }

    [HttpGet("perfis-demo")]
    [AllowAnonymous]
    public async Task<IActionResult> PerfisDemo()
    {
        var usuarios = await _db.Usuarios
            .Where(u => u.Ativo)
            .OrderBy(u => u.Email)
            .ToListAsync();

        var resultado = usuarios.Select(u => new
        {
            u.Id,
            u.Nome,
            u.Email,
            Perfil = u switch
            {
                Comprador => "Comprador",
                Aprovador => "Aprovador",
                FornecedorUsuario => "Fornecedor",
                Administrador => "Administrador",
                _ => "Usuario"
            },
            LimiteAlcada = u is Aprovador a ? a.LimiteAlcada : (decimal?)null
        });

        return Ok(resultado);
    }
}
