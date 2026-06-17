using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RefactorTest.Core;

namespace RefactorTest.Tests;

public class TestFixture
{
    public IServiceProvider Provider { get; } = new ServiceCollection()
        .AddLogging(b => b.AddDebug())
        .AddRefactorTestCore()
        .BuildServiceProvider();

    public T Get<T>() where T : notnull => Provider.GetRequiredService<T>();
}
