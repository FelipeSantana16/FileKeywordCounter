using FileKeywordCounter.RabbitMQ;
using FileKeywordCounter.RabbitMQ.Consumers;

namespace FileKeywordCounter.IoC
{
    public static class RabbitMQExtension
    {
        public static IServiceCollection AddRabbitMQBus(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<RabbitMQConfig>().Bind(configuration.GetSection("RabbitMQ"));
            services.AddSingleton<IRabbitMQBus, RabbitMQBus>();
            return services;
        }

        public static IServiceCollection AddRabbitMQConsumers(this IServiceCollection services)
        {
            services.AddSingleton<LineReaderConsumer>();
            services.BuildServiceProvider().GetService<LineReaderConsumer>().Handle(new CancellationToken());

            services.AddSingleton<KeywordsOccurrenceConsumer>();
            services.BuildServiceProvider().GetService<KeywordsOccurrenceConsumer>().Handle(new CancellationToken());

            return services;
        }
    }
}
