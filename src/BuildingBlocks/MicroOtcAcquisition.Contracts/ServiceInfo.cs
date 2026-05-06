namespace MicroOtcAcquisition.Contracts;

public sealed record ServiceInfo(
    string Name,
    string Description,
    string Environment,
    DateTimeOffset StartedAtUtc)
{
    public static ServiceInfo Create(string name, string description)
    {
        return new ServiceInfo(
            name,
            description,
            System.Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production",
            DateTimeOffset.UtcNow);
    }
}
