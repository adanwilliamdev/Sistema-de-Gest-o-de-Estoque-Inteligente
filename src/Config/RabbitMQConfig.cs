namespace SistemaEstoque.Config
{
    public class RabbitMQConfig
    {
        public string HostName { get; set; } = "localhost";
        public string UserName { get; set; } = "guest";
        public string Password { get; set; } = "guest";
        public int Port { get; set; } = 5672;
        public string QueueName { get; set; } = "estoque_minimo";
        public string ExchangeName { get; set; } = "estoque_exchange";
        public string RoutingKey { get; set; } = "estoque_minimo";
    }
}
