using project_ecommers.Model;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace project_ecommers.DTO
{
    public class ViewProductImage
    {
        public int id { get; set; }
        public int ProductId { get; set; }
        public string ImageUrl { get; set; }
        public bool IsMain { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? PublicId { get; set; }  // 👈 thêm dòng này
        // Navigation property
        [ForeignKey("ProductId")]
        [JsonIgnore]
        public ProductView? Product { get; set; } = null!;
    }
}
