using SistemaEstoque.DTOs;
using SistemaEstoque.Models;
using SistemaEstoque.Repositories;
using SistemaEstoque.Events;

namespace SistemaEstoque.Services
{
    public class EstoqueService
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly IMovimentacaoRepository _movimentacaoRepository;
        private readonly IEventPublisher _eventPublisher;

        public EstoqueService(
            IProdutoRepository produtoRepository,
            IMovimentacaoRepository movimentacaoRepository,
            IEventPublisher eventPublisher)
        {
            _produtoRepository = produtoRepository;
            _movimentacaoRepository = movimentacaoRepository;
            _eventPublisher = eventPublisher;
        }

        public async Task<MovimentacaoDTO> RegistrarMovimentacaoAsync(CreateMovimentacaoDTO createDto)
        {
            var produto = await _produtoRepository.GetByIdAsync(createDto.ProdutoId);
            if (produto == null)
                throw new ArgumentException("Produto não encontrado");

            // Validar quantidade para saída
            if (createDto.Tipo == TipoMovimentacao.Saida && produto.QuantidadeEstoque < createDto.Quantidade)
                throw new InvalidOperationException("Quantidade insuficiente em estoque");

            // Atualizar estoque
            if (createDto.Tipo == TipoMovimentacao.Entrada)
                produto.QuantidadeEstoque += createDto.Quantidade;
            else
                produto.QuantidadeEstoque -= createDto.Quantidade;

            await _produtoRepository.UpdateAsync(produto);

            // Registrar movimentação
            var movimentacao = new Movimentacao
            {
                ProdutoId = createDto.ProdutoId,
                Tipo = createDto.Tipo,
                Quantidade = createDto.Quantidade,
                ValorUnitario = createDto.ValorUnitario,
                Observacao = createDto.Observacao,
                UsuarioNome = createDto.UsuarioNome ?? "Sistema"
            };

            var created = await _movimentacaoRepository.AddAsync(movimentacao);

            // Verificar se atingiu estoque mínimo
            if (produto.QuantidadeEstoque <= produto.EstoqueMinimo)
            {
                await _eventPublisher.PublishEstoqueMinimoEventAsync(new EstoqueMinimoEvent
                {
                    ProdutoId = produto.Id,
                    ProdutoNome = produto.Nome,
                    QuantidadeAtual = produto.QuantidadeEstoque,
                    EstoqueMinimo = produto.EstoqueMinimo,
                    DataEvento = DateTime.Now
                });
            }

            return MapToDTO(created);
        }

        public async Task<IEnumerable<MovimentacaoDTO>> GetMovimentacoesByProdutoAsync(int produtoId)
        {
            var movimentacoes = await _movimentacaoRepository.GetByProdutoAsync(produtoId);
            return movimentacoes.Select(MapToDTO);
        }

        public async Task<IEnumerable<MovimentacaoDTO>> GetMovimentacoesByPeriodoAsync(DateTime inicio, DateTime fim)
        {
            var movimentacoes = await _movimentacaoRepository.GetByPeriodoAsync(inicio, fim);
            return movimentacoes.Select(MapToDTO);
        }

        public async Task<ResumoEstoqueDTO> GetResumoEstoqueAsync()
        {
            var produtos = await _produtoRepository.GetAllAsync();
            var produtosList = produtos.ToList();

            var produtosEstoqueBaixo = produtosList.Where(p => p.QuantidadeEstoque <= p.EstoqueMinimo && p.QuantidadeEstoque > 0).ToList();
            var produtosEmFalta = produtosList.Where(p => p.QuantidadeEstoque == 0).ToList();

            return new ResumoEstoqueDTO
            {
                TotalProdutos = produtosList.Count,
                TotalItensEmEstoque = produtosList.Sum(p => p.QuantidadeEstoque),
                ValorTotalEstoque = produtosList.Sum(p => p.QuantidadeEstoque * p.PrecoCusto),
                ProdutosComEstoqueBaixo = produtosEstoqueBaixo.Count,
                ProdutosEmFalta = produtosEmFalta.Count,
                ProdutosEstoqueBaixo = produtosEstoqueBaixo.Select(MapToProdutoDTO).ToList()
            };
        }

        private MovimentacaoDTO MapToDTO(Movimentacao movimentacao)
        {
            return new MovimentacaoDTO
            {
                Id = movimentacao.Id,
                ProdutoId = movimentacao.ProdutoId,
                ProdutoNome = movimentacao.Produto?.Nome,
                Tipo = movimentacao.Tipo,
                Quantidade = movimentacao.Quantidade,
                ValorUnitario = movimentacao.ValorUnitario,
                ValorTotal = movimentacao.ValorTotal,
                Observacao = movimentacao.Observacao,
                DataMovimentacao = movimentacao.DataMovimentacao,
                UsuarioNome = movimentacao.UsuarioNome
            };
        }

        private ProdutoDTO MapToProdutoDTO(Produto produto)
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
