using FileKeywordCounter.Entity;
using FileKeywordCounter.RabbitMQ;

namespace FileKeywordCounter.UseCases
{
    public class ReadFileAndSplitLinesUseCase : IReadFileAndSplitLinesUseCase
    {
        private readonly ILogger<ReadFileAndSplitLinesUseCase> _logger;
        private readonly IRabbitMQBus _rabbitMQExtension;

        public ReadFileAndSplitLinesUseCase(ILogger<ReadFileAndSplitLinesUseCase> logger, IRabbitMQBus rabbitMQExtension)
        {
            _logger = logger;
            _rabbitMQExtension = rabbitMQExtension;
        }

        public async Task<(bool IsSuccess, string ErrorMessage)> ExecuteAsync(IFormFile file, IEnumerable<string> searchedKeywords)
        {
            try
            {
                using var reader = new StreamReader(file.OpenReadStream());
                var correlationId = Guid.NewGuid();
                while (!reader.EndOfStream)
                {
                    var line = await reader.ReadLineAsync();
                    if (line == null) continue;

                    var searchedLine = new SearchedLineMessage()
                    {
                        CorrelationId = correlationId,
                        LineContent = line,
                        SeachedKeywords = searchedKeywords
                    };

                    await _rabbitMQExtension.PublishMessageAsync(RabbitMQConstants.KeywordsOccurrencesExchangeName, RabbitMQConstants.KeywordsOccurrencesRoutingKey, searchedLine);
                }

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading file and splitting lines.");
                return (false, ex.Message);
            }
        }
    }
}
