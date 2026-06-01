using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Minio;
using MongoDB.Driver;
using MotorcycleRentalManager.Domain.Interfaces.Repositories;
using MotorcycleRentalManager.Domain.Interfaces.Services;
using MotorcycleRentalManager.Infrastructure.Messaging;
using MotorcycleRentalManager.Infrastructure.Messaging.Consumers;
using MotorcycleRentalManager.Infrastructure.MongoDB;
using MotorcycleRentalManager.Infrastructure.Persistence;
using MotorcycleRentalManager.Infrastructure.Persistence.Repositories;
using MotorcycleRentalManager.Infrastructure.Settings;
using MotorcycleRentalManager.Infrastructure.Storage;

namespace MotorcycleRentalManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddPostgres(configuration);
        services.AddMongoDb(configuration);
        services.AddRabbitMq(configuration);
        services.AddMinio(configuration);

        services.AddScoped<IMotorcycleRepository, MotorcycleRepository>();
        services.AddScoped<IDeliveryDriverRepository, DeliveryDriverRepository>();
        services.AddScoped<IRentalRepository, RentalRepository>();
        services.AddScoped<IMotorcycleNotificationRepository, MotorcycleNotificationRepository>();
        services.AddScoped<IStorageService, MinioStorageService>();
        services.AddScoped<IMessagePublisher, RabbitMqMessagePublisher>();

        return services;
    }

    private static void AddPostgres(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PostgreSQL")
            ?? throw new InvalidOperationException("PostgreSQL connection string is missing.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));
    }

    private static void AddMongoDb(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MongoDbSettings>(configuration.GetSection("MongoDb"));

        var connectionString = configuration["MongoDb:ConnectionString"]
            ?? throw new InvalidOperationException("MongoDB connection string is missing.");

        services.AddSingleton<IMongoClient>(_ => new MongoClient(connectionString));
    }

    private static void AddRabbitMq(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMassTransit(x =>
        {
            x.AddConsumer<Motorcycle2024NotificationConsumer>();

            x.UsingRabbitMq((ctx, cfg) =>
            {
                cfg.Host(configuration["RabbitMq:Host"] ?? "localhost", "/", h =>
                {
                    h.Username(configuration["RabbitMq:Username"] ?? "guest");
                    h.Password(configuration["RabbitMq:Password"] ?? "guest");
                });

                cfg.ConfigureEndpoints(ctx);
            });
        });
    }

    private static void AddMinio(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MinioSettings>(configuration.GetSection("Minio"));

        var minioSettings = configuration.GetSection("Minio").Get<MinioSettings>()
            ?? throw new InvalidOperationException("MinIO settings are missing.");

        services.AddSingleton<IMinioClient>(_ =>
            new MinioClient()
                .WithEndpoint(minioSettings.Endpoint)
                .WithCredentials(minioSettings.AccessKey, minioSettings.SecretKey)
                .WithSSL(minioSettings.WithSsl)
                .Build());
    }
}
