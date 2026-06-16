using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RefactorTest.Core;
using RefactorTest.Core.Data;

namespace RefactorTest.Tests;

public class TestServiceProvider
{
    public IServiceProvider Provider { get; }

    public TestServiceProvider()
    {
        var services = new ServiceCollection();
        services.AddLogging(builder => builder.AddDebug());
        services.AddRefactorTestCore();
        Provider = services.BuildServiceProvider();
    }

    public T GetService<T>() where T : notnull
    {
        return Provider.GetRequiredService<T>();
    }

    public InMemoryDataStore GetDataStore()
    {
        return Provider.GetRequiredService<InMemoryDataStore>();
    }
}
