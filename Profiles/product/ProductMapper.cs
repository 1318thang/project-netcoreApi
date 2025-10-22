using project_ecommers.DTO;
using project_ecommers.Model;

namespace project_ecommers.Profiles.product
{
    public static  class ProductMapper
    {
        // Mapping Product -> ProductModel
        // Mapping ProductView -> ProductModel
        public static IQueryable<ProductModel> ToProductModel(this IQueryable<ProductModel> query)
        {
            return query.Select(p => new ProductModel
            {
                id = p.id,
                name = p.name,
                price = p.price,
                description = p.description,
                //category = p.category,
                stock = p.stock,
                created_at = p.created_at,
                update_at = p.update_at,
                MainImage = p.ProductImages
                             .Where(i => i.IsMain)
                             .Select(i => i.ImageUrl)
                             .FirstOrDefault(),
                secondaryImage = p.ProductImages
                                  .Where(i => !i.IsMain)
                                  .Select(i => i.ImageUrl)
                                  .ToArray(),
                idImages = p.ProductImages
                       .Where(i => i.ProductId == p.id && !i.IsMain)
                                  .Select(i => i.id)
                                  .ToArray(),
            });
        }
    }
}
