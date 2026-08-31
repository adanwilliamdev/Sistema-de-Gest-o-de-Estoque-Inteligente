using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Config;
using SistemaEstoque.Models;

namespace SistemaEstoque.Repositories
{
    public class FornecedorRepository : IFornecedorRepository
    {
        private readonly ApplicationDbContext _context;

        public FornecedorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Fornecedor>> GetAllAsync()
        {
            return await _context.Fornecedores
                .Where(f => f.Ativo)
                .OrderBy(f => f.Nome)
                .ToListAsync();
        }

        public async Task<Fornecedor?> GetByIdAsync(int id)
        {
            return await _context.Fornecedores
                .Include(f => f.Produtos)
                .FirstOrDefaultAsync(f => f.Id == id && f.Ativo);
        }

        public async Task<Fornecedor?> GetByCnpjAsync(string cnpj)
        {
            return await _context.Fornecedores
                .FirstOrDefaultAsync(f => f.Cnpj == cnpj && f.Ativo);
        }

        public async Task<Fornecedor> AddAsync(Fornecedor fornecedor)
        {
            fornecedor.DataCadastro = DateTime.Now;
            _context.Fornecedores.Add(fornecedor);
            await _context.SaveChangesAsync();
            return fornecedor;
        }

        public async Task<Fornecedor> UpdateAsync(Fornecedor fornecedor)
        {
            _context.Entry(fornecedor).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return fornecedor;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var fornecedor = await _context.Fornecedores.FindAsync(id);
            if (fornecedor == null)
                return false;

            fornecedor.Ativo = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Fornecedores.AnyAsync(f => f.Id == id && f.Ativo);
        }

        public async Task<int> GetTotalCountAsync()
        {
            return await _context.Fornecedores.CountAsync(f => f.Ativo);
        }
    }
}
