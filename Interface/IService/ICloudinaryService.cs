using project_ecommers.DTO;

namespace project_ecommers.Interface.IService
{
    public interface ICloudinaryService
    {
        Task<UploadResultDto> UploadImageAsync(IFormFile file);
        Task<bool> DeleteImageAsync(string publicId);
    }
}
