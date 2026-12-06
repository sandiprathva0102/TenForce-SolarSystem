using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net;
using System.Net.Http;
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
    public class PlanetService : IPlanetService
    {
        private readonly HttpClientService _httpClientService;
        private IReadOnlyList<Planet> _cachedPlanets;

        public PlanetService(HttpClientService httpClientService)
        {
            _httpClientService = httpClientService;
        }

        public IEnumerable<Planet> GetAllPlanets()
        {
            if (_cachedPlanets != null)
            {
                return _cachedPlanets;
            }

            Console.WriteLine(OutputString.LoadingPlanets);
            var allPlanetsWithTheirMoons = new Collection<Planet>();

            var response = GetRequiredContent(UriPath.GetAllPlanetsWithMoonsQueryParameters);
            if (response == null)
            {
                return allPlanetsWithTheirMoons;
            }

            var results = JsonConvert.DeserializeObject<JsonResult<PlanetDto>>(response);
            if (results?.Bodies == null)
            {
                return allPlanetsWithTheirMoons;
            }

            // Load every moon (including avgTemp) in one request instead of one HTTP call per moon.
            var moonsById = LoadAllMoonsById();

            foreach (var planet in results.Bodies)
            {
                if (planet.Moons != null)
                {
                    var enrichedMoons = new Collection<MoonDto>();
                    foreach (var moon in planet.Moons)
                    {
                        var moonId = moon.URLId ?? moon.Id;
                        if (!string.IsNullOrWhiteSpace(moonId) &&
                            moonsById.TryGetValue(moonId, out var fullMoon))
                        {
                            enrichedMoons.Add(fullMoon);
                        }
                        else
                        {
                            enrichedMoons.Add(moon);
                        }
                    }

                    planet.Moons = enrichedMoons;
                }

                allPlanetsWithTheirMoons.Add(new Planet(planet));
            }

            _cachedPlanets = allPlanetsWithTheirMoons;
            return _cachedPlanets;
        }

        private Dictionary<string, MoonDto> LoadAllMoonsById()
        {
            var moonsById = new Dictionary<string, MoonDto>(StringComparer.OrdinalIgnoreCase);
            var content = GetRequiredContent(UriPath.GetAllMoonsWithMassAndTemperatureQueryParameters);
            if (content == null)
            {
                return moonsById;
            }

            var results = JsonConvert.DeserializeObject<JsonResult<MoonDto>>(content);
            if (results?.Bodies == null)
            {
                return moonsById;
            }

            foreach (var moon in results.Bodies)
            {
                if (!string.IsNullOrWhiteSpace(moon.Id) && !moonsById.ContainsKey(moon.Id))
                {
                    moonsById.Add(moon.Id, moon);
                }
            }

            return moonsById;
        }

        private string GetRequiredContent(string relativeUri)
        {
            HttpResponseMessage response;
            try
            {
                response = _httpClientService.Client.GetAsync(relativeUri).Result;
            }
            catch (Exception exception)
            {
                Logger.Instance.Error($"{LoggerMessage.GetRequestFailed}{exception.Message}");
                throw new InvalidOperationException(
                    $"{LoggerMessage.GetRequestFailed}{exception.InnerException?.Message ?? exception.Message}",
                    exception);
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                Logger.Instance.Error($"{LoggerMessage.GetRequestFailed}{response.StatusCode}");
                throw new InvalidOperationException(OutputString.UnauthorizedApi);
            }

            if (!response.IsSuccessStatusCode)
            {
                Logger.Instance.Warn($"{LoggerMessage.GetRequestFailed}{response.StatusCode}");
                return null;
            }

            return response.Content.ReadAsStringAsync().Result;
        }
    }
}
