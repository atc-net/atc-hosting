namespace Atc.Hosting.Tests.XUnitTestTypes;

/// <summary>
/// Schedule options that implement only the members an implementer must declare, like a class written for Atc.Hosting 2.x.
/// </summary>
public class MyMinimalScheduleServiceOptions : IBackgroundScheduleServiceOptions
{
    public string CronExpression { get; set; } = "* * * * *";

    public string? ServiceName { get; set; }
}