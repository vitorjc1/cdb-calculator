namespace CdbCalculator.Api.Routes;

public static class ApiRoutes
{
    public static class Prefix
    {
        public const string Api = "api";
    }

    public static class Cdb
    {
        public const string Base = Prefix.Api + "/cdb";
        public const string Calculate = "calculate";
    }
}
