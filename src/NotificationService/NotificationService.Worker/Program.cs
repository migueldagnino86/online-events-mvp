using Microsoft.EntityFrameworkCore;
using NotificationService.Infrastructure;
using NotificationService.Infrastructure.Persistence;
using NotificationService.Worker.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddNotificationServiceInfrastructure(builder.Configuration);

// Apply migrations at startup (OK for MVP; in prod pipeline)
using (var scope = builder.Services.BuildServiceProvider().CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
    db.Database.Migrate();
}

builder.Services.AddHostedService<NotificationWorker>();

await builder.Build().RunAsync();
