namespace FileKeywordCounter.Entity
{
    public class SearchedLineMessage
    {
        public Guid CorrelationId { get; set; }
        public string LineContent { get; set; }
        public IEnumerable<string> SeachedKeywords { get; set; }

        public Dictionary<string, int> GetKeywordCounts()
        {
            var keywordCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var keyword in SeachedKeywords)
            {
                int count = CountOccurrences(LineContent, keyword);
                keywordCounts[keyword] = count;
            }
            return keywordCounts;
        }

        public int CountOccurrences(string line, string keyword)
        {
            int count = 0;
            int index = 0;
            while ((index = line.IndexOf(keyword, index, StringComparison.OrdinalIgnoreCase)) != -1)
            {
                count++;
                index += keyword.Length;
            }

            return count;
        }
    }
}
