using project_ecommers.Model;

namespace project_ecommers.DTO
{
    public class CategoryAttributeView
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public int AttributeId { get; set; }
        // 👇 Navigation property — bạn thiếu dòng này nên .Attribute không ra
        public AttributeView AttributeView { get; set; }
    }
}
