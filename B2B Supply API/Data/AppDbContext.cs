using B2B_Supply_API.Models.Auditoria;
using B2B_Supply_API.Models.Catalogo;
using B2B_Supply_API.Models.Financeiro;
using B2B_Supply_API.Models.Fornecedores;
using B2B_Supply_API.Models.Localizacao;
using B2B_Supply_API.Models.Pedidos;
using B2B_Supply_API.Models.Usuarios;
using Microsoft.EntityFrameworkCore;

namespace B2B_Supply_API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Usuários (Herança TPT)
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Comprador> Compradores => Set<Comprador>();
    public DbSet<Aprovador> Aprovadores => Set<Aprovador>();
    public DbSet<FornecedorUsuario> FornecedorUsuarios => Set<FornecedorUsuario>();
    public DbSet<Administrador> Administradores => Set<Administrador>();

    // Localização e Qualificação
    public DbSet<Municipio> Municipios => Set<Municipio>();
    public DbSet<Endereco> Enderecos => Set<Endereco>();
    public DbSet<Fornecedor> Fornecedores => Set<Fornecedor>();
    public DbSet<FichaQualificacao> FichasQualificacao => Set<FichaQualificacao>();
    public DbSet<DocumentoQualificacao> DocumentosQualificacao => Set<DocumentoQualificacao>();

    // Catálogo
    public DbSet<CategoriaItem> CategoriasItem => Set<CategoriaItem>();
    public DbSet<ItemCatalogo> ItensCatalogo => Set<ItemCatalogo>();
    public DbSet<TagItem> TagsItem => Set<TagItem>();
    public DbSet<ItemCatalogoTag> ItemCatalogoTags => Set<ItemCatalogoTag>();

    // Pedidos e Aprovação
    public DbSet<CondicaoPagamento> CondicoesPagamento => Set<CondicaoPagamento>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<ItemPedido> ItensPedido => Set<ItemPedido>();
    public DbSet<HistoricoStatusPedido> HistoricosStatusPedido => Set<HistoricoStatusPedido>();
    public DbSet<AprovacaoPedido> AprovacoesPedido => Set<AprovacaoPedido>();

    // Financeiro e Auditoria
    public DbSet<CompromissoFinanceiro> CompromissosFinanceiros => Set<CompromissoFinanceiro>();
    public DbSet<ParcelaFinanceira> ParcelasFinanceiras => Set<ParcelaFinanceira>();
    public DbSet<LogIntegracaoExterna> LogsIntegracaoExterna => Set<LogIntegracaoExterna>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Herança TPT para Usuários
        modelBuilder.Entity<Usuario>().ToTable("Usuarios");
        modelBuilder.Entity<Comprador>().ToTable("Compradores");
        modelBuilder.Entity<Aprovador>().ToTable("Aprovadores");
        modelBuilder.Entity<FornecedorUsuario>().ToTable("FornecedorUsuarios");
        modelBuilder.Entity<Administrador>().ToTable("Administradores");

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Aprovador>()
            .Property(a => a.LimiteAlcada)
            .HasPrecision(18, 2);

        modelBuilder.Entity<FornecedorUsuario>()
            .HasOne(fu => fu.Fornecedor)
            .WithMany(f => f.Usuarios)
            .HasForeignKey(fu => fu.FornecedorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Localização
        modelBuilder.Entity<Municipio>()
            .HasIndex(m => m.CodigoIbge)
            .IsUnique();

        modelBuilder.Entity<Endereco>()
            .HasOne(e => e.Municipio)
            .WithMany(m => m.Enderecos)
            .HasForeignKey(e => e.MunicipioId)
            .OnDelete(DeleteBehavior.Restrict);

        // Fornecedor 1:1 Endereco e 1:1 FichaQualificacao
        modelBuilder.Entity<Fornecedor>()
            .HasIndex(f => f.Cnpj)
            .IsUnique();

        modelBuilder.Entity<Fornecedor>()
            .HasOne(f => f.Endereco)
            .WithOne(e => e.Fornecedor)
            .HasForeignKey<Fornecedor>(f => f.EnderecoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<FichaQualificacao>()
            .HasOne(fq => fq.Fornecedor)
            .WithOne(f => f.FichaQualificacao)
            .HasForeignKey<FichaQualificacao>(fq => fq.FornecedorId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DocumentoQualificacao>()
            .HasOne(d => d.FichaQualificacao)
            .WithMany(fq => fq.Documentos)
            .HasForeignKey(d => d.FichaQualificacaoId)
            .OnDelete(DeleteBehavior.Cascade);

        // Catálogo (1:N e N:N explícito)
        modelBuilder.Entity<CategoriaItem>()
            .HasIndex(c => c.Codigo)
            .IsUnique();

        modelBuilder.Entity<ItemCatalogo>()
            .HasIndex(i => new { i.FornecedorId, i.Sku })
            .IsUnique();

        modelBuilder.Entity<ItemCatalogo>()
            .Property(i => i.PrecoUnitario)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ItemCatalogo>()
            .HasOne(i => i.Fornecedor)
            .WithMany(f => f.ItensCatalogo)
            .HasForeignKey(i => i.FornecedorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ItemCatalogo>()
            .HasOne(i => i.CategoriaItem)
            .WithMany(c => c.Itens)
            .HasForeignKey(i => i.CategoriaItemId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TagItem>()
            .HasIndex(t => t.Nome)
            .IsUnique();

        modelBuilder.Entity<ItemCatalogoTag>()
            .HasKey(it => new { it.ItemCatalogoId, it.TagItemId });

        modelBuilder.Entity<ItemCatalogoTag>()
            .HasOne(it => it.ItemCatalogo)
            .WithMany(i => i.Tags)
            .HasForeignKey(it => it.ItemCatalogoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ItemCatalogoTag>()
            .HasOne(it => it.TagItem)
            .WithMany(t => t.ItensCatalogo)
            .HasForeignKey(it => it.TagItemId)
            .OnDelete(DeleteBehavior.Cascade);

        // Pedidos e Aprovação Única
        modelBuilder.Entity<Pedido>()
            .HasIndex(p => p.NumeroPedido)
            .IsUnique();

        modelBuilder.Entity<Pedido>()
            .Property(p => p.ValorTotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Pedido>()
            .HasOne(p => p.Fornecedor)
            .WithMany(f => f.Pedidos)
            .HasForeignKey(p => p.FornecedorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Pedido>()
            .HasOne(p => p.Comprador)
            .WithMany(c => c.Pedidos)
            .HasForeignKey(p => p.CompradorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Pedido>()
            .HasOne(p => p.CondicaoPagamento)
            .WithMany(cp => cp.Pedidos)
            .HasForeignKey(p => p.CondicaoPagamentoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ItemPedido>()
            .Property(ip => ip.Quantidade)
            .HasPrecision(18, 3);

        modelBuilder.Entity<ItemPedido>()
            .Property(ip => ip.PrecoUnitarioSnapshot)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ItemPedido>()
            .Property(ip => ip.Subtotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ItemPedido>()
            .HasOne(ip => ip.Pedido)
            .WithMany(p => p.Itens)
            .HasForeignKey(ip => ip.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ItemPedido>()
            .HasOne(ip => ip.ItemCatalogo)
            .WithMany(ic => ic.ItensPedido)
            .HasForeignKey(ip => ip.ItemCatalogoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<HistoricoStatusPedido>()
            .HasOne(h => h.Pedido)
            .WithMany(p => p.HistoricoStatus)
            .HasForeignKey(h => h.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AprovacaoPedido>()
            .HasOne(a => a.Pedido)
            .WithOne(p => p.Aprovacao)
            .HasForeignKey<AprovacaoPedido>(a => a.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AprovacaoPedido>()
            .HasOne(a => a.Aprovador)
            .WithMany(ap => ap.Aprovacoes)
            .HasForeignKey(a => a.AprovadorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Financeiro
        modelBuilder.Entity<CompromissoFinanceiro>()
            .Property(c => c.ValorTotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CompromissoFinanceiro>()
            .HasOne(c => c.Pedido)
            .WithOne(p => p.CompromissoFinanceiro)
            .HasForeignKey<CompromissoFinanceiro>(c => c.PedidoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CompromissoFinanceiro>()
            .HasOne(c => c.Fornecedor)
            .WithMany(f => f.CompromissosFinanceiros)
            .HasForeignKey(c => c.FornecedorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ParcelaFinanceira>()
            .Property(pf => pf.Valor)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ParcelaFinanceira>()
            .HasOne(pf => pf.CompromissoFinanceiro)
            .WithMany(c => c.Parcelas)
            .HasForeignKey(pf => pf.CompromissoFinanceiroId)
            .OnDelete(DeleteBehavior.Cascade);

        // Todas as entidades geram Guid.NewGuid() no domínio; evita que EF Core marque filhos adicionados como Modified
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var idProp = entityType.FindProperty("Id");
            if (idProp is not null && idProp.ClrType == typeof(Guid))
            {
                idProp.ValueGenerated = Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.Never;
            }
        }
    }
}
