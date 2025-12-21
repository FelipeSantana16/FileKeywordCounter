using FileKeywordCounter.RabbitMQ;

namespace FileKeywordCounter.UseCases
{
    public class ReadFileAndSplitLinesUseCase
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

                while (!reader.EndOfStream)
                {
                    var line = await reader.ReadLineAsync();
                    if (line == null) continue;
                    
                    await _rabbitMQExtension.PublishMessageAsync("exchange_name", "file_lines_queue", line);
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
