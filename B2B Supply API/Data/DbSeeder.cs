using B2B_Supply_API.Models.Catalogo;
using B2B_Supply_API.Models.Fornecedores;
using B2B_Supply_API.Models.Localizacao;
using B2B_Supply_API.Models.Pedidos;
using B2B_Supply_API.Models.Usuarios;
using Microsoft.EntityFrameworkCore;

namespace B2B_Supply_API.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // 1. Municípios
        var sp = await context.Municipios.FirstOrDefaultAsync(m => m.CodigoIbge == "3550308");
        if (sp is null)
        {
            sp = new Municipio
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111101"),
                CodigoIbge = "3550308",
                Nome = "São Paulo",
                Uf = "SP"
            };
            context.Municipios.Add(sp);
        }

        var cwb = await context.Municipios.FirstOrDefaultAsync(m => m.CodigoIbge == "4106902");
        if (cwb is null)
        {
            cwb = new Municipio
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111102"),
                CodigoIbge = "4106902",
                Nome = "Curitiba",
                Uf = "PR"
            };
            context.Municipios.Add(cwb);
        }

        await context.SaveChangesAsync();

        // 2. Usuários (Comprador, Aprovadores, Administrador)
        const string senhaPadraoDemo = "Supply@2026";

        var admin = await context.Administradores.FirstOrDefaultAsync(u => u.Email == "admin@b2bsupply.local");
        if (admin is null)
        {
            admin = new Administrador
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222201"),
                Nome = "Ana Administradora",
                Email = "admin@b2bsupply.local",
                NivelAcesso = "Full"
            };
            admin.DefinirSenha(senhaPadraoDemo);
            context.Administradores.Add(admin);
        }
        else if (string.IsNullOrWhiteSpace(admin.SenhaHash))
        {
            admin.DefinirSenha(senhaPadraoDemo);
        }

        var comprador = await context.Compradores.FirstOrDefaultAsync(u => u.Email == "comprador@b2bsupply.local");
        if (comprador is null)
        {
            comprador = new Comprador
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222202"),
                Nome = "Carlos Comprador",
                Email = "comprador@b2bsupply.local",
                Departamento = "Suprimentos Industriais"
            };
            comprador.DefinirSenha(senhaPadraoDemo);
            context.Compradores.Add(comprador);
        }
        else if (string.IsNullOrWhiteSpace(comprador.SenhaHash))
        {
            comprador.DefinirSenha(senhaPadraoDemo);
        }

        var aprovadorSenior = await context.Aprovadores.FirstOrDefaultAsync(u => u.Email == "aprovador@b2bsupply.local");
        if (aprovadorSenior is null)
        {
            aprovadorSenior = new Aprovador
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222203"),
                Nome = "Mariana Aprovadora",
                Email = "aprovador@b2bsupply.local",
                Cargo = "Gerente Financeiro",
                LimiteAlcada = 50000.00m
            };
            aprovadorSenior.DefinirSenha(senhaPadraoDemo);
            context.Aprovadores.Add(aprovadorSenior);
        }
        else if (string.IsNullOrWhiteSpace(aprovadorSenior.SenhaHash))
        {
            aprovadorSenior.DefinirSenha(senhaPadraoDemo);
        }

        var aprovadorJunior = await context.Aprovadores.FirstOrDefaultAsync(u => u.Email == "aprovador.junior@b2bsupply.local");
        if (aprovadorJunior is null)
        {
            aprovadorJunior = new Aprovador
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222204"),
                Nome = "Lucas Alçada Baixa",
                Email = "aprovador.junior@b2bsupply.local",
                Cargo = "Analista de Compras",
                LimiteAlcada = 1000.00m
            };
            aprovadorJunior.DefinirSenha(senhaPadraoDemo);
            context.Aprovadores.Add(aprovadorJunior);
        }
        else if (string.IsNullOrWhiteSpace(aprovadorJunior.SenhaHash))
        {
            aprovadorJunior.DefinirSenha(senhaPadraoDemo);
        }

        await context.SaveChangesAsync();

        // 3. Fornecedores (1 Qualificado, 1 Pendente)
        var fornecedorAlpha = await context.Fornecedores
            .Include(f => f.FichaQualificacao)
            .FirstOrDefaultAsync(f => f.Cnpj == "11222333000181");

        if (fornecedorAlpha is null)
        {
            var endAlpha = new Endereco
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333301"),
                Cep = "01310100",
                Logradouro = "Avenida Paulista",
                Numero = "1000",
                Complemento = "Conjunto 42",
                Bairro = "Bela Vista",
                MunicipioId = sp.Id
            };
            context.Enderecos.Add(endAlpha);

            fornecedorAlpha = new Fornecedor
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444401"),
                Cnpj = "11222333000181",
                RazaoSocial = "Distribuidora Industrial Alpha Ltda",
                NomeFantasia = "Alpha Suprimentos",
                EnderecoId = endAlpha.Id
            };

            var fichaAlpha = new FichaQualificacao
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555501"),
                FornecedorId = fornecedorAlpha.Id,
                Pontuacao = 92,
                Observacoes = "Fornecedor homologado com documentação fiscal e técnica em dia.",
                DataAvaliacao = DateTime.UtcNow
            };
            fichaAlpha.Documentos.Add(new DocumentoQualificacao
            {
                Id = Guid.Parse("66666666-6666-6666-6666-666666666601"),
                FichaQualificacaoId = fichaAlpha.Id,
                TipoDocumento = "CND Federal",
                NumeroDocumento = "CND-2026-001",
                ValidoAte = DateTime.UtcNow.AddDays(180)
            });

            fornecedorAlpha.FichaQualificacao = fichaAlpha;
            fornecedorAlpha.Qualificar(admin.Id);
            context.Fornecedores.Add(fornecedorAlpha);
        }

        var fornecedorBeta = await context.Fornecedores.FirstOrDefaultAsync(f => f.Cnpj == "22333444000192");
        if (fornecedorBeta is null)
        {
            var endBeta = new Endereco
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333302"),
                Cep = "80010000",
                Logradouro = "Rua XV de Novembro",
                Numero = "250",
                Bairro = "Centro",
                MunicipioId = cwb.Id
            };
            context.Enderecos.Add(endBeta);

            fornecedorBeta = new Fornecedor
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444402"),
                Cnpj = "22333444000192",
                RazaoSocial = "Suprimentos Beta S.A.",
                NomeFantasia = "Beta Industrial",
                EnderecoId = endBeta.Id
            };
            context.Fornecedores.Add(fornecedorBeta);
        }

        await context.SaveChangesAsync();

        var fornecedorUser = await context.FornecedorUsuarios.FirstOrDefaultAsync(u => u.Email == "fornecedor@b2bsupply.local");
        if (fornecedorUser is null)
        {
            fornecedorUser = new FornecedorUsuario
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222205"),
                Nome = "Fernanda Fornecedora",
                Email = "fornecedor@b2bsupply.local",
                FornecedorId = fornecedorAlpha.Id
            };
            fornecedorUser.DefinirSenha(senhaPadraoDemo);
            context.FornecedorUsuarios.Add(fornecedorUser);
            await context.SaveChangesAsync();
        }
        else if (string.IsNullOrWhiteSpace(fornecedorUser.SenhaHash))
        {
            fornecedorUser.DefinirSenha(senhaPadraoDemo);
            await context.SaveChangesAsync();
        }

        // 4. Categorias e Tags
        var catMat = await context.CategoriasItem.FirstOrDefaultAsync(c => c.Codigo == "MAT-IND");
        if (catMat is null)
        {
            catMat = new CategoriaItem
            {
                Id = Guid.Parse("77777777-7777-7777-7777-777777777701"),
                Codigo = "MAT-IND",
                Nome = "Materiais Industriais"
            };
            context.CategoriasItem.Add(catMat);
        }

        var catEpi = await context.CategoriasItem.FirstOrDefaultAsync(c => c.Codigo == "EPI");
        if (catEpi is null)
        {
            catEpi = new CategoriaItem
            {
                Id = Guid.Parse("77777777-7777-7777-7777-777777777702"),
                Codigo = "EPI",
                Nome = "Equipamentos de Proteção Individual"
            };
            context.CategoriasItem.Add(catEpi);
        }

        var tagIso = await context.TagsItem.FirstOrDefaultAsync(t => t.Nome == "Certificado ISO");
        if (tagIso is null)
        {
            tagIso = new TagItem { Id = Guid.Parse("88888888-8888-8888-8888-888888888801"), Nome = "Certificado ISO" };
            context.TagsItem.Add(tagIso);
        }

        var tagPronta = await context.TagsItem.FirstOrDefaultAsync(t => t.Nome == "Pronta Entrega");
        if (tagPronta is null)
        {
            tagPronta = new TagItem { Id = Guid.Parse("88888888-8888-8888-8888-888888888802"), Nome = "Pronta Entrega" };
            context.TagsItem.Add(tagPronta);
        }

        await context.SaveChangesAsync();

        // 5. Itens de Catálogo
        if (!await context.ItensCatalogo.AnyAsync())
        {
            var item1 = new ItemCatalogo(450.00m)
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999901"),
                FornecedorId = fornecedorAlpha.Id,
                CategoriaItemId = catMat.Id,
                Sku = "ALP-VAL-01",
                Nome = "Válvula Hidráulica de Alta Pressão 2\"",
                UnidadeMedida = "UN"
            };
            item1.Tags.Add(new ItemCatalogoTag { ItemCatalogoId = item1.Id, TagItemId = tagIso.Id });
            item1.Tags.Add(new ItemCatalogoTag { ItemCatalogoId = item1.Id, TagItemId = tagPronta.Id });

            var item2 = new ItemCatalogo(185.50m)
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999902"),
                FornecedorId = fornecedorAlpha.Id,
                CategoriaItemId = catEpi.Id,
                Sku = "ALP-EPI-02",
                Nome = "Capacete de Segurança Classe B c/ Jugular",
                UnidadeMedida = "UN"
            };
            item2.Tags.Add(new ItemCatalogoTag { ItemCatalogoId = item2.Id, TagItemId = tagPronta.Id });

            var item3 = new ItemCatalogo(1250.00m)
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999903"),
                FornecedorId = fornecedorAlpha.Id,
                CategoriaItemId = catMat.Id,
                Sku = "ALP-BOM-03",
                Nome = "Bomba Centrífuga Monofásica 1.5 CV",
                UnidadeMedida = "UN"
            };
            item3.Tags.Add(new ItemCatalogoTag { ItemCatalogoId = item3.Id, TagItemId = tagIso.Id });

            context.ItensCatalogo.AddRange(item1, item2, item3);
            await context.SaveChangesAsync();
        }

        // 6. Condições de Pagamento
        if (!await context.CondicoesPagamento.AnyAsync())
        {
            context.CondicoesPagamento.AddRange(
                new CondicaoPagamento
                {
                    Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1"),
                    Descricao = "À Vista (7 dias)",
                    QuantidadeParcelas = 1,
                    PrazoDiasPrimeiraParcela = 7
                },
                new CondicaoPagamento
                {
                    Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2"),
                    Descricao = "30/60 dias (2x)",
                    QuantidadeParcelas = 2,
                    PrazoDiasPrimeiraParcela = 30
                },
                new CondicaoPagamento
                {
                    Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa3"),
                    Descricao = "30/60/90 dias (3x)",
                    QuantidadeParcelas = 3,
                    PrazoDiasPrimeiraParcela = 30
                });
            await context.SaveChangesAsync();
        }
    }
}
