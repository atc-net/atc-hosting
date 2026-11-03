namespace Atc.Hosting;

/// <summary>
/// The options shared by all background services, used by <see cref="IBackgroundServiceOptions"/>
/// and <see cref="IBackgroundScheduleServiceOptions"/>.
/// </summary>
public interface IBackgroundServiceBaseOptions
{
    /// <summary>
    /// Gets or sets the name of the service.
    /// When <see langword="null"/>, the name of the service type is used.
    /// </summary>
    public string? ServiceName { get; set; }

    /// <summary>
    /// Gets a value indicating whether the service is enabled. Defaults to <see langword="true"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// When <see langword="false"/>, the service does no work: <see cref="BackgroundServiceBase{T}"/> and
    /// <see cref="BackgroundScheduleServiceBase{T}"/> return from <c>ExecuteAsync</c> immediately and don't report a running state.
    /// When the service is registered through <c>AddBackgroundService</c> or <c>AddBackgroundScheduleService</c>,
    /// it isn't registered as a hosted service at all.
    /// </para>
    /// <para>
    /// The interface provides the default, so an options class doesn't have to declare it. To switch the service off from
    /// configuration, the class must declare the property, because the configuration binder only sets properties the class declares:
    /// derive from <see cref="DefaultBackgroundServiceOptions"/> or <see cref="DefaultBackgroundScheduleServiceOptions"/>,
    /// or declare <c>public bool Enabled { get; set; } = true;</c>. Without <c>= true</c>, the declared property defaults to
    /// <see langword="false"/> and the service is disabled unless the configuration enables it.
    /// </para>
    /// </remarks>
    public bool Enabled => true;

    /// <summary>
    /// Gets the maximum duration, in seconds, of a single unit of work before the service is reported as not running.
    /// Defaults to <see langword="null"/>: no limit.
    /// </summary>
    /// <remarks>
    /// <para>
    /// When a single <c>DoWorkAsync</c> run lasts longer than this, the service stops reporting itself as running until the run completes,
    /// so a hung run makes the service unhealthy. The run itself isn't cancelled.
    /// When <see langword="null"/>, there is no limit, and a hung run keeps reporting the service as running.
    /// </para>
    /// <para>
    /// To set it from configuration, the options class must declare the property, like <see cref="Enabled"/>.
    /// </para>
    /// </remarks>
    public ushort? MaxWorkDurationSeconds => null;
}