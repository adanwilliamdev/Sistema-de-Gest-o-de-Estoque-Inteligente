using SistemaEstoque.Models;

namespace SistemaEstoque.Repositories
{
    public interface IProdutoRepository
    {
        Task<IEnumerable<Produto>> GetAllAsync();
        Task<Produto?> GetByIdAsync(int id);
        Task<Produto?> GetByCodigoBarrasAsync(string codigoBarras);
        Task<IEnumerable<Produto>> GetByFornecedorAsync(int fornecedorId);
        Task<IEnumerable<Produto>> GetEstoqueBaixoAsync();
        Task<IEnumerable<Produto>> GetEmFaltaAsync();
        Task<Produto> AddAsync(Produto produto);
        Task<Produto> UpdateAsync(Produto produto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<int> GetTotalCountAsync();
    }
}
