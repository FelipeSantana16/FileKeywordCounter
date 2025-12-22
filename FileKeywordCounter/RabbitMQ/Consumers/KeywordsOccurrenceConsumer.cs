using FileKeywordCounter.Entity;

namespace FileKeywordCounter.RabbitMQ.Consumers
{
    public class KeywordsOccurrenceConsumer
    {
        public readonly IRabbitMQBus _rabbitMQExtension;
        public readonly ILogger<KeywordsOccurrenceConsumer> _logger;

        public KeywordsOccurrenceConsumer(IRabbitMQBus rabbitMQExtension, ILogger<KeywordsOccurrenceConsumer> logger)
        {
            _rabbitMQExtension = rabbitMQExtension ?? throw new ArgumentNullException(nameof(rabbitMQExtension));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            _rabbitMQExtension.SubscribeToQueueAynsc<string>(queueName: RabbitMQConstants.KeywordsOccurrencesQueueName, exchangeName: RabbitMQConstants.KeywordsOccurrencesExchangeName, exchangeType: "topic", routingKey: RabbitMQConstants.KeywordsOccurrencesRoutingKey).Wait();
        }

        public async Task Handle(CancellationToken cancellationToken)
        {
            await _rabbitMQExtension.ReceiveMessageAsync<KeywordsOccurrencesMessage>(RabbitMQConstants.KeywordsOccurrencesQueueName, async (message) =>
            {
                _logger.LogInformation("Processing line: {Line}", message);



            }, cancellationToken);
        }
    }
}
