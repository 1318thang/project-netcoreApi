using Microsoft.EntityFrameworkCore;
using project_ecommers.Data;
using project_ecommers.Interface.IRepo;
using project_ecommers.Model;
using project_ecommers.Profiles.product;
using StructuresOfClassFunction.Interface;
using StructuresOfClassFunction.Interface.Repository;
using StructuresOfClassFunction.Models;
using System.Text.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace project_ecommers.Repository
{
    public class ProductRepo : IProRepo
    {
        private readonly AppDbContext _context;
        public ProductRepo(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(ProductModel entity)
        {
            try
            {
                var data = entity;

                await _context.Products.AddAsync((Model.ProductModel)entity);
                await _context.SaveChangesAsync();

                int idpro = entity.id; // ✅ EF tự gán Id sau khi SaveChangesAsync()

                if (!string.IsNullOrEmpty(entity.MainImage))
                {
                    _context.ProductImages.Add(new ProductImages
                    {
                        ProductId = idpro,
                        ImageUrl = entity.MainImage,
                        IsMain = true,
                        PublicId = entity.PublicIdImageMain,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });
                }
                // Nếu có danh sách ảnh phụ
                if (entity.secondaryImage != null && entity.secondaryImage.Length > 0)
                {
                    for (int i = 0; i < entity.secondaryImage.Length; i++)
                    {
                        string imgUrl = entity.secondaryImage[i];
                        string publicId = entity.PublicIdImageSecondary != null && entity.PublicIdImageSecondary.Length > i
                            ? entity.PublicIdImageSecondary[i]
                            : null;

                        if (!string.IsNullOrEmpty(imgUrl))
                        {
                            _context.ProductImages.Add(new ProductImages
                            {
                                ProductId = idpro,
                                ImageUrl = imgUrl,
                                IsMain = false,
                                PublicId = publicId, // ✅ Gán đúng PublicId từng ảnh
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow
                            });
                        }
                    }
                }
                // 4️⃣ Lưu tất cả ảnh
                await _context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                // Log or handle the exception as needed
                throw;
            }
        }

        public Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
        public async Task<IEnumerable<ProductModel>> GetAll()
        {
            try
            {
                // 1️⃣ Lấy tất cả products cơ bản
                var query = await _context.Products
                    .Select(p => new ProductModel
                    {
                        id = p.id,
                        name = p.name,
                        description = p.description,
                        price = p.price,
                        stock = p.stock,
                        created_at = p.created_at,
                        update_at = p.update_at
                    })
                    .ToListAsync();

                // 2️⃣ Lấy tất cả product images
                var images = await _context.ProductImages.ToListAsync();

                // 3️⃣ Lấy tất cả attributes + categoryAttributes
                var attributes = await _context.ProductAttributeValues
                    .Include(pav => pav.Attribute)
                        .ThenInclude(a => a.CategoryAttributes)
                    .ToListAsync();

                // 4️⃣ Map dữ liệu
                foreach (var product in query)
                {
                    // Main image
                    product.MainImage = images
                        .Where(i => i.ProductId == product.id && i.IsMain)
                        .Select(i => i.ImageUrl)
                        .FirstOrDefault();

                    // Sub images
                    product.SubImages = images
                        .Where(i => i.ProductId == product.id && !i.IsMain)
                        .Select(i => i.ImageUrl)
                        .Distinct()
                        .ToList();

                    // Lấy attributes
                    var productAttrs = attributes
                        .Where(a => a.ProductId == product.id)
                        .Select(a => new ProductAttributeValuesModel
                        {
                            AttributeName = a.Attribute.Name,
                            Value = a.Value
                        })
                        .ToList();

                    product.Attributes = productAttrs;

                    // Lấy category chính: category có nhiều attribute nhất
                    var categoryCounts = productAttrs
                        .Select(a => a.AttributeName) // đây chưa đúng, cần lấy từ CategoryAttributes
                        .SelectMany(attrName =>
                            attributes
                                .Where(att => att.ProductId == product.id && att.Attribute.Name == attrName)
                                .SelectMany(att => att.Attribute.CategoryAttributes.Select(ca => ca.CategoryName))
                        )
                        .GroupBy(c => c)
                        .Select(g => new { Category = g.Key, Count = g.Count() })
                        .OrderByDescending(g => g.Count)
                        .FirstOrDefault();

                    product.CategoryName = categoryCounts?.Category;
                }
                //return await query.ToListAsync();
                return query;
            }
            catch (Exception e) {
                throw new NotImplementedException();

            }
        }
        public Task<IEnumerable<ProductModel>> GetByCategoryAsync(int categoryId)
        {
            throw new NotImplementedException();
        }
        public async Task<ProductModel> GetByIdAsync(int id)
        {
            try
            {
                // Find the entity by id, then project to ProductModel
                var productEntity = await _context.Products
                    .Include(p => p.ProductImages)
                    .ToProductModel()
                    .FirstOrDefaultAsync(p => p.id == id);
                if (productEntity == null)
                    return null;

                // If you have a ToProductModel() extension, use it here
                // Otherwise, map manually
                return productEntity; // If Products is already of type ProductModel
                // If you need to map, replace with: return productEntity.ToProductModel();
            }
            catch (Exception e) {
                throw new NotImplementedException();
            }
        }
        public Task<IEnumerable<ProductModel>> GetByPriceRange(decimal min, decimal max)
        {
            throw new NotImplementedException();
        }
        public async Task<List<ProductModel>> GetHomeProductsAsync()
        {
            try
            {
                // 🧩 1️⃣ Lấy danh sách sản phẩm mới nhất (AsNoTracking để nhẹ bộ nhớ)
                var products = await _context.Products
                    .AsNoTracking()
                    .OrderByDescending(p => p.created_at)
                    .Take(18)
                    .Select(p => new
                    {
                        p.id,
                        p.name,
                        p.price,
                        p.description,
                        p.stock,
                        p.created_at,
                        p.update_at
                    })
                    .ToListAsync();

                // 🧩 2️⃣ Lấy danh sách ảnh (chạy sau để tránh lỗi song song)
                var images = await _context.ProductImages
                    .AsNoTracking()
                    .Where(i => i.IsMain || !i.IsMain)
                    .Select(i => new
                    {
                        i.ProductId,
                        i.ImageUrl,
                        i.IsMain,
                        i.id
                    })
                    .ToListAsync();

                // 🧠 3️⃣ Gộp dữ liệu lại
                var result = products.Select(p => new ProductModel
                {
                    id = p.id,
                    name = p.name,
                    price = p.price,
                    description = p.description,
                    stock = p.stock,
                    created_at = p.created_at,
                    update_at = p.update_at,

                    MainImage = images.FirstOrDefault(i => i.ProductId == p.id && i.IsMain)?.ImageUrl,
                    secondaryImage = images
                        .Where(i => i.ProductId == p.id && !i.IsMain)
                        .Select(i => i.ImageUrl)
                        .ToArray(),
                    idImages = images
                        .Where(i => i.ProductId == p.id && !i.IsMain)
                        .Select(i => i.id)
                        .ToArray()
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                // 👉 Ghi log hoặc debug thực tế
                Console.WriteLine($"[Repo Error] {ex.Message}");
                throw; // Ném lại lỗi gốc
            }
        }
        public async Task<List<ProductModel>> GetLatestProductsAsync()
        {
            try
            {
                return await _context.Products
                  .OrderByDescending(p => p.created_at)
                  .Take(5)
                  //.Select(p => (ProductModel)p) // Cast each ProductModel to Products
                  //.ToProductModel()
                  .Select(p => new ProductModel
                  {
                      id = p.id,
                      name = p.name,
                      price = p.price,
                      created_at = p.created_at,
                      MainImage = p.ProductImages.FirstOrDefault(i => i.IsMain).ImageUrl,
                      CategoryName = p.CategoryName
                  })
                  .ToListAsync();
            }
            catch (Exception e)
            {
                throw new NotImplementedException();
            }
        }
        public async Task<List<ProductModel>> GetProductsByNameAsync(string keyword, string filterJson)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))// 1️⃣ Nếu không có keyword => trả danh sách rỗng
                    return new List<ProductModel>();
                Dictionary<string, List<string>>? filters = null;  // 2️⃣ Parse JSON filter (nếu có)
                if (!string.IsNullOrWhiteSpace(filterJson))
                {
                    try
                    {
                        filters = JsonSerializer.Deserialize<Dictionary<string,List<string>>>(filterJson);
                    }
                    catch (JsonException)
                    {
                        filters = null;
                    }
                }
                var products = await _context.Products  // 3️⃣ Query cơ bản theo keyword (chỉ filter trên SQL)
                    .Include(p => p.ProductAttributeValues)
                        .ThenInclude(pav => pav.Attribute)
                      .Include(p => p.ProductImages) // ✅ chỉ cần include toàn bộ ảnh
                    .Where(p => p.name.Contains(keyword))
                    .ToListAsync();

                // 3️⃣ Gán ảnh chính & ảnh phụ cho mỗi product
                foreach (var product in products)
                {
                    var mainImage = product.ProductImages?.FirstOrDefault(img => img.IsMain);
                    var subImages = product.ProductImages?
                        .Where(img => !img.IsMain)
                        .Select(img => img.ImageUrl)
                        .ToList();

                    product.MainImage = mainImage?.ImageUrl;
                    product.secondaryImage = subImages?.ToArray() ?? Array.Empty<string>();
                }


                if (filters == null || !filters.Any())     // 4️⃣ Nếu không có filter => return toàn bộ
                    return products;
                //var lowerFilters = filters.ToDictionary( // 5️⃣ Lọc tiếp trong bộ nhớ (LINQ thuần)
                //    kv => kv.Key.ToLower(),
                //    kv => kv.Value.Select(v => v.ToLower()).ToList()
                //);
                var lowerFilters = filters
                    .Where(kv => kv.Value != null && kv.Value.Any()) // loại bỏ key có list rỗng
                    .ToDictionary(
                        kv => kv.Key.ToLower(),
                        kv => kv.Value.Select(v => v.ToLower()).ToList()
                    );
                if (!lowerFilters.Any()) // nếu tất cả list rỗng
                    return products;
                var attributeCount = lowerFilters.Count;
                var filteredProducts = products
                    .Where(p =>
                        p.ProductAttributeValues
                            .Where(pav =>
                                pav.Attribute != null &&
                                lowerFilters.ContainsKey(pav.Attribute.Name.ToLower()) &&
                                lowerFilters[pav.Attribute.Name.ToLower()]
                                    .Contains(pav.Value.ToLower())
                            )
                            .Select(pav => pav.Attribute.Name.ToLower())
                            .Distinct()
                            .Count() == attributeCount
                    )
                    .ToList();
                return filteredProducts;
            }
            catch (Exception e)
            {
                throw new Exception("Lỗi khi truy vấn sản phẩm: " + e.Message, e);
            }
        }
        public async Task<List<ProductModel>> GetProductsByIdsAsync(IEnumerable<int> ids)
        {
            try
            {
                return await _context.Products
                    .ToProductModel()
                    .Where(p => ids.Contains(p.id))
                    .ToListAsync();
            }
            catch (Exception e)
            {
                throw new NotImplementedException();
            }
        }
        public async Task UpdateAsync(ProductModel entity)
        {
            try
            {
                // 1️⃣ Tìm sản phẩm hiện có
                var existing = await _context.Products
                    .Include(p => p.ProductImages)
                    .FirstOrDefaultAsync(p => p.id == entity.id);
                if (existing == null)
                    throw new Exception($"Không tìm thấy sản phẩm có id = {entity.id}");
                // 2️⃣ Cập nhật thông tin cơ bản
                existing.name = entity.name;
                existing.description = entity.description;
                existing.price = entity.price;
                existing.stock = entity.stock;
                //existing.category = entity.category;
                existing.update_at = DateTime.Now;

                // 3️⃣ Xử lý ảnh chính
                var mainImage = existing.ProductImages?.FirstOrDefault(i => i.IsMain);
                if (!string.IsNullOrEmpty(entity.MainImage))
                {
                    // Nếu có ảnh chính mới => xóa ảnh chính cũ
                    if (mainImage != null)
                        _context.ProductImages.Remove(mainImage);
                    // Thêm ảnh chính mới
                    _context.ProductImages.Add(new ProductImages
                    {
                        ProductId = existing.id,
                        ImageUrl = entity.MainImage,
                        IsMain = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });
                }
                // 4️⃣ Xử lý ảnh phụ
                if (entity.secondaryImage != null)
                {
                    var oldSecondary = existing.ProductImages?
                        .Where(i => !i.IsMain)
                        .ToList() ?? new List<ProductImages>();

                    var newImages = entity.secondaryImage
                        .Where(img => !string.IsNullOrEmpty(img))
                        .ToList();
                    // 1️⃣ Xác định các ảnh cần xóa (chỉ tồn tại trong DB nhưng không có trong danh sách mới)
                    var imagesToDelete = oldSecondary
                        .Where(old => !newImages.Contains(old.ImageUrl))
                        .ToList();
                    if (imagesToDelete.Any())
                        _context.ProductImages.RemoveRange(imagesToDelete);

                    // 2️⃣ Xác định các ảnh mới cần thêm (chỉ có trong danh sách mới, chưa có trong DB)
                    var imagesToAdd = newImages
                        .Where(img => !oldSecondary.Any(old => old.ImageUrl == img))
                        .ToList();
                    foreach (var img in imagesToAdd)
                    {
                        _context.ProductImages.Add(new ProductImages
                        {
                            ProductId = existing.id,
                            ImageUrl = img,
                            IsMain = false,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        });
                    }

                    // 3️⃣ Các ảnh còn lại trong DB mà vẫn tồn tại trong newImages => giữ nguyên, không làm gì
                }
                // 4️⃣ Lưu thay đổi
                await _context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception($"Repo update error: {e.InnerException?.Message ?? e.Message}", e);
            }
        }
        public async Task<IEnumerable<ProductModel>> GetAllSecond()
        {
            try
            {
                var products = await _context.Products
                    .ToProductModel()
                    .ToListAsync();
                return products;
            }
            catch (Exception e)
            {
                throw new NotImplementedException();
            }
        }

        public async Task AddProductImagesAsync(int productId, IEnumerable<ProductImages> images)
        {
            try
            {
                var product = await _context.Products.FindAsync(productId);
                if (product == null)
                    throw new Exception($"Không tìm thấy sản phẩm có id = {productId}");
                foreach (var img in images)
                    {
                    img.ProductId = productId;
                    img.CreatedAt = DateTime.UtcNow;
                    img.UpdatedAt = DateTime.UtcNow;
                    img.IsMain = false;
                    _context.ProductImages.Add(img);
                }
                // 3️⃣ Thêm nhiều ảnh cùng lúc (tối ưu hơn Add trong vòng lặp)
                await _context.ProductImages.AddRangeAsync(images);
                await _context.SaveChangesAsync();

            }
            catch (Exception e)
            {
                throw;
            }
        }

        public async Task DeleteProductImagesAsync(IEnumerable<int> imageIds)
        {
            try
            {
                var imagesToDelete = await _context.ProductImages
                                      .Where(img => imageIds.Contains(img.id))
                                      .ToListAsync();

                if (imagesToDelete.Any())
                {
                    // Xóa tất cả ảnh này
                    _context.ProductImages.RemoveRange(imagesToDelete);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception e)
            {
                throw;
            }
        }

        public async Task<List<ProductModel>> SearchProductsWithDetailsJsonAsync(string keyword)
        {
            try
            {
                if (keyword == null || keyword == "") return new List<ProductModel>();
                keyword = keyword.ToLower();
                var matchedProducts = await (from p in _context.Products
                                             where EF.Functions.Like(p.name.ToLower(), $"%{keyword}%") //
                                                                                                       //|| EF.Functions.Like(p.description.ToLower(),$"%{keyword}%") 
                                             select new { p.id, p.name }).ToListAsync();
                // 2) Đếm số attribute liên quan giữa product và từng CategoryName
                var categoryCounts = from mp in matchedProducts
                                     join pav in _context.ProductAttributeValues on mp.id equals pav.ProductId
                                     join a in _context.Attributes on pav.AttributeId equals a.Id
                                     join ca in _context.CategoryAttributes on a.Id equals ca.AttributeId
                                     group ca by new { mp.id, ca.CategoryName } into g
                                     select new { ProductId = g.Key.id, CategoryName = g.Key.CategoryName, AttrCount = g.Count() };
                // 3) Chọn Category chính cho mỗi product
                var mainCategories = categoryCounts
                    .GroupBy(cc => cc.ProductId)
                    .Select(g => g
                       .OrderByDescending(x => x.AttrCount)
                       .ThenBy(x => x.CategoryName)
                       .FirstOrDefault())
                    .ToList();


                // 4) Lấy attributes chỉ thuộc Category chính của sản phẩm

                //var productAttributes = from pav in _context.ProductAttributeValues 
                //                        join a in _context.Attributes on pav.AttributeId equals a.Id 
                //                        join ca in _context.CategoryAttributes on a.Id equals ca.AttributeId 
                //                        join mc in mainCategories on new { pav.ProductId, CategoryName = ca.CategoryName } 
                //                            equals new { mc.ProductId, mc.CategoryName }
                //                        select new { pav.ProductId, a.Name, pav.Value };

                var productAttributesRaw = await (
                            from pav in _context.ProductAttributeValues
                            join a in _context.Attributes on pav.AttributeId equals a.Id
                            join ca in _context.CategoryAttributes on a.Id equals ca.AttributeId
                            select new { pav.ProductId, a.Name, pav.Value, ca.CategoryName }
                        ).ToListAsync();

                // JOIN với mainCategories trong bộ nhớ
                var productAttributes =
                    from pav in productAttributesRaw
                    join mc in mainCategories
                        on new { pav.ProductId, pav.CategoryName } equals new { mc.ProductId, mc.CategoryName }
                    select new { pav.ProductId, pav.Name, pav.Value };

                // 5) Gom ảnh phụ
                var subImages = await _context.ProductImages
                         .Where(pi => !pi.IsMain)
                         .GroupBy(pi => pi.ProductId)
                         .Select(g => new { ProductId = g.Key, SubImages = string.Join(", ", g.Select(x => x.ImageUrl)) })
                         .ToListAsync();
                // 6) Kết quả cuối cùng
                //var result = from mp in matchedProducts 
                //             join mc in mainCategories 
                //             on mp.id equals mc.ProductId into mcj from mc in mcj.DefaultIfEmpty() 
                //             join imgMain in _context.ProductImages.Where(x => x.IsMain) 
                //             on mp.id equals imgMain.ProductId into imgj from imgMain in imgj.DefaultIfEmpty() 
                //             join si in subImages 
                //             on mp.id equals si.ProductId into sij 
                //             from si in sij.DefaultIfEmpty() 
                //             select new { 
                //                 ProductId = mp.id, 
                //                 ProductName = mp.name, 
                //                 CategoryName = mc?.CategoryName, 
                //                 MainImage = imgMain?.ImageUrl, 
                //                 SubImages = si?.SubImages, 
                //                 Attributes = productAttributes
                //                       .Where(pa => pa.ProductId == mp.id) 
                //                       .Select(pa => new { pa.Name, pa.Value }) 
                //                       .ToList() 
                //             }; 
                // 7) Nếu muốn kết quả theo tên sản phẩm
                //var finalResult = result.OrderBy(r => r.ProductName).ToList();
                var finalResult =
                    from mp in matchedProducts
                    join mc in mainCategories on mp.id equals mc.ProductId into mcj
                    from mc in mcj.DefaultIfEmpty()
                    join imgMain in _context.ProductImages.Where(x => x.IsMain) on mp.id equals imgMain.ProductId into imgj
                    from imgMain in imgj.DefaultIfEmpty()
                    //join si in subImages on mp.id equals si.ProductId into sij
                    //from si in sij.DefaultIfEmpty()
                    select new
                    {
                        ProductId = mp.id,
                        ProductName = mp.name,
                        CategoryName = mc?.CategoryName,
                        //MainImage = imgMain?.ImageUrl,
                        //SubImages = si?.SubImages,
                        Attributes = productAttributes
                            .Where(pa => pa.ProductId == mp.id)
                            .Select(pa => new { pa.Name, pa.Value })
                            .ToList()
                    };

                return finalResult.Select(r => new ProductModel
                {
                    id = r.ProductId,
                    //name = r.ProductName,
                    //price = 0, // <-- FIX: Set a default value or retrieve the actual price if available
                    //description = string.Empty, // <-- FIX: Set a default value or retrieve the actual description if available
                    //created_at = DateTime.MinValue, // <-- FIX: Set a default value or retrieve the actual created_at if available
                    //update_at = DateTime.MinValue, // <-- FIX: Set a default value or retrieve the actual update_at if available
                    //stock = 0, // <-- FIX: Set a default value or retrieve the actual stock if available
                    CategoryName = r.CategoryName,
                    //MainImage = r.MainImage,
                    //SubImages = r.SubImages != null ? r.SubImages.Split(", ").ToList() : new List<string>(),
                    Attributes = r.Attributes.Select(a => new ProductAttributeValuesModel
                    {
                        AttributeName = a.Name,
                        Value = a.Value
                    }).ToList()
                }).ToList(); ;
            }
            catch (Exception e)
            {
                Console.WriteLine($"An error occurred: {e.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<(string AttributeName, string AttributeValue)>> GetUniqueAttributesByKeywordAsync(string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return Enumerable.Empty<(string AttributeName, string AttributeValue)>();

                keyword = keyword.ToLower();

                var query = (from p in _context.Products
                             where p.name.ToLower().Contains(keyword)
                             join pav in _context.ProductAttributeValues on p.id equals pav.ProductId
                             join a in _context.Attributes on pav.AttributeId equals a.Id
                             where !string.IsNullOrEmpty(pav.Value)
                             select new
                             {
                                 AttributeName = a.Name,
                                 AttributeValue = pav.Value
                             })
                             .AsEnumerable() // 👈 chuyển sang LINQ to Objects, sau đó Split được
                             .SelectMany(x => x.AttributeValue
                                 .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                 .Select(v => new
                                 {
                                     x.AttributeName,
                                     AttributeValue = char.ToUpper(v.Trim()[0]) + v.Trim().Substring(1)
                                 }))
                             .GroupBy(x => x.AttributeName)
                             .SelectMany(g => g.Select(v => new
                             {
                                 AttributeName = g.Key,
                                 AttributeValue = v.AttributeValue
                             }))
                             .Distinct()
                             .OrderBy(x => x.AttributeName)
                             .ThenBy(x => x.AttributeValue)
                             .ToList();

                var result = query
                    .Select(x => (x.AttributeName, x.AttributeValue))
                    .ToList();
                return result;

            }
            catch (Exception e)
            {
            Console.WriteLine($"An error occurred: {e.Message}");
                throw;
            }
        }

        public async  Task<List<ProductModel>> GetImageProductRandom(int maxProducts)
        {
            try
            {
                // 1️⃣ Lấy danh sách sản phẩm có ít nhất 1 ảnh chính
                var products = await _context.Products
                    .AsNoTracking()
                    .Where(p => p.ProductImages.Any(i => i.IsMain))
                    .Select(p => new
                    {
                        p.id,
                        p.name,
                        p.price
                    })
                    .ToListAsync();

                if (!products.Any()) return new List<ProductModel>();

                // 2️⃣ Lấy danh sách ảnh chính (tách riêng ra)
                var productIds = products.Select(p => p.id).ToList();

                var images = await _context.ProductImages
                    .AsNoTracking()
                    .Where(i => i.IsMain && productIds.Contains(i.ProductId))
                    .Select(i => new
                    {
                        i.ProductId,
                        i.ImageUrl
                    })
                    .ToListAsync();
                // 3️⃣ Random sản phẩm (random tại client side)
                var random = new Random();
                var randomProducts = products
                    .OrderBy(_ => random.Next())
                    .Take(maxProducts)
                    .ToList();
                // 4️⃣ Gộp kết quả thủ công (Manual Join)
                var result = randomProducts
                    .Select(p => new ProductModel
                    {
                        id = p.id,
                        name = p.name,
                        price = p.price,
                        MainImage = images.FirstOrDefault(i => i.ProductId == p.id)?.ImageUrl
                    })
                    .ToList();
                if (result.Count == 0) return new List<ProductModel>();
                return result;
            }
            catch (Exception e)
            {
                Console.WriteLine($"An error occurred: {e.Message}");
                throw;
            }
        }
    }
}