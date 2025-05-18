using beveikE_backend.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

public class FineCalculationHostedService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;

    public FineCalculationHostedService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }


  protected override async Task ExecuteAsync(CancellationToken stoppingToken)
{

    Console.Out.Flush();

    using var scope = _serviceProvider.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    var controller = new beveikE_backend.Controllers.FineController(dbContext);
    await controller.CalculateFines();

    Console.Out.Flush();
}


}
