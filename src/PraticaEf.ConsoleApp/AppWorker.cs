using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PraticaEf.Application;

namespace PraticaEf.ConsoleApp;

public class AppWorker : BackgroundService
{
    private readonly ILogger<AppWorker> _logger;
    private readonly IHostApplicationLifetime _lifetime;
    private readonly ApplicationService _appService;

    public AppWorker(ILogger<AppWorker> logger, IHostApplicationLifetime lifetime, ApplicationService appService)
    {
        _logger = logger;
        _lifetime = lifetime;
        _appService = appService;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            _logger.LogInformation("AppWorker started at: {time}", DateTimeOffset.Now);
            // Application logic goes here
            // await AdicionarContato("João Silva", "joao.silva@example.com");
            // await AdicionarContato("Maria Silva", "maria.silva@example.com");
            // await AdicionarContato("Antonio Antunes", "antonio.antunes@example.com");
            //await AtualizarContatoEmail(1, "novoemail@example.com");
            //await DeletarContato(1);
            //await ConsultarContato(1);
            await _appService.BuscarContatosPorNome("Silva");

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during execution.");

        }
        finally
        {
            _lifetime.StopApplication();
        }
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("AppWorker stopped at: {time}", DateTimeOffset.Now);
        return base.StopAsync(cancellationToken);
    }
}
