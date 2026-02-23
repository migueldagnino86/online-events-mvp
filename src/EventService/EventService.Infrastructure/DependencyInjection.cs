using Amazon;
using Amazon.Runtime;
using Amazon.SimpleNotificationService;
using EventService.Application.Abstractions;
using EventService.Infrastructure.Caching;
using EventService.Infrastructure.Messaging;
using EventService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EventService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddEventServiceInfrastructure(this IServiceCollection services, IConfiguration cfg)
        {
            // -----------------------------
            // Persistence (Postgres)
            // -----------------------------
            services.AddDbContext<AppDbContext>(opt =>
                opt.UseNpgsql(cfg.GetConnectionString("Postgres")));

            // Expose base DbContext for Application handlers
            services.AddScoped<DbContext>(sp => sp.GetRequiredService<AppDbContext>());

            // -----------------------------
            // Redis cache
            // -----------------------------
            var redisEnabled = bool.TryParse(cfg["Redis:Enabled"], out var enabled) && enabled;

            if (redisEnabled)
            {
                var redisConn = cfg["Redis:ConnectionString"];
                if (string.IsNullOrWhiteSpace(redisConn))
                    throw new InvalidOperationException("Redis enabled but Redis:ConnectionString is missing.");

                services.AddStackExchangeRedisCache(o => o.Configuration = redisConn);

                services.AddSingleton<ICacheService, RedisCacheService>();
            }
            else
            {
                // Allow injection of nullable ICacheService? without forcing Redis
                services.AddSingleton<ICacheService?>(_ => null);
            }

            // -----------------------------
            // AWS SNS (Publish EventCreated)
            // -----------------------------
            var regionName = cfg["Aws:Region"] ?? "us-east-1";
            var accessKey = cfg["Aws:AccessKeyId"];
            var secretKey = cfg["Aws:SecretAccessKey"];

            var region = RegionEndpoint.GetBySystemName(regionName);

            // Local: use Basic creds if provided
            // ECS: fallback to Task Role / Instance Profile
            AWSCredentials creds = (!string.IsNullOrWhiteSpace(accessKey) && !string.IsNullOrWhiteSpace(secretKey))
                ? new BasicAWSCredentials(accessKey, secretKey)
                : FallbackCredentialsFactory.GetCredentials();

            services.AddSingleton<IAmazonSimpleNotificationService>(_ =>
                new AmazonSimpleNotificationServiceClient(creds, region));

            services.AddSingleton<IEventPublisher, SnsEventPublisher>();

            return services;
        }
    }
}
