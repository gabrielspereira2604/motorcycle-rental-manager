namespace MotorcycleRentalManager.Infrastructure.Settings;

public class MongoDbSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public string NotificationsCollection { get; set; } = "motorcycle_notifications_2024";
}
