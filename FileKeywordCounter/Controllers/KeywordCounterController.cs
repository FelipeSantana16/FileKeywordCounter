using FileKeywordCounter.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace FileKeywordCounter.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class KeywordCounterController : ControllerBase
    {
        private readonly ILogger<KeywordCounterController> _logger;
        private readonly IReadFileAndSplitLinesUseCase _readFileAndSplitLinesUseCase;

        public KeywordCounterController(ILogger<KeywordCounterController> logger, IReadFileAndSplitLinesUseCase readFileAndSplitLinesUseCase)
        {
            _logger = logger;
            _readFileAndSplitLinesUseCase = readFileAndSplitLinesUseCase;
        }

        [HttpPost("files/keyword-search")]
        public async Task<IActionResult> ImportFileAndSearchedKeywords(IFormFile file, [FromForm]IEnumerable<string> searchedKeywords)
        {
            var result = await _readFileAndSplitLinesUseCase.ExecuteAsync(file, searchedKeywords);

            if (!result.IsSuccess)
            {
                _logger.LogError("Error processing file: {ErrorMessage}", result.ErrorMessage);
                return BadRequest(result.ErrorMessage);
            }

            return Ok(result);
        }
    }
}
