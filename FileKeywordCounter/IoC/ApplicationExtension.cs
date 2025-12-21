using FileKeywordCounter.UseCases;

namespace FileKeywordCounter.IoC
{
    public static class ApplicationExtension
    {
        public static IServiceCollection AddUseCases(this IServiceCollection services)
        {
            services.AddScoped<IReadFileAndSplitLinesUseCase, ReadFileAndSplitLinesUseCase>();
            return services;
        }
    }
}
