using project_ecommers.Model;
using System.Text.Json;

namespace project_ecommers.Helper
{
    public class SerializeAttributesHelper
    {
        public static string SerializeAttributes(List<ProductAttributeValuesModel>? attrs)
        {
            return JsonSerializer.Serialize(attrs ?? new List<ProductAttributeValuesModel>());
        }
    }
}
