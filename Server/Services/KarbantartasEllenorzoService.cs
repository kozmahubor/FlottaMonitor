using FlottaMonitor.Server.Data;
using FlottaMonitor.Shared;
using FlottaMonitor.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace FlottaMonitor.Server.Services;

public class KarbantartasEllenorzoService : BackgroundService
{
    private readonly ILogger<KarbantartasEllenorzoService> _logger;
    private readonly IServiceProvider _serviceProvider;

    public KarbantartasEllenorzoService(ILogger<KarbantartasEllenorzoService> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Karbantartás Ellenőrző Szolgáltatás elindult.");

        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Szervizperiódusok ellenőrzése...");

            // A BackgroundService egy singleton, míg a DbContext egy scoped service.
            // Ezért minden futáskor létre kell hozni egy új scope-ot, hogy lekérhessük a DbContext-et.
            using (var scope = _serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var lejartSzervizuJarmuvek = await dbContext.Gepjarmuvek
                    .Where(j => j.Allapot == Allapot.Uzemkepes && j.UtolsoSzerviz < DateTime.Now.AddMonths(-6))
                    .ToListAsync(stoppingToken);

                if (lejartSzervizuJarmuvek.Any())
                {
                    foreach (var jarmu in lejartSzervizuJarmuvek)
                    {
                        _logger.LogWarning($"A(z) {jarmu.Rendszam} rendszámú jármű szervize lejárt. Állapot átállítva 'Szervizre vár'-ra.");
                        jarmu.Allapot = Allapot.Szervizre_Vár;
                    }
                    await dbContext.SaveChangesAsync(stoppingToken);
                }
                else
                {
                    _logger.LogInformation("Nem található lejárt szervizű jármű.");
                }
            }

            // Várakozás 1 óráig a következő ellenőrzésig (demóhoz állítsd kisebbre, pl. 1 percre)
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            // Demóhoz: await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }

        _logger.LogInformation("Karbantartás Ellenőrző Szolgáltatás leáll.");
    }
}