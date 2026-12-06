using Test_Taste_Console_Application.Domain.DataTransferObjects;

namespace Test_Taste_Console_Application.Domain.Objects
{
    public class Moon
    {
        public string Id { get; set; }
        public float MassValue { get; set; }
        public float MassExponent { get; set; }

        /// <summary>
        /// Average temperature in Kelvin. Null means the API did not publish a value.
        /// Temperature belongs on the moon because the dataset measures it per body, not per planet.
        /// </summary>
        public float? AverageTemperature { get; set; }

        public Moon(MoonDto moonDto)
        {
            Id = moonDto.Id;
            MassValue = moonDto.MassValue;
            MassExponent = moonDto.MassExponent;
            AverageTemperature = moonDto.AverageTemperature;
        }
    }
}
