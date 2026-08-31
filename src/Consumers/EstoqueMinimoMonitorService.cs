using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Config;
using SistemaEstoque.Events;
using SistemaEstoque.Models;

namespace SistemaEstoque.Consumers
{
    public class EstoqueMinimoMonitorService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IEventPublisher _eventPublisher;

        public EstoqueMinimoMonitorService(
            IServiceProvider serviceProvider,
            IEventPublisher eventPublisher)
        {
            _serviceProvider = serviceProvider;
            _eventPublisher = eventPublisher;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await MonitorEstoqueMinimoAsync();

                // Verificar a cada 5 minutos
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        private async Task MonitorEstoqueMinimoAsync()
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var produtosBaixoEstoque = await context.Produtos
                    .Where(p => p.Ativo && p.QuantidadeEstoque <= p.EstoqueMinimo)
                    .ToListAsync();

                foreach (var produto in produtosBaixoEstoque)
                {
                    var evento = new EstoqueMinimoEvent
                    {
                        ProdutoId = produto.Id,
                        ProdutoNome = produto.Nome,
                        QuantidadeAtual = produto.QuantidadeEstoque,
                        EstoqueMinimo = produto.EstoqueMinimo,
                        DataEvento = DateTime.Now
                    };

                    await _eventPublisher.PublishEstoqueMinimoEventAsync(evento);
                    Console.WriteLine($"[ℹ] Monitor: Produto {produto.Nome} está com estoque baixo");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[✗] Erro no monitor de estoque: {ex.Message}");
            }
        }
    }
}
