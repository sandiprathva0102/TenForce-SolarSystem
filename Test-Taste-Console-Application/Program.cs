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
            return new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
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

                Console.WriteLine(OutputString.Done);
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
            XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetEntryAssembly()),
                new FileInfo(ConfigurationFileName.Logger));

            serviceCollection.AddSingleton(configuration);
            serviceCollection.AddHttpClient<HttpClientService>();
            serviceCollection.AddSingleton<IPlanetService, PlanetService>();
            serviceCollection.AddSingleton<IMoonService, MoonService>();
            serviceCollection.AddSingleton<IOutputService, ScreenOutputService>();
            serviceCollection.AddSingleton<IOutputService, FileOutputService>();
        }
    }
}
