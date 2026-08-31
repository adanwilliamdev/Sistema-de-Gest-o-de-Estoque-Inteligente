using SistemaEstoque.Models;

namespace SistemaEstoque.Repositories
{
    public interface IMovimentacaoRepository
    {
        Task<IEnumerable<Movimentacao>> GetAllAsync();
        Task<Movimentacao?> GetByIdAsync(int id);
        Task<IEnumerable<Movimentacao>> GetByProdutoAsync(int produtoId);
        Task<IEnumerable<Movimentacao>> GetByPeriodoAsync(DateTime inicio, DateTime fim);
        Task<Movimentacao> AddAsync(Movimentacao movimentacao);
        Task<bool> DeleteAsync(int id);
        Task<int> GetTotalEntradasByPeriodoAsync(DateTime inicio, DateTime fim);
        Task<int> GetTotalSaidasByPeriodoAsync(DateTime inicio, DateTime fim);
        Task<decimal> GetValorTotalEntradasByPeriodoAsync(DateTime inicio, DateTime fim);
        Task<decimal> GetValorTotalSaidasByPeriodoAsync(DateTime inicio, DateTime fim);
    }
}
