using SistemaEstoque.DTOs;
using SistemaEstoque.Repositories;
using SistemaEstoque.Models;

namespace SistemaEstoque.Services
{
    public class RelatorioService
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly IMovimentacaoRepository _movimentacaoRepository;

        public RelatorioService(
            IProdutoRepository produtoRepository,
            IMovimentacaoRepository movimentacaoRepository)
        {
            _produtoRepository = produtoRepository;
            _movimentacaoRepository = movimentacaoRepository;
        }

        public async Task<IEnumerable<RelatorioEstoqueDTO>> GetRelatorioEstoqueAsync()
        {
            var produtos = await _produtoRepository.GetAllAsync();
            var produtosList = produtos.ToList();

            return produtosList.Select(p => new RelatorioEstoqueDTO
            {
                ProdutoId = p.Id,
                ProdutoNome = p.Nome,
                QuantidadeAtual = p.QuantidadeEstoque,
                EstoqueMinimo = p.EstoqueMinimo,
                Status = p.QuantidadeEstoque == 0 ? "Em Falta" :
                        p.QuantidadeEstoque <= p.EstoqueMinimo ? "Estoque Baixo" : "Normal",
                ValorTotalEstoque = p.QuantidadeEstoque * p.PrecoCusto
            });
        }

        public async Task<RelatorioMovimentacaoDTO> GetRelatorioMovimentacaoAsync(DateTime inicio, DateTime fim)
        {
            var movimentacoes = await _movimentacaoRepository.GetByPeriodoAsync(inicio, fim);
            var movimentacoesList = movimentacoes.ToList();

            var totalEntradas = await _movimentacaoRepository.GetTotalEntradasByPeriodoAsync(inicio, fim);
            var totalSaidas = await _movimentacaoRepository.GetTotalSaidasByPeriodoAsync(inicio, fim);
            var valorEntradas = await _movimentacaoRepository.GetValorTotalEntradasByPeriodoAsync(inicio, fim);
            var valorSaidas = await _movimentacaoRepository.GetValorTotalSaidasByPeriodoAsync(inicio, fim);

            return new RelatorioMovimentacaoDTO
            {
                TotalEntradas = totalEntradas,
                TotalSaidas = totalSaidas,
                ValorTotalEntradas = valorEntradas,
                ValorTotalSaidas = valorSaidas,
                DataInicio = inicio,
                DataFim = fim,
                Movimentacoes = movimentacoesList.Select(m => new MovimentacaoDTO
                {
                    Id = m.Id,
                    ProdutoId = m.ProdutoId,
                    ProdutoNome = m.Produto?.Nome,
                    Tipo = m.Tipo,
                    Quantidade = m.Quantidade,
                    ValorUnitario = m.ValorUnitario,
                    ValorTotal = m.ValorTotal,
                    Observacao = m.Observacao,
                    DataMovimentacao = m.DataMovimentacao,
                    UsuarioNome = m.UsuarioNome
                }).ToList()
            };
        }
    }
}
