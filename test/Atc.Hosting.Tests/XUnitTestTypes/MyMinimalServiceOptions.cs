namespace Atc.Hosting.Tests.XUnitTestTypes;

/// <summary>
/// Options that implement only the members an implementer must declare, like a class written for Atc.Hosting 2.x.
/// </summary>
public class MyMinimalServiceOptions : IBackgroundServiceOptions
{
    public ushort StartupDelaySeconds { get; set; }

    public ushort RepeatIntervalSeconds { get; set; } = 1;

    public string? ServiceName { get; set; }
}