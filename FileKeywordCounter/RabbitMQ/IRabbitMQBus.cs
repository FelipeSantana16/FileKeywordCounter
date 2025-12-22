namespace FileKeywordCounter.RabbitMQ
{
    public interface IRabbitMQBus
    {
        Task SubscribeToQueueAynsc<TMessage>(string queueName, string exchangeName, string exchangeType, string routingKey);
        Task ReceiveMessageAsync<TMessage>(string queueName, Func<TMessage, Task> handleFunction, CancellationToken cancellation = default);
        Task PublishMessageAsync<TMessage>(string exchangeName, string exchangeType, string routingKey, TMessage message);
    }
}
