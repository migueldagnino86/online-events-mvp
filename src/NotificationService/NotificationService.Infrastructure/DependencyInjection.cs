using Amazon;
using Amazon.Runtime;
using Amazon.SQS;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NotificationService.Application.Abstractions;
using NotificationService.Application.EventHandlers;
using NotificationService.Infrastructure.Messaging;
using NotificationService.Infrastructure.Persistence;
using NotificationService.Infrastructure.Sending;

namespace NotificationService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddNotificationServiceInfrastructure(this IServiceCollection services, IConfiguration cfg)
        {
            // -----------------------------
            // Persistence (Postgres) notifications_db
            // -----------------------------
            services.AddDbContext<NotificationDbContext>(opt =>
                opt.UseNpgsql(cfg.GetConnectionString("Postgres")));

            services.AddScoped<IProcessedMessageStore, ProcessedMessageStore>();

            // -----------------------------
            // App handler + notification sender
            // -----------------------------
            services.AddScoped<EventCreatedHandler>();
            services.AddSingleton<INotificationSender, ConsoleNotificationSender>();

            // -----------------------------
            // Messaging (SQS consumer)
            // -----------------------------
            services.AddSingleton<SqsConsumer>();

            // -----------------------------
            // AWS SQS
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

            services.AddSingleton<IAmazonSQS>(_ => new AmazonSQSClient(creds, region));

            return services;
        }
    }
