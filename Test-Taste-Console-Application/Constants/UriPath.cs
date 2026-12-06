namespace Test_Taste_Console_Application.Constants
{
    public static class UriPath
    {
        public const string BaseUri = "https://api.le-systeme-solaire.net";
        private const string BodiesUri = "/rest/bodies";

        public const string GetAllPlanetsWithMoonsQueryParameters =
            BodiesUri + "?data=id,semiMajorAxis,avgTemp,moons,moon,rel&filter[]=isPlanet,neq,false";

        // avgTemp is requested here so moon temperature is available without a second round of per-moon calls.
        public const string GetAllMoonsWithMassAndTemperatureQueryParameters = BodiesUri +
            "?data=id,mass,massValue,massExponent,avgTemp&filter[]=aroundPlanet,gt,null";

        public const string GetMoonByIdQueryParameters = BodiesUri + "/";
    }
}
