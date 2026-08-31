using System.Text;
using Newtonsoft.Json;
using RabbitMQ.Client;
using Microsoft.Extensions.Options;
using SistemaEstoque.Config;

namespace SistemaEstoque.Events
{
    public class EventPublisher : IDisposable
    {
        private readonly RabbitMQConfig _config;
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private bool _disposed;

        public EventPublisher(IOptions<RabbitMQConfig> config)
        {
            _config = config.Value;
            
            var factory = new ConnectionFactory
            {
                HostName = _config.HostName,
                UserName = _config.UserName,
                Password = _config.Password,
                Port = _config.Port
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            // Declarar exchange e fila
            _channel.ExchangeDeclare(exchange: _config.ExchangeName, type: ExchangeType.Direct);
            _channel.QueueDeclare(queue: _config.QueueName, durable: false, exclusive: false, autoDelete: false);
            _channel.QueueBind(queue: _config.QueueName, exchange: _config.ExchangeName, routingKey: _config.RoutingKey);
        }

        public async Task PublishEstoqueMinimoEventAsync(EstoqueMinimoEvent eventData)
        {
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

                Console.WriteLine($"[✓] Evento publicado: {eventData.TipoEvento} - Produto: {eventData.ProdutoNome}");
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[✗] Erro ao publicar evento: {ex.Message}");
                throw;
            }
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
