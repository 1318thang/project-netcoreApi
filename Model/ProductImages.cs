using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace project_ecommers.Model
{
    [Table("ProductImages")]
    public class ProductImages
    {
        public int id { get; set; }
        public int ProductId { get; set; }
        public string ImageUrl { get; set; }
        public bool IsMain { get; set; }
        public DateTime CreatedAt { get; set; }

        [Column("UpdateAt")]
        public DateTime UpdatedAt { get; set; }
        public string? PublicId { get; set; }   // ✅ Thêm dòng này
        // Navigation property
        [ForeignKey("ProductId")]
        [JsonIgnore]
        public ProductModel? Product { get; set; } = null!;  
    }
}
