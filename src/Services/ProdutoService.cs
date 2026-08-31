using SistemaEstoque.DTOs;
using SistemaEstoque.Models;
using SistemaEstoque.Repositories;

namespace SistemaEstoque.Services
{
    public class ProdutoService
    {
        private readonly IProdutoRepository _produtoRepository;

        public ProdutoService(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public async Task<IEnumerable<ProdutoDTO>> GetAllAsync()
        {
            var produtos = await _produtoRepository.GetAllAsync();
            return produtos.Select(MapToDTO);
        }

        public async Task<ProdutoDTO?> GetByIdAsync(int id)
        {
            var produto = await _produtoRepository.GetByIdAsync(id);
            return produto != null ? MapToDTO(produto) : null;
        }

        public async Task<ProdutoDTO> CreateAsync(CreateProdutoDTO createDto)
        {
            var produto = new Produto
            {
                Nome = createDto.Nome,
                Descricao = createDto.Descricao,
                CodigoBarras = createDto.CodigoBarras,
                PrecoCusto = createDto.PrecoCusto,
                PrecoVenda = createDto.PrecoVenda,
                QuantidadeEstoque = createDto.QuantidadeEstoque,
                EstoqueMinimo = createDto.EstoqueMinimo,
                FornecedorId = createDto.FornecedorId
            };

            var created = await _produtoRepository.AddAsync(produto);
            return MapToDTO(created);
        }

        public async Task<ProdutoDTO?> UpdateAsync(int id, UpdateProdutoDTO updateDto)
        {
            var produto = await _produtoRepository.GetByIdAsync(id);
            if (produto == null)
                return null;

            if (updateDto.Nome != null) produto.Nome = updateDto.Nome;
            if (updateDto.Descricao != null) produto.Descricao = updateDto.Descricao;
            if (updateDto.PrecoCusto.HasValue) produto.PrecoCusto = updateDto.PrecoCusto.Value;
            if (updateDto.PrecoVenda.HasValue) produto.PrecoVenda = updateDto.PrecoVenda.Value;
            if (updateDto.EstoqueMinimo.HasValue) produto.EstoqueMinimo = updateDto.EstoqueMinimo.Value;
            if (updateDto.FornecedorId.HasValue) produto.FornecedorId = updateDto.FornecedorId.Value;

            var updated = await _produtoRepository.UpdateAsync(produto);
            return MapToDTO(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _produtoRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<ProdutoDTO>> GetEstoqueBaixoAsync()
        {
            var produtos = await _produtoRepository.GetEstoqueBaixoAsync();
            return produtos.Select(MapToDTO);
        }

        public async Task<IEnumerable<ProdutoDTO>> GetEmFaltaAsync()
        {
            var produtos = await _produtoRepository.GetEmFaltaAsync();
            return produtos.Select(MapToDTO);
        }

        private ProdutoDTO MapToDTO(Produto produto)
        {
            return new ProdutoDTO
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Descricao = produto.Descricao,
                CodigoBarras = produto.CodigoBarras,
                PrecoCusto = produto.PrecoCusto,
                PrecoVenda = produto.PrecoVenda,
                QuantidadeEstoque = produto.QuantidadeEstoque,
                EstoqueMinimo = produto.EstoqueMinimo,
                FornecedorId = produto.FornecedorId,
                FornecedorNome = produto.Fornecedor?.Nome,
                EstoqueBaixo = produto.QuantidadeEstoque <= produto.EstoqueMinimo
            };
        }
    }
}
