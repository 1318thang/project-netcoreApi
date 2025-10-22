using StructuresOfClassFunction.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project_ecommers.Model
{
    [Table("products")]
    public class ProductModel
    {

        [Key]
        public required int id { get; set; }

       public  string? name { get; set; } 

        public  string description { get; set; }

        public decimal price { get; set; }

        public DateTime created_at { get; set; }

        public DateTime update_at { get; set; }
        public int stock { get; set; }
        [NotMapped]
        public string? PublicIdImageMain { get; set; }  // 👈 thêm dòng này
        [NotMapped]
        public string[]? PublicIdImageSecondary { get; set; } // 👈 thêm dòng này
        //public string category { get; set; }
        [NotMapped]
        public string? MainImage { get; set; }
        [NotMapped]
        public string[]? secondaryImage { get; set; }

        [NotMapped]
        public int[]? idImages { get; set; }
        //------------------------------------------------------------------------------------------------
        [NotMapped]
        public string? CategoryName { get; set; }
        [NotMapped]
        public List<ProductAttributeValuesModel>? Attributes { get; set; }

        [NotMapped]
        public List<string>? SubImages { get; set; }
        //[NotMapped]
        // Liên kết 1-nhiều
        public ICollection<ProductImages>? ProductImages { get; set; }


        // ✅ Quan hệ thật (1-nhiều)
        public ICollection<ProductAttributeValuesModel> ProductAttributeValues { get; set; }
    }
}
