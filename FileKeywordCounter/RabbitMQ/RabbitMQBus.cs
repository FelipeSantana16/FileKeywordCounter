using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace FileKeywordCounter.RabbitMQ
{
    public class RabbitMQBus : IAsyncDisposable, IDisposable, IRabbitMQBus
    {
        private readonly IConnection _connection;
        private readonly IChannel _channel;

        // Construtor privado: somente a factory assíncrona pode criar instâncias.
        private RabbitMQBus(IConnection connection, IChannel channel)
        {
            _connection = connection ?? throw new ArgumentNullException(nameof(connection));
            _channel = channel ?? throw new ArgumentNullException(nameof(channel));
        }

        // Factory assíncrona para inicializar os campos readonly usando await fora do construtor.
        public static async Task<RabbitMQBus> CreateAsync(RabbitMQConfig config)
        {
            var factory = new ConnectionFactory
            {
                HostName = config.HostName,
                VirtualHost = config.VirtualHost,
                UserName = config.UserName,
                Password = config.Password
            };

            // Do NOT dispose connection/channel here — they must live for the lifetime of RabbitMQExtension
            var connection = await factory.CreateConnectionAsync().ConfigureAwait(false);
            var channel = await connection.CreateChannelAsync().ConfigureAwait(false);

            return new RabbitMQBus(connection, channel);
        }

        // Exemplo de propriedades de acesso (leitura somente) se necessário
        public IConnection Connection => _connection;
        public IChannel Channel => _channel;

        public async Task SubscribeToQueueAynsc<TMessage>(string queueName, string exchangeName, string exchangeType, string routingKey)
        {
            await CreateQueueAsync(queueName);
            await CreateExchangeAsync(exchangeName, exchangeType);
            await BindQueueToExchangeAsync(queueName, exchangeName, routingKey);
        }
        public async Task ReceiveMessageAsync<TMessage>(string queueName, Func<TMessage, Task> handleFunction, CancellationToken cancellation = default)
        {
            // Create a dedicated channel for this consumer to avoid interference
            var consumerChannel = await _connection.CreateChannelAsync().ConfigureAwait(false);

            // Set prefetch for fair dispatch (adjust count as needed)
            await consumerChannel.BasicQosAsync(0, 1, false).ConfigureAwait(false);

            var consumer = new AsyncEventingBasicConsumer(consumerChannel);

            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                try
                {
                    var deserializedMessage = System.Text.Json.JsonSerializer.Deserialize<TMessage>(message);
                    if (deserializedMessage == null)
                    {
                        // If deserialization fails, nack the message without requeueing
                        await consumerChannel.BasicNackAsync(ea.DeliveryTag, false, requeue: false).ConfigureAwait(false);
                        return;
                    }

                    await handleFunction(deserializedMessage).ConfigureAwait(false);

                    // acknowledge after successful processing
                    await consumerChannel.BasicAckAsync(ea.DeliveryTag, false).ConfigureAwait(false);
                }
                catch
                {
                    // decide whether to Nack/requeue or discard
                    await consumerChannel.BasicNackAsync(ea.DeliveryTag, false, requeue: true).ConfigureAwait(false);
                }
            };

            var consumerTag = await consumerChannel.BasicConsumeAsync(queue: queueName, autoAck: false, consumer: consumer).ConfigureAwait(false);

            // When cancellation requested, cancel the consumer and dispose channel
            _ = Task.Run(async () =>
            {
                try
                {
                    await Task.Delay(Timeout.Infinite, cancellation).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    await consumerChannel.BasicCancelAsync(consumerTag).ConfigureAwait(false);
                    consumerChannel.Dispose();
                }
            }, CancellationToken.None);
        }
        public async Task PublishMessageAsync<TMessage>(string exchangeName, string routingKey, TMessage message)
        {
            var jsonMessage = System.Text.Json.JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(jsonMessage);
            var properties = new BasicProperties();
            properties.Persistent = true;

            await _channel.BasicPublishAsync(exchange: exchangeName, routingKey: routingKey, mandatory: false, basicProperties: properties, body: body);
        }

        #region Dispose Methods
        // Implementações de descarte para liberar recursos de conexão e canal
        public async ValueTask DisposeAsync()
        {
            // Tenta chamar DisposeAsync se suportado, caso contrário cai para Dispose síncrono.
            if (_channel is IAsyncDisposable asyncChannel)
            {
                await asyncChannel.DisposeAsync().ConfigureAwait(false);
            }
            else
            {
                (_channel as IDisposable)?.Dispose();
            }

            if (_connection is IAsyncDisposable asyncConnection)
            {
                await asyncConnection.DisposeAsync().ConfigureAwait(false);
            }
            else
            {
                (_connection as IDisposable)?.Dispose();
            }

            GC.SuppressFinalize(this);
        }
        public void Dispose()
        {
            (_channel as IDisposable)?.Dispose();
            (_connection as IDisposable)?.Dispose();
            GC.SuppressFinalize(this);
        }
        #endregion

        #region Private Methods
        private async Task CreateQueueAsync(string queueName)
        {
            await _channel.QueueDeclareAsync(queue: queueName, durable: true, exclusive: false, autoDelete: false, arguments: null);
        }
        private async Task CreateExchangeAsync(string exchangeName, string exchangeType)
        {
            await _channel.ExchangeDeclareAsync(exchange: exchangeName, type: exchangeType, durable: true, autoDelete: false, arguments: null);
        }
        private async Task BindQueueToExchangeAsync(string queueName, string exchangeName, string routingKey)
        {
            await _channel.QueueBindAsync(queue: queueName, exchange: exchangeName, routingKey: routingKey, arguments: null);
        }
        #endregion
    }
}
