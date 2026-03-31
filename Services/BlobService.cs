using Azure.Storage.Blobs;
using emailapi.Models;
using emailapi.Services;

public class BlobService : IBlobService
{
    private readonly BlobContainerClient _containerClient;

    public BlobService(IConfiguration config)
    {
        var blobSettings = config.GetSection("BlobSettings").Get<BlobSettings>();
        var connectionString =config["AZURE_BLOB_CONNECTION_STRING"];
        if (blobSettings == null || string.IsNullOrEmpty(blobSettings.ContainerName))
        {
            throw new Exception("BlobSettings or ContainerName is missing in configuration.");
        }
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new Exception("Azure Blob connection string is not set in environment variables.");
        }

        Console.WriteLine("Using container: " + blobSettings?.ContainerName);
        _containerClient = new BlobContainerClient(
            connectionString, 
            blobSettings.ContainerName
        ); 
    }
    public async Task<UploadResult> UploadAsync(IFormFile file)
    {
        var blobClient = _containerClient.GetBlobClient(Guid.NewGuid() + "_" + file.FileName);

        using var stream = file.OpenReadStream();
        await blobClient.UploadAsync(stream, overwrite: true);

        return new UploadResult
        {
            BlobUrl = blobClient.Uri.ToString()
        };
    }
}