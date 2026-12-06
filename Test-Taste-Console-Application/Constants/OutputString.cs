namespace Test_Taste_Console_Application.Constants
{
    public class OutputString
    {
        public const string PlanetNumber = "Planet's Number";
        public const string PlanetSemiMajorAxis = "Planet's Semi-Major Axis";
        public const string PlanetId = "Planet's Id";
        public const string TotalMoons = "Total Moons";
        public const string MoonNumber = "Moon's Number";
        public const string MoonId = "Moon's Id";
        public const string MoonMassExponent = "Moon's Mass Exponent";
        public const string MoonMassValue = "Moon's Mass Value";
        public const string PlanetMoonAverageTemperature = "Avg. Moon Temp. (K)";
        public const string PlanetAverageTemperature = "Planet Temp. (K)";
        public const string MoonTemperatureApiNote =
            "Note: the Solar System API currently returns avgTemp=0 for every moon, so moon averages show '-' until the dataset includes real moon temperatures.";
        public const string NoMoonTemperature = "-";
        public const string NoMoonsFound = "No moons found.";
        public const string NoPlanetsFound = "No planets found.";
        public const string NoPlanetsWithMoonsFound = "No planets with moons found.";
        public const string FileCreated = "The file is created in: ";
        public const string FolderCreated = "The folder is created in: ";
        public const string LoadingPlanets = "Loading planets and their moons...";
        public const string LoadingMoons = "Loading moons...";
        public const string WritingData = "Writing data...";
        public const string Done = "Done.";
        public const string MissingApiKey =
            "No Solar System API key was found. Set SOLAR_SYSTEM_API_KEY, user secrets, or appsettings.json. See README.md.";
        public const string UnauthorizedApi =
            "The Solar System API returned HTTP 401. Check that the API key is valid and sent as a Bearer token.";
    }
}
