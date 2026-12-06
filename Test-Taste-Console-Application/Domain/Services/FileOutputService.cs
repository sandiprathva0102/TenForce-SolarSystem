using System;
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
            Console.WriteLine(OutputString.WritingData);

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
            Console.WriteLine($"{OutputString.FileCreated}{path}");
        }

        public void WriteAllMoonsAndTheirMass()
        {
            var moons = _moonService.GetAllMoons().ToArray();
            EnsureOutputFolder();

            var path = Path.Combine(PathName.PathToOutputFolder, PathName.AllMoonsAndTheirMassFile);
            Console.WriteLine(OutputString.WritingData);

            var builder = new StringBuilder();
            builder.AppendLine("MoonId,MassValue,MassExponent");
            foreach (var moon in moons)
            {
                builder.AppendLine(
                    $"{Escape(moon.Id)},{moon.MassValue.ToString(CultureInfo.InvariantCulture)},{moon.MassExponent.ToString(CultureInfo.InvariantCulture)}");
            }

            File.WriteAllText(path, builder.ToString());
            Console.WriteLine($"{OutputString.FileCreated}{path}");
        }

        public void WriteAllPlanetsAndTheirAverageMoonTemperature()
        {
            var planets = _planetService.GetAllPlanets()
                .Where(planet => planet.HasMoons())
                .ToArray();
            EnsureOutputFolder();

            var path = Path.Combine(PathName.PathToOutputFolder,
                PathName.AllPlanetsAndTheirAverageMoonTemperatureFile);
            Console.WriteLine(OutputString.WritingData);

            var builder = new StringBuilder();
            builder.AppendLine("PlanetId,MoonCount,AverageMoonTemperatureKelvin");
            foreach (var planet in planets)
            {
                var temperature = planet.AverageMoonTemperature.HasValue
                    ? planet.AverageMoonTemperature.Value.ToString("F2", CultureInfo.InvariantCulture)
                    : string.Empty;
                builder.AppendLine($"{Escape(planet.Id)},{planet.Moons.Count},{temperature}");
            }

            File.WriteAllText(path, builder.ToString());
            Console.WriteLine($"{OutputString.FileCreated}{path}");
        }

        private static void EnsureOutputFolder()
        {
            if (!Directory.Exists(PathName.PathToOutputFolder))
            {
                Directory.CreateDirectory(PathName.PathToOutputFolder);
                Console.WriteLine($"{OutputString.FolderCreated}{PathName.PathToOutputFolder}");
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
