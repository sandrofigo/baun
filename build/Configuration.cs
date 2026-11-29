sealed class Configuration(string value) : Enumeration<Configuration, string>(value)
{
    public static readonly Configuration Debug = new("Debug");
    public static readonly Configuration Release = new("Release");
}
