using SistemaEstoque.Models;

namespace SistemaEstoque.Repositories
{
    public interface IFornecedorRepository
    {
        Task<IEnumerable<Fornecedor>> GetAllAsync();
        Task<Fornecedor?> GetByIdAsync(int id);
        Task<Fornecedor?> GetByCnpjAsync(string cnpj);
        Task<Fornecedor> AddAsync(Fornecedor fornecedor);
        Task<Fornecedor> UpdateAsync(Fornecedor fornecedor);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<int> GetTotalCountAsync();
    }
}
