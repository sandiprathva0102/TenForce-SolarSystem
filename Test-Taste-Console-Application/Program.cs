using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using log4net;
using log4net.Config;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Domain.Services;
using Test_Taste_Console_Application.Domain.Services.Interfaces;
using Test_Taste_Console_Application.Utilities;

namespace Test_Taste_Console_Application
{
    class Program
    {
        static void Main(string[] args)
        {
            var configuration = BuildConfiguration();
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection, configuration);
            RunServiceOperations(serviceCollection);
        }

        private static IConfiguration BuildConfiguration()
        {
            // VS F5 often uses the project folder; dotnet run from the repo root uses the repo folder.
            // Prefer the output directory (where appsettings.json is copied), then the current directory.
            var basePath = AppContext.BaseDirectory;
            if (!File.Exists(Path.Combine(basePath, ConfigurationFileName.AppSettings)) &&
                File.Exists(Path.Combine(Directory.GetCurrentDirectory(), ConfigurationFileName.AppSettings)))
            {
                basePath = Directory.GetCurrentDirectory();
            }

            return new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile(ConfigurationFileName.AppSettings, optional: true, reloadOnChange: false)
                .AddUserSecrets<Program>(optional: true)
                .AddEnvironmentVariables()
                .Build();
        }

        private static void RunServiceOperations(IServiceCollection serviceCollection)
        {
            var serviceProvider = serviceCollection.BuildServiceProvider();

            try
            {
                var outputServices = serviceProvider.GetServices<IOutputService>();
                foreach (var outputService in outputServices)
                {
                    outputService.WriteAllPlanetsAndTheirAverageMoonTemperature();
                    outputService.WriteAllMoonsAndTheirMass();
                    outputService.WriteAllPlanetsAndTheirMoons();
                }
            }
            catch (Exception exception)
            {
                var message = exception.InnerException?.Message ?? exception.Message;
                Logger.Instance.Error($"{LoggerMessage.ScreenOutputOperationFailed}{message}");
                Console.WriteLine($"{ExceptionMessage.ScreenOutputOperationFailed}{message}");
                Debug.WriteLine($"{ExceptionMessage.ScreenOutputOperationFailed}{message}");
            }

            if (serviceProvider is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }

        private static void ConfigureServices(IServiceCollection serviceCollection, IConfiguration configuration)
        {
            var loggerConfig = Path.Combine(AppContext.BaseDirectory, ConfigurationFileName.Logger);
            if (!File.Exists(loggerConfig))
            {
                loggerConfig = ConfigurationFileName.Logger;
            }

            XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetEntryAssembly()),
                new FileInfo(loggerConfig));

            serviceCollection.AddSingleton(configuration);
            serviceCollection.AddHttpClient<HttpClientService>();
            serviceCollection.AddSingleton<IPlanetService, PlanetService>();
            serviceCollection.AddSingleton<IMoonService, MoonService>();
            serviceCollection.AddSingleton<IOutputService, ScreenOutputService>();
            serviceCollection.AddSingleton<IOutputService, FileOutputService>();
        }
    }
}
