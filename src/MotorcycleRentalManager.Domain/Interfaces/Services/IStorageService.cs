namespace MotorcycleRentalManager.Domain.Interfaces.Services;

public interface IStorageService
{
    Task<string> UploadAsync(string fileName, Stream content, string contentType, CancellationToken ct = default);
}
