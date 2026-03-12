using CalculateBankInterest.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CalculateBankInterest;

public class Program
{
    public static async Task Main()
    {
        var serviceCollection = new ServiceCollection()
            .AddSingleton<IApplication, Application>();

        var serviceProvider = serviceCollection.BuildServiceProvider();

        var app = serviceProvider.GetRequiredService<IApplication>();
        app.Run();
    }
}
