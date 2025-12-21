namespace FileKeywordCounter.Entity
{
    public class KeywordsOccurrencesMessage
    {
        public Guid CorrelationId { get; set; }
        public Dictionary<string, int> KeywordCounts { get; set; }
    }
}
