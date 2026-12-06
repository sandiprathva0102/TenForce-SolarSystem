using System;
using System.Net.Http;
using System.Net.Http.Headers;
using Microsoft.Extensions.Configuration;
using Test_Taste_Console_Application.Constants;

namespace Test_Taste_Console_Application.Domain.Services
{
    ///<summary>
    /// A service to create the HttpClient.
    ///</summary>
    public class HttpClientService
    {
        public HttpClient Client { get; }

        public HttpClientService(HttpClient client, IConfiguration configuration)
        {
            Client = client;
            Client.BaseAddress = new Uri(UriPath.BaseUri);
            Client.DefaultRequestHeaders.Accept.Add(new
                MediaTypeWithQualityHeaderValue(HttpClientSettings.JsonType));

            // The Solar System API requires a Bearer token from version 2.0.0.
            // The key is read from configuration so it is never committed with the source.
            var apiKey = configuration[HttpClientSettings.ApiKeyEnvironmentVariable]
                         ?? configuration[HttpClientSettings.ApiKeyConfigurationKey];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(OutputString.MissingApiKey);
            }

            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey.Trim());
        }
    }
}
