using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PraticaEf.Application;
using PraticaEf.ConsoleApp;
using PraticaEf.Domain.Repositories;
using PraticaEf.Infrastructure.Data;
using PraticaEf.Infrastructure.Repositories;


var builder = Host.CreateApplicationBuilder(args);

// Registrar DbContext com Connection String do appsettings
builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(
    builder.Configuration.GetConnectionString("DioConnection"),
    b => b.MigrationsAssembly("PraticaEf.Infrastructure"))); // Nome do seu assembly

// // Registrar repositórios
builder.Services.AddScoped<IContatoRepository, ContatoRepository>();
builder.Services.AddScoped<ApplicationService>();

// // Registrar o Worker
builder.Services.AddHostedService<AppWorker>();
var host = builder.Build();

await host.RunAsync();