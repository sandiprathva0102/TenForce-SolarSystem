using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net;
using Newtonsoft.Json;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Domain.DataTransferObjects;
using Test_Taste_Console_Application.Domain.DataTransferObjects.JsonObjects;
using Test_Taste_Console_Application.Domain.Objects;
using Test_Taste_Console_Application.Domain.Services.Interfaces;
using Test_Taste_Console_Application.Utilities;

namespace Test_Taste_Console_Application.Domain.Services
{
    /// <inheritdoc />
    public class MoonService : IMoonService
    {
        private readonly HttpClientService _httpClientService;
        private IReadOnlyList<Moon> _cachedMoons;

        public MoonService(HttpClientService httpClientService)
        {
            _httpClientService = httpClientService;
        }

        public IEnumerable<Moon> GetAllMoons()
        {
            if (_cachedMoons != null)
            {
                return _cachedMoons;
            }

            Console.WriteLine(OutputString.LoadingMoons);
            var allMoons = new Collection<Moon>();

            var response = _httpClientService.Client
                .GetAsync(UriPath.GetAllMoonsWithMassAndTemperatureQueryParameters)
                .Result;

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                Logger.Instance.Error($"{LoggerMessage.GetRequestFailed}{response.StatusCode}");
                throw new InvalidOperationException(OutputString.UnauthorizedApi);
            }

            if (!response.IsSuccessStatusCode)
            {
                Logger.Instance.Warn($"{LoggerMessage.GetRequestFailed}{response.StatusCode}");
                return allMoons;
            }

            var content = response.Content.ReadAsStringAsync().Result;
            var results = JsonConvert.DeserializeObject<JsonResult<MoonDto>>(content);

            if (results?.Bodies == null)
            {
                return allMoons;
            }

            foreach (MoonDto moonDto in results.Bodies)
            {
                allMoons.Add(new Moon(moonDto));
            }

            _cachedMoons = allMoons;
            return _cachedMoons;
        }
    }
}
