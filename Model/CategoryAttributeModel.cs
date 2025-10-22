using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project_ecommers.Model
{
    [Table("CategoryAttributes")]
    public class CategoryAttributeModel
    {
        [Key]
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public int AttributeId { get; set; }
        // 👇 Navigation property — bạn thiếu dòng này nên .Attribute không ra
        public AttributeModel Attribute { get; set; }
    }
}
