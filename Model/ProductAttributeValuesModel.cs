using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project_ecommers.Model
{
    public class ProductAttributeValuesModel
    {
        [Key]
        public int id { get; set; }
        public int ProductId { get; set; }
        public int AttributeId { get; set; }
        public string  Value { get; set; }
        [NotMapped]
        public string[] ValuesForInsert { get; set; } = Array.Empty<string>(); // dùng để insert/update

        [NotMapped] // ✅ để EF không map vào DB
        public string? AttributeName { get; set; } // chỉ dùng khi select ra JOIN
                                                   // ✅ Navigation ngược lại
        [ForeignKey(nameof(ProductId))]
        public ProductModel Product { get; set; }

        public AttributeModel Attribute { get; set; }

    }
}
