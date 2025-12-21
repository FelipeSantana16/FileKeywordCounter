
namespace FileKeywordCounter.UseCases
{
    public interface IReadFileAndSplitLinesUseCase
    {
        Task<(bool IsSuccess, string ErrorMessage)> ExecuteAsync(IFormFile file, IEnumerable<string> searchedKeywords);
    }
}
