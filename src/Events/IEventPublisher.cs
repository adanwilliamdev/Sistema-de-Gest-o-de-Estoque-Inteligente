namespace SistemaEstoque.Events
{
    public interface IEventPublisher
    {
        Task PublishEstoqueMinimoEventAsync(EstoqueMinimoEvent eventData);
    }
}
