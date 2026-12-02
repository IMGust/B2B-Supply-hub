using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using B2B_Supply_API.Models.Usuarios;
using Microsoft.IdentityModel.Tokens;

namespace B2B_Supply_API.Services;

public class JwtTokenService
{
    private readonly IConfiguration _configuration;

    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public (string Token, string Perfil, DateTime ExpiraEm) GerarToken(Usuario usuario)
    {
        var perfil = usuario switch
        {
            Comprador => "Comprador",
            Aprovador => "Aprovador",
            FornecedorUsuario => "Fornecedor",
            Administrador => "Administrador",
            _ => "Usuario"
        };

        var key = _configuration["Jwt:Key"] ?? "B2BSupplyHub-SuperSecretKey-2026-TopicosIII!";
        var issuer = _configuration["Jwt:Issuer"] ?? "B2BSupplyHubAPI";
        var audience = _configuration["Jwt:Audience"] ?? "B2BSupplyHubClients";
        var expiraEm = DateTime.UtcNow.AddHours(8);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, usuario.Email),
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Nome),
            new(ClaimTypes.Email, usuario.Email),
            new(ClaimTypes.Role, perfil)
        };

        if (usuario is Aprovador aprovador)
            claims.Add(new Claim("LimiteAlcada", aprovador.LimiteAlcada.ToString("F2")));

        if (usuario is FornecedorUsuario fu)
            claims.Add(new Claim("FornecedorId", fu.FornecedorId.ToString()));

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiraEm,
            signingCredentials: credentials);

        var token = new JwtSecurityTokenHandler().WriteToken(jwt);
        return (token, perfil, expiraEm);
    }
}
