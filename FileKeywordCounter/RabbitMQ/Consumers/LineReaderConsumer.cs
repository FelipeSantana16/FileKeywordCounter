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


            _rabbitMQExtension.SubscribeToQueueAynsc<string>(queueName: "line_reader_queue", exchangeName: "file_processing_exchange", exchangeType: "fanout", routingKey: "line.read").Wait();
        }

        public async Task Handle(CancellationToken cancellationToken)
        {
            await _rabbitMQExtension.ReceiveMessageAsync<string>("line_reader_queue", async (message) =>
            {
                _logger.LogInformation("Processing line: {Line}", message);

                // fazer contagem de palavras procuradas na linha

            }, cancellationToken);
        }
    }
}
