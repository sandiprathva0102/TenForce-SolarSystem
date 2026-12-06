using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Test_Taste_Console_Application.Domain.DataTransferObjects;

namespace Test_Taste_Console_Application.Domain.Objects
{
    public class Planet
    {
        public string Id { get; set; }
        public float SemiMajorAxis { get; set; }
        public ICollection<Moon> Moons { get; set; }

        /// <summary>
        /// Planet average temperature in Kelvin, taken from the API avgTemp field.
        /// Zero is treated as missing because the API uses 0 when it has no measurement.
        /// </summary>
        public float? AverageTemperature { get; set; }

        /// <summary>
        /// Average of this planet's moons' temperatures, in Kelvin.
        /// The API does not expose a pre-computed figure, so the domain derives it.
        /// Moons with missing or zero avgTemp are skipped (the public dataset currently
        /// publishes 0 K for every moon).
        /// </summary>
        public float? AverageMoonTemperature
        {
            get
            {
                if (!HasMoons())
                {
                    return null;
                }

                var temperatures = Moons
                    .Where(moon => moon.AverageTemperature.HasValue && moon.AverageTemperature.Value > 0)
                    .Select(moon => moon.AverageTemperature.Value)
                    .ToList();

                if (temperatures.Count == 0)
                {
                    return null;
                }

                return temperatures.Average();
            }
        }

        public Planet(PlanetDto planetDto)
        {
            Id = planetDto.Id;
            SemiMajorAxis = planetDto.SemiMajorAxis;
            AverageTemperature = planetDto.AvgTemp.HasValue && planetDto.AvgTemp.Value > 0
                ? planetDto.AvgTemp
                : null;
            Moons = new Collection<Moon>();
            if (planetDto.Moons != null)
            {
                foreach (MoonDto moonDto in planetDto.Moons)
                {
                    Moons.Add(new Moon(moonDto));
                }
            }
        }

        public bool HasMoons()
        {
            return Moons != null && Moons.Count > 0;
        }
    }
}
