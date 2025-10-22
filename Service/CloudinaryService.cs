using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using project_ecommers.DTO;
using project_ecommers.Interface.IService;

namespace project_ecommers.Service
{
    public class CloudinaryService : ICloudinaryService
    {
        private readonly Cloudinary _cloudinary;
        public CloudinaryService(IConfiguration config)
        {
            var account = new Account(
                config["CloudinarySettings:CloudName"],  // ✅ đúng
                config["CloudinarySettings:ApiKey"],
                config["CloudinarySettings:ApiSecret"]
            );
            _cloudinary = new Cloudinary(account);
        }
        public async Task<bool> DeleteImageAsync(string publicId)
        {
            try
            {
                var result = await _cloudinary.DestroyAsync(new DeletionParams(publicId));
                return result.Result == "ok";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DeleteImageAsync] Error: {ex.Message}");
                throw;
            }
        }
        public async Task<UploadResultDto> UploadImageAsync(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    throw new ArgumentException("File không hợp lệ.");

                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(file.FileName, file.OpenReadStream()),
                    Folder = "products"
                };

                var result = await _cloudinary.UploadAsync(uploadParams);
                return new UploadResultDto
                {
                    Url = result.SecureUrl?.ToString(),
                    PublicId = result.PublicId
                };
            }
            catch(Exception ex)
            {
                Console.WriteLine($"[UploadImageAsync] Error: {ex.Message}");   
                throw;
            }
        }
    }
}
