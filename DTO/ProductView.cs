using project_ecommers.Model;
using StructuresOfClassFunction.DTO;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace project_ecommers.DTO
{
    public class ProductView
    {
        [Key]
        public int id { get; set; }
        public string? name { get; set; }
        public string? description { get; set; }
        public decimal? price { get; set; }
        public DateTime created_at { get; set; }
        public DateTime update_at { get; set; }
        public int stock { get; set; }
        //public string category { get; set; }
        public string? MainImage { get; set; }
        public string[]? secondaryImage { get; set; }
        // 🔹 Dùng để xoá ảnh trên Cloudinary (mỗi ảnh sẽ có publicId riêng)
        public string? PublicIdImageMain { get; set; }  // 👈 thêm dòng này
        public string[]? PublicIdImageSecondary { get; set; } // 👈 thêm dòng này
        // 🔹 Nhận file upload từ React
        public IFormFile? MainImageFile { get; set; }
        public List<IFormFile>? secondaryImagesFile { get; set; }
          // 🔹 Trường phụ nếu bạn cần gửi id list nào đó
        public int[]? ids { get; set; }
        // thuộc tính sản phẩm
        public string productAttributeValues { get; set; }
        //
        // Các trường không ánh xạ với DB  👇 Thêm 3 dòng này (phiên bản cho tầng View)
        [NotMapped]
        public string? CategoryName { get; set; }
        // Cac thuộc tính sản phẩm
        [NotMapped]
        public List<ProductAttributeValuesView>? Attributes { get; set; }
        [NotMapped]
        public List<string>? SubImages { get; set; }
        // Liên kết 1-nhiều
        //[JsonIgnore]
        public ICollection<ViewProductImage>? ViewProductImages { get; set; }
    }
}
