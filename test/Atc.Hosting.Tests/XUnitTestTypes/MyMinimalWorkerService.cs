namespace Atc.Hosting.Tests.XUnitTestTypes;

/// <summary>
/// A worker whose options implement only the members an implementer must declare.
/// </summary>
public class MyMinimalWorkerService : BackgroundServiceBase<MyMinimalWorkerService>
{
    private int doWorkCallCount;

    public MyMinimalWorkerService(
        ILogger<MyMinimalWorkerService> logger,
        MyMinimalServiceOptions serviceOptions,
        IBackgroundServiceHealthService healthService)
        : base(
            logger,
            serviceOptions,
            healthService)
    {
    }

    public int DoWorkCallCount => Volatile.Read(ref doWorkCallCount);

    public override Task DoWorkAsync(CancellationToken stoppingToken)
    {
        Interlocked.Increment(ref doWorkCallCount);
        return Task.CompletedTask;
    }
}