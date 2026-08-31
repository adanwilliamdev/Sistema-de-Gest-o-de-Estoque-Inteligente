using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Models;

namespace SistemaEstoque.Config
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Fornecedor> Fornecedores { get; set; }
        public DbSet<Movimentacao> Movimentacoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurações adicionais
            modelBuilder.Entity<Produto>()
                .HasIndex(p => p.CodigoBarras)
                .IsUnique();

            modelBuilder.Entity<Fornecedor>()
                .HasIndex(f => f.Cnpj)
                .IsUnique()
                .HasDatabaseName("IX_Fornecedor_Cnpj");

            // Seed data
            modelBuilder.Entity<Fornecedor>().HasData(
                new Fornecedor { Id = 1, Nome = "Fornecedor A", Email = "a@fornecedor.com", Ativo = true },
                new Fornecedor { Id = 2, Nome = "Fornecedor B", Email = "b@fornecedor.com", Ativo = true }
            );

            modelBuilder.Entity<Produto>().HasData(
                new Produto { 
                    Id = 1, 
                    Nome = "Produto Exemplo 1", 
                    CodigoBarras = "1234567890123",
                    PrecoCusto = 10.00m,
                    PrecoVenda = 15.00m,
                    QuantidadeEstoque = 100,
                    EstoqueMinimo = 20,
                    FornecedorId = 1,
                    Ativo = true
                },
                new Produto { 
                    Id = 2, 
                    Nome = "Produto Exemplo 2", 
                    CodigoBarras = "1234567890124",
                    PrecoCusto = 20.00m,
                    PrecoVenda = 30.00m,
                    QuantidadeEstoque = 5,
                    EstoqueMinimo = 10,
                    FornecedorId = 2,
                    Ativo = true
                }
            );
        }
    }
}
