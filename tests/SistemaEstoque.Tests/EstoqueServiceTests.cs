using Moq;
using SistemaEstoque.DTOs;
using SistemaEstoque.Events;
using SistemaEstoque.Models;
using SistemaEstoque.Repositories;
using SistemaEstoque.Services;
using Xunit;

namespace SistemaEstoque.Tests
{
    public class EstoqueServiceTests
    {
        private static Produto CriarProduto(int quantidade, int minimo) => new Produto
        {
            Id = 1,
            Nome = "Produto Teste",
            CodigoBarras = "0000000000001",
            PrecoCusto = 10m,
            PrecoVenda = 15m,
            QuantidadeEstoque = quantidade,
            EstoqueMinimo = minimo,
            FornecedorId = 1
        };

        [Fact]
        public async Task RegistrarMovimentacao_Entrada_DeveAumentarEstoque()
        {
            var produto = CriarProduto(quantidade: 50, minimo: 10);

            var produtoRepo = new Mock<IProdutoRepository>();
            produtoRepo.Setup(r => r.GetByIdAsync(produto.Id)).ReturnsAsync(produto);
            produtoRepo.Setup(r => r.UpdateAsync(It.IsAny<Produto>())).ReturnsAsync((Produto p) => p);

            var movimentacaoRepo = new Mock<IMovimentacaoRepository>();
            movimentacaoRepo
                .Setup(r => r.AddAsync(It.IsAny<Movimentacao>()))
                .ReturnsAsync((Movimentacao m) => { m.Id = 1; return m; });

            var eventPublisher = new Mock<IEventPublisher>();

            var service = new EstoqueService(produtoRepo.Object, movimentacaoRepo.Object, eventPublisher.Object);

            var dto = new CreateMovimentacaoDTO
            {
                ProdutoId = produto.Id,
                Tipo = TipoMovimentacao.Entrada,
                Quantidade = 20,
                ValorUnitario = 10m
            };

            var resultado = await service.RegistrarMovimentacaoAsync(dto);

            Assert.Equal(70, produto.QuantidadeEstoque);
            Assert.Equal(TipoMovimentacao.Entrada, resultado.Tipo);
            eventPublisher.Verify(
                p => p.PublishEstoqueMinimoEventAsync(It.IsAny<EstoqueMinimoEvent>()),
                Times.Never);
        }

        [Fact]
        public async Task RegistrarMovimentacao_SaidaMaiorQueEstoque_DeveLancarExcecao()
        {
            var produto = CriarProduto(quantidade: 5, minimo: 10);

            var produtoRepo = new Mock<IProdutoRepository>();
            produtoRepo.Setup(r => r.GetByIdAsync(produto.Id)).ReturnsAsync(produto);

            var movimentacaoRepo = new Mock<IMovimentacaoRepository>();
            var eventPublisher = new Mock<IEventPublisher>();

            var service = new EstoqueService(produtoRepo.Object, movimentacaoRepo.Object, eventPublisher.Object);

            var dto = new CreateMovimentacaoDTO
            {
                ProdutoId = produto.Id,
                Tipo = TipoMovimentacao.Saida,
                Quantidade = 100,
                ValorUnitario = 10m
            };

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.RegistrarMovimentacaoAsync(dto));

            // Nenhuma movimentação deve ser persistida quando a validação falha.
            movimentacaoRepo.Verify(r => r.AddAsync(It.IsAny<Movimentacao>()), Times.Never);
        }

        [Fact]
        public async Task RegistrarMovimentacao_ProdutoInexistente_DeveLancarArgumentException()
        {
            var produtoRepo = new Mock<IProdutoRepository>();
            produtoRepo.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Produto?)null);

            var movimentacaoRepo = new Mock<IMovimentacaoRepository>();
            var eventPublisher = new Mock<IEventPublisher>();

            var service = new EstoqueService(produtoRepo.Object, movimentacaoRepo.Object, eventPublisher.Object);

            var dto = new CreateMovimentacaoDTO
            {
                ProdutoId = 999,
                Tipo = TipoMovimentacao.Entrada,
                Quantidade = 10,
                ValorUnitario = 10m
            };

            await Assert.ThrowsAsync<ArgumentException>(() => service.RegistrarMovimentacaoAsync(dto));
        }

        [Fact]
        public async Task RegistrarMovimentacao_SaidaAtingindoEstoqueMinimo_DevePublicarEvento()
        {
            var produto = CriarProduto(quantidade: 15, minimo: 10);

            var produtoRepo = new Mock<IProdutoRepository>();
            produtoRepo.Setup(r => r.GetByIdAsync(produto.Id)).ReturnsAsync(produto);
            produtoRepo.Setup(r => r.UpdateAsync(It.IsAny<Produto>())).ReturnsAsync((Produto p) => p);

            var movimentacaoRepo = new Mock<IMovimentacaoRepository>();
            movimentacaoRepo
                .Setup(r => r.AddAsync(It.IsAny<Movimentacao>()))
                .ReturnsAsync((Movimentacao m) => { m.Id = 1; return m; });

            var eventPublisher = new Mock<IEventPublisher>();
            eventPublisher
                .Setup(p => p.PublishEstoqueMinimoEventAsync(It.IsAny<EstoqueMinimoEvent>()))
                .Returns(Task.CompletedTask);

            var service = new EstoqueService(produtoRepo.Object, movimentacaoRepo.Object, eventPublisher.Object);

            var dto = new CreateMovimentacaoDTO
            {
                ProdutoId = produto.Id,
                Tipo = TipoMovimentacao.Saida,
                Quantidade = 10, // 15 - 10 = 5, abaixo do mínimo de 10
                ValorUnitario = 10m
            };

            await service.RegistrarMovimentacaoAsync(dto);

            Assert.Equal(5, produto.QuantidadeEstoque);
            eventPublisher.Verify(
                p => p.PublishEstoqueMinimoEventAsync(It.Is<EstoqueMinimoEvent>(e =>
                    e.ProdutoId == produto.Id && e.QuantidadeAtual == 5)),
                Times.Once);
        }

        [Fact]
        public async Task GetResumoEstoqueAsync_DeveClassificarProdutosCorretamente()
        {
            var produtos = new List<Produto>
            {
                CriarProduto(quantidade: 100, minimo: 20), // normal
                CriarProduto(quantidade: 5, minimo: 10),   // estoque baixo
                CriarProduto(quantidade: 0, minimo: 10),   // em falta
            };
            produtos[0].Id = 1;
            produtos[1].Id = 2;
            produtos[2].Id = 3;

            var produtoRepo = new Mock<IProdutoRepository>();
            produtoRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(produtos);

            var movimentacaoRepo = new Mock<IMovimentacaoRepository>();
            var eventPublisher = new Mock<IEventPublisher>();

            var service = new EstoqueService(produtoRepo.Object, movimentacaoRepo.Object, eventPublisher.Object);

            var resumo = await service.GetResumoEstoqueAsync();

            Assert.Equal(3, resumo.TotalProdutos);
            Assert.Equal(1, resumo.ProdutosComEstoqueBaixo);
            Assert.Equal(1, resumo.ProdutosEmFalta);
        }
    }
}
