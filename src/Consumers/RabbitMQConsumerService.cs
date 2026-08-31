using System.Text;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Microsoft.Extensions.Options;
using SistemaEstoque.Config;
using SistemaEstoque.Events;

namespace SistemaEstoque.Consumers
{
    public class RabbitMQConsumerService : BackgroundService
    {
        private readonly RabbitMQConfig _config;
        private readonly IConnection _connection;
        private readonly IModel _channel;

        public RabbitMQConsumerService(IOptions<RabbitMQConfig> config)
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

            // Configurar fila
            _channel.ExchangeDeclare(exchange: _config.ExchangeName, type: ExchangeType.Direct);
            _channel.QueueDeclare(queue: _config.QueueName, durable: false, exclusive: false, autoDelete: false);
            _channel.QueueBind(queue: _config.QueueName, exchange: _config.ExchangeName, routingKey: _config.RoutingKey);
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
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
                    Console.WriteLine($"[✗] Erro ao processar mensagem: {ex.Message}");
                }

                _channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
            };

            _channel.BasicConsume(queue: _config.QueueName, autoAck: false, consumer: consumer);

            return Task.CompletedTask;
        }

        private void ProcessEvent(EstoqueMinimoEvent eventData)
        {
            Console.WriteLine($"[📨] Evento recebido: {eventData.TipoEvento}");
            Console.WriteLine($"    Produto: {eventData.ProdutoNome} (ID: {eventData.ProdutoId})");
            Console.WriteLine($"    Estoque atual: {eventData.QuantidadeAtual}");
            Console.WriteLine($"    Estoque mínimo: {eventData.EstoqueMinimo}");
            Console.WriteLine($"    Data: {eventData.DataEvento:dd/MM/yyyy HH:mm:ss}");

            // Simular envio de notificação
            Console.WriteLine($"📧 [NOTIFICAÇÃO] Produto {eventData.ProdutoNome} atingiu o estoque mínimo!");
            Console.WriteLine($"📧 [NOTIFICAÇÃO] Será enviado e-mail para os responsáveis.");
            Console.WriteLine($"📧 [NOTIFICAÇÃO] Estoque atual: {eventData.QuantidadeAtual} (Mínimo: {eventData.EstoqueMinimo})");
            Console.WriteLine("--------------------------------------------------");
        }

        public override void Dispose()
        {
            _channel?.Close();
            _connection?.Close();
            base.Dispose();
        }
    }
}
