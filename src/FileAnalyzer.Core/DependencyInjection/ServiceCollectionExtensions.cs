using FileAnalyzer.Core.Analysis;
using FileAnalyzer.Core.Export;
using FileAnalyzer.Core.Readers;
using Microsoft.Extensions.DependencyInjection;

namespace FileAnalyzer.Core.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddFileAnalyzerCore(this IServiceCollection services)
        {
            var readerTypes = typeof(IFileReader).Assembly
                .GetTypes()
                .Where(type => type.IsClass && !type.IsAbstract && typeof(IFileReader).IsAssignableFrom(type));

            foreach (Type readerType in readerTypes)
            {
                services.AddSingleton(typeof(IFileReader), readerType);
            }

            services.AddSingleton<FileReaderFactory>();
            services.AddSingleton(_ => new TextAnalyzer(StopWords.Default));
            services.AddSingleton<PunctuationAnalyzer>();
            services.AddSingleton<DocumentAnalysisService>();
            services.AddSingleton<IResultExporter, JsonResultExporter>();

            return services;
        }
    }
}