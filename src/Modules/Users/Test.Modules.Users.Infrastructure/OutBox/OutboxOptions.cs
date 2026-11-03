namespace Test.Modules.Users.Infrastructure.OutBox;

internal sealed class OutboxOptions
{
    public int IntervalInSeconds { get; init; }
    public int BatchSize { get; init; }
}
