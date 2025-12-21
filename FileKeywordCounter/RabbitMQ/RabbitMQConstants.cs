namespace FileKeywordCounter.RabbitMQ
{
    public class RabbitMQConstants
    {
        public const string FileLineExchangeName = "file_lines_exchange";
        public const string FileLineQueueName = "file_lines_queue";

        public const string KeywordsOccurrencesExchangeName = "keywords_occurrences_exchange";
        public const string KeywordsOccurrencesQueueName = "keywords_occurrences_queue";
        public const string KeywordsOccurrencesRoutingKey = "keywords.occurrences";
    }
}
