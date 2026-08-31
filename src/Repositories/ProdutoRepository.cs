using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Config;
using SistemaEstoque.Models;

namespace SistemaEstoque.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly ApplicationDbContext _context;

        public ProdutoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Produto>> GetAllAsync()
        {
            return await _context.Produtos
                .Include(p => p.Fornecedor)
                .Where(p => p.Ativo)
                .ToListAsync();
        }

        public async Task<Produto?> GetByIdAsync(int id)
        {
            return await _context.Produtos
                .Include(p => p.Fornecedor)
                .Include(p => p.Movimentacoes)
                .FirstOrDefaultAsync(p => p.Id == id && p.Ativo);
        }

        public async Task<Produto?> GetByCodigoBarrasAsync(string codigoBarras)
        {
            return await _context.Produtos
                .Include(p => p.Fornecedor)
                .FirstOrDefaultAsync(p => p.CodigoBarras == codigoBarras && p.Ativo);
        }

        public async Task<IEnumerable<Produto>> GetByFornecedorAsync(int fornecedorId)
        {
            return await _context.Produtos
                .Include(p => p.Fornecedor)
                .Where(p => p.FornecedorId == fornecedorId && p.Ativo)
                .ToListAsync();
        }

        public async Task<IEnumerable<Produto>> GetEstoqueBaixoAsync()
        {
            return await _context.Produtos
                .Include(p => p.Fornecedor)
                .Where(p => p.Ativo && p.QuantidadeEstoque <= p.EstoqueMinimo && p.QuantidadeEstoque > 0)
                .ToListAsync();
        }

        public async Task<IEnumerable<Produto>> GetEmFaltaAsync()
        {
            return await _context.Produtos
                .Include(p => p.Fornecedor)
                .Where(p => p.Ativo && p.QuantidadeEstoque == 0)
                .ToListAsync();
        }

        public async Task<Produto> AddAsync(Produto produto)
        {
            produto.DataCadastro = DateTime.Now;
            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();
            return produto;
        }

        public async Task<Produto> UpdateAsync(Produto produto)
        {
            produto.DataAtualizacao = DateTime.Now;
            _context.Entry(produto).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return produto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null)
                return false;

            produto.Ativo = false;
            produto.DataAtualizacao = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Produtos.AnyAsync(p => p.Id == id && p.Ativo);
        }

        public async Task<int> GetTotalCountAsync()
        {
            return await _context.Produtos.CountAsync(p => p.Ativo);
        }
    }
}
