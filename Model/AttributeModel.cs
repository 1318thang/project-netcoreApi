using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project_ecommers.Model
{
    [Table("Attributes")]
    public class AttributeModel
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        // 👇 optional: navigation ngược lại
        public ICollection<CategoryAttributeModel> CategoryAttributes { get; set; }
    }
}
