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
        /// Average temperature of this planet's moons, in Kelvin.
        /// The API does not expose this figure; it is derived in the domain because a planet
        /// owns its moons and the average is a property of that relationship.
        /// Moons without a usable temperature are ignored so unknown values do not become 0 K.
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
