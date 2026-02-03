namespace SampleApiDocker;

public sealed class AppOptions
{
    public const string SectionName = "App";
    public string ServiceName { get; set; } = "Sample API";
    public string EnvironmentLabel { get; set; } = "Development";
}