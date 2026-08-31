using System.Text;
using Newtonsoft.Json;
using RabbitMQ.Client;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using SistemaEstoque.Config;

namespace SistemaEstoque.Events
{
    public class EventPublisher : IEventPublisher, IDisposable
    {
        private readonly RabbitMQConfig _config;
        private readonly ILogger<EventPublisher> _logger;
        private IConnection? _connection;
        private IModel? _channel;
        private bool _disposed;

        public EventPublisher(IOptions<RabbitMQConfig> config, ILogger<EventPublisher> logger)
        {
            _config = config.Value;
            _logger = logger;

            // BUG CORRIGIDO: antes a conexão com o RabbitMQ era aberta de forma
            // síncrona e sem tratamento de erro dentro do construtor. Como esta
            // classe (e o RabbitMQConsumerService) é resolvida na subida da
            // aplicação, qualquer instabilidade momentânea do broker (ex.: ainda
            // subindo no docker-compose) derrubava a API inteira. Agora a conexão
            // é tentada com retentativas e, se ainda assim falhar, a aplicação
            // continua no ar: a publicação de eventos é apenas logada como erro,
            // em vez de travar toda a API por causa do RabbitMQ.
            TryConnect();
        }

        private void TryConnect(int maxTentativas = 5)
        {
            var factory = new ConnectionFactory
            {
                HostName = _config.HostName,
                UserName = _config.UserName,
                Password = _config.Password,
                Port = _config.Port
            };

            for (var tentativa = 1; tentativa <= maxTentativas; tentativa++)
            {
                try
                {
                    _connection = factory.CreateConnection();
                    _channel = _connection.CreateModel();

                    _channel.ExchangeDeclare(exchange: _config.ExchangeName, type: ExchangeType.Direct);
                    _channel.QueueDeclare(queue: _config.QueueName, durable: false, exclusive: false, autoDelete: false);
                    _channel.QueueBind(queue: _config.QueueName, exchange: _config.ExchangeName, routingKey: _config.RoutingKey);
                    return;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        "Não foi possível conectar ao RabbitMQ (tentativa {Tentativa}/{Max}): {Erro}",
                        tentativa, maxTentativas, ex.Message);

                    if (tentativa == maxTentativas)
                    {
                        _logger.LogError(
                            "RabbitMQ indisponível após {Max} tentativas. A API continuará funcionando, " +
                            "mas eventos de estoque mínimo não serão publicados até a conexão ser restabelecida.",
                            maxTentativas);
                        return;
                    }

                    Thread.Sleep(TimeSpan.FromSeconds(3));
                }
            }
        }

        public Task PublishEstoqueMinimoEventAsync(EstoqueMinimoEvent eventData)
        {
            if (_channel == null || _channel.IsClosed)
            {
                _logger.LogWarning(
                    "Evento de estoque mínimo não publicado (sem conexão ativa com o RabbitMQ): Produto {Produto}",
                    eventData.ProdutoNome);
                return Task.CompletedTask;
            }

            try
            {
                var json = JsonConvert.SerializeObject(eventData);
                var body = Encoding.UTF8.GetBytes(json);

                var properties = _channel.CreateBasicProperties();
                properties.Persistent = true;
                properties.ContentType = "application/json";
                properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());

                _channel.BasicPublish(
                    exchange: _config.ExchangeName,
                    routingKey: _config.RoutingKey,
                    basicProperties: properties,
                    body: body);

                _logger.LogInformation(
                    "[✓] Evento publicado: {TipoEvento} - Produto: {Produto}",
                    eventData.TipoEvento, eventData.ProdutoNome);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[✗] Erro ao publicar evento para o produto {Produto}", eventData.ProdutoNome);
            }

            return Task.CompletedTask;
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _channel?.Close();
                _connection?.Close();
                _disposed = true;
            }
        }
    }
}
