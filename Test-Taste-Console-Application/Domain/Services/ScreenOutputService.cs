using System;
using System.Globalization;
using System.Linq;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Domain.Objects;
using Test_Taste_Console_Application.Domain.Services.Interfaces;
using Test_Taste_Console_Application.Utilities;

namespace Test_Taste_Console_Application.Domain.Services
{
    /// <inheritdoc />
    public class ScreenOutputService : IOutputService
    {
        private readonly IPlanetService _planetService;
        private readonly IMoonService _moonService;

        public ScreenOutputService(IPlanetService planetService, IMoonService moonService)
        {
            _planetService = planetService;
            _moonService = moonService;
        }

        public void WriteAllPlanetsAndTheirMoons()
        {
            var planets = _planetService.GetAllPlanets().ToArray();

            if (!planets.Any())
            {
                Console.WriteLine(OutputString.NoPlanetsFound);
                return;
            }

            var columnSizesForPlanets = new[] { 20, 20, 30, 20 };
            var columnLabelsForPlanets = new[]
            {
                OutputString.PlanetNumber, OutputString.PlanetId, OutputString.PlanetSemiMajorAxis,
                OutputString.TotalMoons
            };

            var columnSizesForMoons = new[] { 20, 70 + 2 };
            var columnLabelsForMoons = new[]
            {
                OutputString.MoonNumber, OutputString.MoonId
            };

            for (int i = 0, j = 1; i < planets.Length; i++, j++)
            {
                ConsoleWriter.CreateLine(columnSizesForPlanets);
                ConsoleWriter.CreateText(columnLabelsForPlanets, columnSizesForPlanets);
                ConsoleWriter.CreateText(
                    new[]
                    {
                        j.ToString(), CultureInfoUtility.TextInfo.ToTitleCase(planets[i].Id),
                        planets[i].SemiMajorAxis.ToString(CultureInfo.CurrentCulture),
                        planets[i].Moons.Count.ToString()
                    },
                    columnSizesForPlanets);

                ConsoleWriter.CreateLine(columnSizesForPlanets);
                ConsoleWriter.CreateText(columnLabelsForMoons, columnSizesForMoons);

                for (int k = 0, l = 1; k < planets[i].Moons.Count; k++, l++)
                {
                    ConsoleWriter.CreateText(
                        new[]
                        {
                            l.ToString(), CultureInfoUtility.TextInfo.ToTitleCase(planets[i].Moons.ElementAt(k).Id)
                        },
                        columnSizesForMoons);
                }

                ConsoleWriter.CreateLine(columnSizesForMoons);
                ConsoleWriter.CreateEmptyLines(2);
            }
        }

        public void WriteAllMoonsAndTheirMass()
        {
            var moons = _moonService.GetAllMoons().ToArray();

            if (!moons.Any())
            {
                Console.WriteLine(OutputString.NoMoonsFound);
                return;
            }

            var columnSizesForMoons = new[] { 20, 20, 30, 20 };
            var columnLabelsForMoons = new[]
            {
                OutputString.MoonNumber, OutputString.MoonId, OutputString.MoonMassExponent, OutputString.MoonMassValue
            };

            ConsoleWriter.CreateHeader(columnLabelsForMoons, columnSizesForMoons);

            for (int i = 0, j = 1; i < moons.Length; i++, j++)
            {
                ConsoleWriter.CreateText(
                    new[]
                    {
                        j.ToString(), CultureInfoUtility.TextInfo.ToTitleCase(moons[i].Id),
                        moons[i].MassExponent.ToString(CultureInfo.CurrentCulture),
                        moons[i].MassValue.ToString(CultureInfo.CurrentCulture)
                    },
                    columnSizesForMoons);
            }

            ConsoleWriter.CreateLine(columnSizesForMoons);
            ConsoleWriter.CreateEmptyLines(2);
        }

        public void WriteAllPlanetsAndTheirAverageMoonTemperature()
        {
            var planets = _planetService.GetAllPlanets()
                .Where(planet => planet.HasMoons())
                .ToArray();

            if (!planets.Any())
            {
                Console.WriteLine(OutputString.NoPlanetsWithMoonsFound);
                return;
            }

            var columnSizes = new[] { 20, 20, 24, 24 };
            var columnLabels = new[]
            {
                OutputString.PlanetId,
                OutputString.TotalMoons,
                OutputString.PlanetAverageTemperature,
                OutputString.PlanetMoonAverageTemperature
            };

            ConsoleWriter.CreateHeader(columnLabels, columnSizes);

            foreach (Planet planet in planets)
            {
                var planetTemperature = planet.AverageTemperature.HasValue
                    ? planet.AverageTemperature.Value.ToString("F2", CultureInfo.CurrentCulture)
                    : OutputString.NoMoonTemperature;
                var moonTemperature = planet.AverageMoonTemperature.HasValue
                    ? planet.AverageMoonTemperature.Value.ToString("F2", CultureInfo.CurrentCulture)
                    : OutputString.NoMoonTemperature;

                ConsoleWriter.CreateText(
                    new[]
                    {
                        CultureInfoUtility.TextInfo.ToTitleCase(planet.Id),
                        planet.Moons.Count.ToString(),
                        planetTemperature,
                        moonTemperature
                    },
                    columnSizes);
            }

            ConsoleWriter.CreateLine(columnSizes);
            ConsoleWriter.CreateEmptyLines(2);
        }
    }
}
