using Bot.Data;
using Bot.Voice;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NetCord;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Services;
using NetCord.Hosting.Services.ApplicationCommands;
using NetCord.Hosting.Services.ComponentInteractions;
using NetCord.Services.ComponentInteractions;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("PostgresConnection") ??
                       throw new InvalidOperationException("`PostgresConnection` connection string not found");

builder.Logging
    .AddConsole();

builder.Services
    .AddDbContext<SoundboardDbContext>(options =>
        options.UseNpgsql(connectionString)
    )
    .AddDiscordGateway()
    .AddGatewayHandlers(typeof(Program).Assembly)
    .AddComponentInteractions<ButtonInteraction, ButtonInteractionContext>()
    .AddApplicationCommands()
    .AddSingleton<SoundService>();


var host = builder.Build();

// Apply pending migrations on every startup / deploy.
using (var scope = host.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<SoundboardDbContext>().Database.Migrate();
}

host.AddComponentInteraction<ButtonInteractionContext>("ping", () => "Pong!");

host.AddModules(typeof(Program).Assembly);

await host.RunAsync();