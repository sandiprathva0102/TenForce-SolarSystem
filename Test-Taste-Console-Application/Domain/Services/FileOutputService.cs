using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Domain.Services.Interfaces;

namespace Test_Taste_Console_Application.Domain.Services
{
    /// <summary>
    /// Writes the same reports as the screen output, but as CSV files under FileOutput/.
    /// </summary>
    public class FileOutputService : IOutputService
    {
        private readonly IPlanetService _planetService;
        private readonly IMoonService _moonService;

        public FileOutputService(IPlanetService planetService, IMoonService moonService)
        {
            _planetService = planetService;
            _moonService = moonService;
        }

        public void WriteAllPlanetsAndTheirMoons()
        {
            var planets = _planetService.GetAllPlanets().ToArray();
            EnsureOutputFolder();

            var path = Path.Combine(PathName.PathToOutputFolder, PathName.AllPlanetsAndTheirMoonsFile);

            var builder = new StringBuilder();
            builder.AppendLine("PlanetId,SemiMajorAxis,MoonId");
            foreach (var planet in planets)
            {
                if (!planet.HasMoons())
                {
                    builder.AppendLine($"{Escape(planet.Id)},{planet.SemiMajorAxis.ToString(CultureInfo.InvariantCulture)},");
                    continue;
                }

                foreach (var moon in planet.Moons)
                {
                    builder.AppendLine(
                        $"{Escape(planet.Id)},{planet.SemiMajorAxis.ToString(CultureInfo.InvariantCulture)},{Escape(moon.Id)}");
                }
            }

            File.WriteAllText(path, builder.ToString());
        }

        public void WriteAllMoonsAndTheirMass()
        {
            var moons = _moonService.GetAllMoons().ToArray();
            EnsureOutputFolder();

            var path = Path.Combine(PathName.PathToOutputFolder, PathName.AllMoonsAndTheirMassFile);

            var builder = new StringBuilder();
            builder.AppendLine("MoonId,MassValue,MassExponent");
            foreach (var moon in moons)
            {
                builder.AppendLine(
                    $"{Escape(moon.Id)},{moon.MassValue.ToString(CultureInfo.InvariantCulture)},{moon.MassExponent.ToString(CultureInfo.InvariantCulture)}");
            }

            File.WriteAllText(path, builder.ToString());
        }

        public void WriteAllPlanetsAndTheirAverageMoonTemperature()
        {
            var planets = _planetService.GetAllPlanets()
                .Where(planet => planet.HasMoons())
                .ToArray();
            EnsureOutputFolder();

            var path = Path.Combine(PathName.PathToOutputFolder,
                PathName.AllPlanetsAndTheirAverageMoonTemperatureFile);

            var builder = new StringBuilder();
            builder.AppendLine("PlanetId,MoonCount,PlanetTemperatureKelvin,AverageMoonTemperatureKelvin");
            foreach (var planet in planets)
            {
                var planetTemperature = planet.AverageTemperature.HasValue
                    ? planet.AverageTemperature.Value.ToString("F2", CultureInfo.InvariantCulture)
                    : string.Empty;
                var moonTemperature = planet.AverageMoonTemperature.HasValue
                    ? planet.AverageMoonTemperature.Value.ToString("F2", CultureInfo.InvariantCulture)
                    : string.Empty;
                builder.AppendLine($"{Escape(planet.Id)},{planet.Moons.Count},{planetTemperature},{moonTemperature}");
            }

            File.WriteAllText(path, builder.ToString());
        }

        private static void EnsureOutputFolder()
        {
            if (!Directory.Exists(PathName.PathToOutputFolder))
            {
                Directory.CreateDirectory(PathName.PathToOutputFolder);
            }
        }

        private static string Escape(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            if (value.Contains(',') || value.Contains('"'))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }

            return value;
        }
    }
}
