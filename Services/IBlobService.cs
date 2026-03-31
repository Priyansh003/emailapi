using Microsoft.AspNetCore.Http;

namespace emailapi.Services
{
    public interface IBlobService
    {
        Task<UploadResult> UploadAsync(IFormFile file);
    }
    public class UploadResult
    {
        public string BlobUrl { get; set; }
    }
}