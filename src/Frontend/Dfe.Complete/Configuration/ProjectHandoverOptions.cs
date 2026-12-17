namespace Dfe.Complete.Configuration;

public class ProjectHandoverOptions
{
    public const string Section = "ProjectHandover";
    public int RefreshIntervalSeconds { get; set; } = 20;
    public int TimeoutThresholdSeconds { get; set; } = 90;
}