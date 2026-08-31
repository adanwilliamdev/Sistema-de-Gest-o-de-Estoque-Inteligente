using SistemaEstoque.DTOs;
using SistemaEstoque.Models;
using SistemaEstoque.Repositories;

namespace SistemaEstoque.Services
{
    public class FornecedorService
    {
        private readonly IFornecedorRepository _fornecedorRepository;

        public FornecedorService(IFornecedorRepository fornecedorRepository)
        {
            _fornecedorRepository = fornecedorRepository;
        }

        public async Task<IEnumerable<FornecedorDTO>> GetAllAsync()
        {
            var fornecedores = await _fornecedorRepository.GetAllAsync();
            return fornecedores.Select(MapToDTO);
        }

        public async Task<FornecedorDTO?> GetByIdAsync(int id)
        {
            var fornecedor = await _fornecedorRepository.GetByIdAsync(id);
            return fornecedor != null ? MapToDTO(fornecedor) : null;
        }

        public async Task<FornecedorDTO> CreateAsync(CreateFornecedorDTO createDto)
        {
            var fornecedor = new Fornecedor
            {
                Nome = createDto.Nome,
                Endereco = createDto.Endereco,
                Telefone = createDto.Telefone,
                Email = createDto.Email,
                Cnpj = createDto.Cnpj
            };

            var created = await _fornecedorRepository.AddAsync(fornecedor);
            return MapToDTO(created);
        }

        public async Task<FornecedorDTO?> UpdateAsync(int id, UpdateFornecedorDTO updateDto)
        {
            var fornecedor = await _fornecedorRepository.GetByIdAsync(id);
            if (fornecedor == null)
                return null;

            if (updateDto.Nome != null) fornecedor.Nome = updateDto.Nome;
            if (updateDto.Endereco != null) fornecedor.Endereco = updateDto.Endereco;
            if (updateDto.Telefone != null) fornecedor.Telefone = updateDto.Telefone;
            if (updateDto.Email != null) fornecedor.Email = updateDto.Email;
            if (updateDto.Cnpj != null) fornecedor.Cnpj = updateDto.Cnpj;

            var updated = await _fornecedorRepository.UpdateAsync(fornecedor);
            return MapToDTO(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _fornecedorRepository.DeleteAsync(id);
        }

        private FornecedorDTO MapToDTO(Fornecedor fornecedor)
        {
            return new FornecedorDTO
            {
                Id = fornecedor.Id,
                Nome = fornecedor.Nome,
                Endereco = fornecedor.Endereco,
                Telefone = fornecedor.Telefone,
                Email = fornecedor.Email,
                Cnpj = fornecedor.Cnpj,
                TotalProdutos = fornecedor.Produtos?.Count(p => p.Ativo) ?? 0
            };
        }
    }
}
