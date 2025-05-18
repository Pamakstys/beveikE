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
    while (!stoppingToken.IsCancellationRequested)
    {
        try
        {
            var now = DateTime.Now;
            var nextMidnight = now.Date.AddDays(1); // kitas vidurnaktis
            var delay = nextMidnight - now;

            Console.WriteLine($"Miegama iki {nextMidnight} ({delay.TotalMinutes:F1} minučių)");
            await Task.Delay(delay, stoppingToken); // laukiam iki vidurnakčio

            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            Console.WriteLine($"{DateTime.Now}: Skaičiuojamos baudos...");
            var controller = new beveikE_backend.Controllers.FineController(dbContext);
            await controller.CalculateFines();
            Console.WriteLine("Baudos sėkmingai suskaičiuotos ir išsaugotos.");
        }
        catch (TaskCanceledException)
        {
            // Pasibaigus aplikacijai – nutraukiama gražiai
            Console.WriteLine("Užduotis nutraukta.");
            break;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Klaida skaičiuojant baudas: {ex.Message}");
        }
    }
}


}
