using System.Text;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using SistemaEstoque.Config;
using SistemaEstoque.Events;

namespace SistemaEstoque.Consumers
{
    public class RabbitMQConsumerService : BackgroundService
    {
        private readonly RabbitMQConfig _config;
        private readonly ILogger<RabbitMQConsumerService> _logger;
        private IConnection? _connection;
        private IModel? _channel;

        public RabbitMQConsumerService(IOptions<RabbitMQConfig> config, ILogger<RabbitMQConsumerService> logger)
        {
            _config = config.Value;
            _logger = logger;
        }

        // BUG CORRIGIDO: a conexão com o RabbitMQ era criada de forma síncrona
        // e sem tratamento de erro no construtor do BackgroundService, o que
        // travava a subida de toda a aplicação caso o broker não estivesse
        // disponível no momento exato do "dotnet run"/"docker-compose up".
        // Agora a conexão é estabelecida em StartAsync, com retentativas, e
        // uma falha aqui apenas desativa o consumo de eventos (com log de
        // erro), sem derrubar a API.
        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            var factory = new ConnectionFactory
            {
                HostName = _config.HostName,
                UserName = _config.UserName,
                Password = _config.Password,
                Port = _config.Port
            };

            const int maxTentativas = 5;
            for (var tentativa = 1; tentativa <= maxTentativas; tentativa++)
            {
                try
                {
                    _connection = factory.CreateConnection();
                    _channel = _connection.CreateModel();

                    _channel.ExchangeDeclare(exchange: _config.ExchangeName, type: ExchangeType.Direct);
                    _channel.QueueDeclare(queue: _config.QueueName, durable: false, exclusive: false, autoDelete: false);
                    _channel.QueueBind(queue: _config.QueueName, exchange: _config.ExchangeName, routingKey: _config.RoutingKey);
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        "Não foi possível conectar o consumer ao RabbitMQ (tentativa {Tentativa}/{Max}): {Erro}",
                        tentativa, maxTentativas, ex.Message);

                    if (tentativa == maxTentativas)
                    {
                        _logger.LogError(
                            "Consumer do RabbitMQ desativado: broker indisponível após {Max} tentativas.",
                            maxTentativas);
                        await base.StartAsync(cancellationToken);
                        return;
                    }

                    await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);
                }
            }

            await base.StartAsync(cancellationToken);
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (_channel == null)
            {
                // RabbitMQ indisponível na inicialização: nada a consumir.
                return Task.CompletedTask;
            }

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                try
                {
                    var eventData = JsonConvert.DeserializeObject<EstoqueMinimoEvent>(message);
                    if (eventData != null)
                    {
                        ProcessEvent(eventData);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "[✗] Erro ao processar mensagem do RabbitMQ");
                }

                _channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
            };

            _channel.BasicConsume(queue: _config.QueueName, autoAck: false, consumer: consumer);

            return Task.CompletedTask;
        }

        private void ProcessEvent(EstoqueMinimoEvent eventData)
        {
            _logger.LogInformation("[📨] Evento recebido: {TipoEvento}", eventData.TipoEvento);
            _logger.LogInformation(
                "    Produto: {Produto} (ID: {ProdutoId}) | Estoque atual: {Atual} | Mínimo: {Minimo} | Data: {Data:dd/MM/yyyy HH:mm:ss}",
                eventData.ProdutoNome, eventData.ProdutoId, eventData.QuantidadeAtual, eventData.EstoqueMinimo, eventData.DataEvento);

            // Simulação de envio de notificação (e-mail).
            _logger.LogInformation(
                "📧 [NOTIFICAÇÃO] Produto {Produto} atingiu o estoque mínimo! Estoque atual: {Atual} (Mínimo: {Minimo}). " +
                "Um e-mail seria enviado aos responsáveis.",
                eventData.ProdutoNome, eventData.QuantidadeAtual, eventData.EstoqueMinimo);
        }

        public override void Dispose()
        {
            _channel?.Close();
            _connection?.Close();
            base.Dispose();
        }
    }
}
