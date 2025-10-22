using project_ecommers.Model;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace project_ecommers.DTO
{
    public class AttributeView
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        // 👇 optional: navigation ngược lại
        public ICollection<CategoryAttributeModel> CategoryAttributesView { get; set; }
    }
}
