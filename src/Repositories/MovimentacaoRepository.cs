using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Config;
using SistemaEstoque.Models;

namespace SistemaEstoque.Repositories
{
    public class MovimentacaoRepository : IMovimentacaoRepository
    {
        private readonly ApplicationDbContext _context;

        public MovimentacaoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Movimentacao>> GetAllAsync()
        {
            return await _context.Movimentacoes
                .Include(m => m.Produto)
                .OrderByDescending(m => m.DataMovimentacao)
                .ToListAsync();
        }

        public async Task<Movimentacao?> GetByIdAsync(int id)
        {
            return await _context.Movimentacoes
                .Include(m => m.Produto)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Movimentacao>> GetByProdutoAsync(int produtoId)
        {
            return await _context.Movimentacoes
                .Include(m => m.Produto)
                .Where(m => m.ProdutoId == produtoId)
                .OrderByDescending(m => m.DataMovimentacao)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movimentacao>> GetByPeriodoAsync(DateTime inicio, DateTime fim)
        {
            return await _context.Movimentacoes
                .Include(m => m.Produto)
                .Where(m => m.DataMovimentacao >= inicio && m.DataMovimentacao <= fim)
                .OrderByDescending(m => m.DataMovimentacao)
                .ToListAsync();
        }

        public async Task<Movimentacao> AddAsync(Movimentacao movimentacao)
        {
            movimentacao.DataMovimentacao = DateTime.Now;
            _context.Movimentacoes.Add(movimentacao);
            await _context.SaveChangesAsync();
            return movimentacao;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var movimentacao = await _context.Movimentacoes.FindAsync(id);
            if (movimentacao == null)
                return false;

            _context.Movimentacoes.Remove(movimentacao);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetTotalEntradasByPeriodoAsync(DateTime inicio, DateTime fim)
        {
            return await _context.Movimentacoes
                .Where(m => m.DataMovimentacao >= inicio && m.DataMovimentacao <= fim && m.Tipo == TipoMovimentacao.Entrada)
                .SumAsync(m => m.Quantidade);
        }

        public async Task<int> GetTotalSaidasByPeriodoAsync(DateTime inicio, DateTime fim)
        {
            return await _context.Movimentacoes
                .Where(m => m.DataMovimentacao >= inicio && m.DataMovimentacao <= fim && m.Tipo == TipoMovimentacao.Saida)
                .SumAsync(m => m.Quantidade);
        }

        public async Task<decimal> GetValorTotalEntradasByPeriodoAsync(DateTime inicio, DateTime fim)
        {
            return await _context.Movimentacoes
                .Where(m => m.DataMovimentacao >= inicio && m.DataMovimentacao <= fim && m.Tipo == TipoMovimentacao.Entrada)
                .SumAsync(m => m.ValorTotal);
        }

        public async Task<decimal> GetValorTotalSaidasByPeriodoAsync(DateTime inicio, DateTime fim)
        {
            return await _context.Movimentacoes
                .Where(m => m.DataMovimentacao >= inicio && m.DataMovimentacao <= fim && m.Tipo == TipoMovimentacao.Saida)
                .SumAsync(m => m.ValorTotal);
        }
    }
}
