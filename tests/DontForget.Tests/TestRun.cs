using TUnit.Core;

namespace DontForget.Tests;

/// <summary>Starts Deployagram, then Kafka and the Schema Registry, once for the test run, and stops them at the end.</summary>
public static class TestRun
{
    public static DontForgetRunFixture Run { get; } = new DontForgetRunFixture();

    [BeforeEvery(HookType.TestSession)]
    public static Task StartAsync(TestSessionContext context) => Run.InitializeAsync();

    [AfterEvery(HookType.TestSession)]
    public static Task StopAsync(TestSessionContext context) => Run.DisposeAsync();
}
