using FileKeywordCounter.Entity;

namespace FileKeywordCounter.RabbitMQ.Consumers
{
    public class LineReaderConsumer
    {
        public readonly IRabbitMQBus _rabbitMQExtension;
        public readonly ILogger<LineReaderConsumer> _logger;

        public LineReaderConsumer(IRabbitMQBus rabbitMQExtension, ILogger<LineReaderConsumer> logger)
        {
            _rabbitMQExtension = rabbitMQExtension ?? throw new ArgumentNullException(nameof(rabbitMQExtension));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            _rabbitMQExtension.SubscribeToQueueAynsc<string>(queueName: RabbitMQConstants.FileLineQueueName, exchangeName: RabbitMQConstants.FileLineExchangeName, exchangeType: "fanout", routingKey: "*").Wait();
        }

        public async Task Handle(CancellationToken cancellationToken)
        {
            await _rabbitMQExtension.ReceiveMessageAsync<SearchedLineMessage>(RabbitMQConstants.FileLineQueueName, async (message) =>
            {
                _logger.LogInformation("Processing line: {Line}", message);

                var result = message.GetKeywordCounts();

                var keywordsOccurrencesMessage = new KeywordsOccurrencesMessage()
                {
                    CorrelationId = message.CorrelationId,
                    KeywordCounts = result
                };

                await _rabbitMQExtension.PublishMessageAsync(RabbitMQConstants.KeywordsOccurrencesExchangeName, "topic", RabbitMQConstants.KeywordsOccurrencesRoutingKey, keywordsOccurrencesMessage);

            }, cancellationToken);
        }
    }
}
