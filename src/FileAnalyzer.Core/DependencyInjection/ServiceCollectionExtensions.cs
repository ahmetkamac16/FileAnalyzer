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
            AddImplementationsOf<IFileReader>(services);
            AddImplementationsOf<IResultExporter>(services);

            services.AddSingleton<FileReaderFactory>();
            services.AddSingleton(_ => new TextAnalyzer(StopWords.Default));
            services.AddSingleton<PunctuationAnalyzer>();
            services.AddSingleton<DocumentAnalysisService>();
            services.AddSingleton<BatchAnalysisService>();

            return services;
        }

        private static void AddImplementationsOf<TInterface>(IServiceCollection services)
        {
            var implementationTypes = typeof(TInterface).Assembly
                .GetTypes()
                .Where(type => type.IsClass && !type.IsAbstract && typeof(TInterface).IsAssignableFrom(type));

            foreach (Type implementationType in implementationTypes)
            {
                services.AddSingleton(typeof(TInterface), implementationType);
            }
        }
    }
}