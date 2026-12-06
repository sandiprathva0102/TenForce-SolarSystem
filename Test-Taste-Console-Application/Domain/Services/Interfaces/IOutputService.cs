namespace Test_Taste_Console_Application.Domain.Services.Interfaces
{
    /// <summary>
    /// Writes Solar System OpenData results to a destination (console or file).
    /// Destination-specific classes implement this contract so Program does not care where the data goes.
    /// </summary>
    public interface IOutputService
    {
        void WriteAllPlanetsAndTheirMoons();
        void WriteAllMoonsAndTheirMass();
        void WriteAllPlanetsAndTheirAverageMoonTemperature();
    }
}
