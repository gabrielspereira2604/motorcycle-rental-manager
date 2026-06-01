using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel.Args;
using MotorcycleRentalManager.Domain.Interfaces.Services;
using MotorcycleRentalManager.Infrastructure.Settings;

namespace MotorcycleRentalManager.Infrastructure.Storage;

public class MinioStorageService(IMinioClient minioClient, IOptions<MinioSettings> settings) : IStorageService
{
    private readonly string _bucketName = settings.Value.BucketName;

    public async Task<string> UploadAsync(string fileName, Stream content, string contentType, CancellationToken ct = default)
    {
        await EnsureBucketExistsAsync(ct);

        var putObjectArgs = new PutObjectArgs()
            .WithBucket(_bucketName)
            .WithObject(fileName)
            .WithStreamData(content)
            .WithObjectSize(content.Length)
            .WithContentType(contentType);

        await minioClient.PutObjectAsync(putObjectArgs, ct);

        return $"{_bucketName}/{fileName}";
    }

    private async Task EnsureBucketExistsAsync(CancellationToken ct)
    {
        var bucketExistsArgs = new BucketExistsArgs().WithBucket(_bucketName);
        var exists = await minioClient.BucketExistsAsync(bucketExistsArgs, ct);

        if (!exists)
        {
            var makeBucketArgs = new MakeBucketArgs().WithBucket(_bucketName);
            await minioClient.MakeBucketAsync(makeBucketArgs, ct);
        }
    }
}
