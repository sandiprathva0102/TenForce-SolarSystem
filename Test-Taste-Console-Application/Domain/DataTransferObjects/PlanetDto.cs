using System.Collections.Generic;
using Newtonsoft.Json;

namespace Test_Taste_Console_Application.Domain.DataTransferObjects
{
    public class PlanetDto
    {
        public string Id { get; set; }
        public float SemiMajorAxis { get; set; }
        public ICollection<MoonDto> Moons { get; set; }

        /// <summary>
        /// Average temperature of the planet in Kelvin (API field avgTemp).
        /// </summary>
        public float? AvgTemp { get; set; }
    }
}