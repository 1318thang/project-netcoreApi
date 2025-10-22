using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project_ecommers.DTO
{
    public class ProductAttributeValuesView
    {
        [Key]
        public int id { get; set; }
        public int ProductId { get; set; }
        public int AttributeId { get; set; }
        public string Value { get; set; } = null!;
        //[NotMapped]
        [JsonProperty("value")]
        public string[] ValuesForInsert { get; set; } = Array.Empty<string>(); // dùng để insert/update

        [NotMapped] // ✅ để EF không map vào DB
        public string? AttributeName { get; set; } // chỉ dùng khi select ra JOIN
    }
}
