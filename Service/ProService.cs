using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Newtonsoft.Json;
using project_ecommers.DTO;
using project_ecommers.Interface.IRepo;
using project_ecommers.Interface.IService;
using project_ecommers.Model;
using StructuresOfClassFunction.DTO;
using StructuresOfClassFunction.Interface.Repository;
using StructuresOfClassFunction.Models;
using static System.Net.Mime.MediaTypeNames;

namespace project_ecommers.Service
{
    public class ProService : IProService
    {
        private readonly IProRepo _repo;
        private readonly IProductAttributeValuesRepo _productAttributeValuesRepo;
        private readonly IMapper _mapper;
        private readonly IProductImages _productImagesRepo;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IRedisService _redisService;
        public ProService(IProRepo repo, IMapper mapper, IProductImages productImages, ICloudinaryService cloudinaryService,
                          IProductAttributeValuesRepo productAttributeValuesRepo, IRedisService redisService)
        {
            _repo = repo;
            _mapper = mapper;
            _productImagesRepo = productImages;
            _cloudinaryService = cloudinaryService;
            _productAttributeValuesRepo = productAttributeValuesRepo;
            _redisService = redisService;
        }
        public Task AddProductImagesAsync(int productId, IEnumerable<ProductImages> images)
        {
            try
            {
                return _repo.AddProductImagesAsync(productId, images);
            }
            catch (Exception e)
            {
                throw;
            }
        }
        public async Task<ProductView> CreateAsync(ProductView entity, List<ProductAttributeValuesView> attributes)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));
            try
            {
                // Mapping DTO -> Model
                entity.created_at = DateTime.Now;
                entity.update_at = DateTime.Now;
                var model = _mapper.Map<ProductModel>(entity);
                await _repo.AddAsync(model);
                int productId = model.id; // ✅ Lấy ID product mới thêm
                                          // thêm thuộc tính cho sản phẩm
                                          // Thêm thuộc tính cho sản phẩm
                if (attributes != null && attributes.Any())
                {
                    var modelAttributes = new List<ProductAttributeValuesModel>();

                    foreach (var attr in attributes)
                    {
                        // Nếu attr.Value là JSON mảng => tách từng phần tử
                        if (!string.IsNullOrWhiteSpace(attr.Value) && attr.Value.StartsWith("["))
                        {
                            // Deserialize JSON thành mảng string
                            var values = JsonConvert.DeserializeObject<List<string>>(attr.Value);

                            foreach (var val in values)
                            {
                                modelAttributes.Add(new ProductAttributeValuesModel
                                {
                                    ProductId = productId,
                                    AttributeId = attr.AttributeId,
                                    Value = val
                                });
                            }
                        }
                        else
                        {
                            // Nếu chỉ là giá trị đơn
                            modelAttributes.Add(new ProductAttributeValuesModel
                            {
                                ProductId = productId,
                                AttributeId = attr.AttributeId,
                                Value = attr.Value
                            });
                        }
                    }
                    await _productAttributeValuesRepo.AddProAttributeAsync(productId, modelAttributes);
                }

                // Mapping ngược Model -> DTO nếu muốn trả lại dữ liệu mới
                var dtoResult = _mapper.Map<ProductView>(model);
                return dtoResult;
            }
            catch(Exception e)
            {
                // Ghi log nếu có logger
                Console.WriteLine($"Lỗi khi tạo Product: {e.Message}");
                throw; // Ném lại lỗi gốc để controller xử lý

            }
        }
        public Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task DeleteProductImagesAsync(IEnumerable<int> imageIds)
        {
            try
            {
                var images = await _productImagesRepo.GetImagesByIdsAsync(imageIds);
                if (!images.Any())
                    throw new KeyNotFoundException("No images found for the given IDs.");
                // 2️⃣ Xóa từng ảnh trên Cloudinary
                foreach (var img in images)
                {
                    if (!string.IsNullOrEmpty(img.PublicId))
                    {
                        await _cloudinaryService.DeleteImageAsync(img.PublicId);
                    }
                }
                //Gọi repository để xóa
                await _repo.DeleteProductImagesAsync(imageIds);
            }
            catch (Exception e)
            {
                throw;
            }

        }
        public Task<IEnumerable<ProductView>> Filter<T>(T filter)
        {
            throw new NotImplementedException();
        }
        public async Task<IEnumerable<ProductView>> GetAllAsync()
        {
            try
            {
                var products = await _repo.GetAll();
                // Map Products to ProductDTO
                var dtos = _mapper.Map<IEnumerable<ProductView>>(products);
                return dtos;
            }
            catch (Exception e) 
            {
                // Ghi log nếu có logger
                Console.WriteLine($"Get Data error  Product: {e.Message}");
                throw; // Ném lại lỗi gốc để controller xử lý
            }
        }
        public async Task<ProductView?> GetByIdAsync(int id)
        {
            if(id < 0)
                throw new ArgumentNullException(nameof(id));
            try
            {
                var model = await _repo.GetByIdAsync(id);

                // AutoMapper sẽ map Model -> DTO
                var dto = _mapper.Map<ProductView>(model);
                return dto;

            }
            catch (Exception e) {
                throw new NotImplementedException();
            }
        }
        public Task<IEnumerable<ProductView>> GetByPriceRange(decimal min, decimal max)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ProductView>> GetDiscountedProducts()
        {
            throw new NotImplementedException();
        }
        public async Task<List<ProductView>> GetHomeProductsAsync()
        {
            {
                try
                {
                    var products = await _repo.GetHomeProductsAsync();
                    // Map Products to ProductDTO
                    var views = _mapper.Map<List<ProductView>>(products); // map trực tiếp
                    return views;
                }
                catch (Exception e)
                {
                    throw new NotImplementedException();

                }
            }
        }

        public Task<List<ProductModel>> GetImageProductRandom(int maxProducts)
        {
            try
            {
                var result =  _repo.GetImageProductRandom(maxProducts);
                return result;
            }
            catch(Exception e)
            {
             Console.WriteLine($"[GetImageProductRandom] Error: {e.Message}");
                throw;
            }
        }

        public async Task<List<ProductView>> GetLatestProductsAsync()
        {
            try
            {
                var products = await _repo.GetLatestProductsAsync();
                // Map Products to ProductDTO
                var views = _mapper.Map<List<ProductView>>(products); // map trực tiếp
                return views;
            }
            catch(Exception e)
            {
                throw new NotImplementedException();

            }
            throw new NotImplementedException();
        }

        public async Task<List<ProductView>> GetProductsByNameAsync(string namepro, string? filterJson)
        {
            try
            {
                if (string.IsNullOrEmpty(namepro))  return new List<ProductView>(); // trả về list rỗng thay vì null
                string cacheKey = $"products:{namepro.ToLower()}";

                // 1 Check Redis have cache or not
                //var cached = await _redisService.GetCacheAsync<List<ProductView>>(cacheKey);
                //if (cached != null)
                //{
                //    Console.WriteLine($"[CACHE HIT] {cacheKey}");
                //    return cached;
                //}
                //2. If check or  not  in cache, get DB
                // Nếu repo trả về null, chuyển thành list rỗng để client dễ xử lý
                var products = await _repo.GetProductsByNameAsync(namepro, filterJson);
                // productsKey is likely List<ProductModel>, so map to List<ProductView>
                var views = products != null ? _mapper.Map<List<ProductView>>(products) : new List<ProductView>();

                //Save result into Redis
                if (views.Any())
                {
                    await _redisService.SetCacheAsync(cacheKey, views, TimeSpan.FromMinutes(10));
                    Console.WriteLine($"[CACHE SET] {cacheKey}");
                }
                return views;
            }
            catch (Exception ex)
            {
                // Log lại lỗi thật, không throw NotImplementedException (vì sai mục đích)
                Console.WriteLine($"[GetProductsByNameAsync] Error: {ex.Message}");
                throw; // hoặc throw new CustomException("Lỗi khi lấy sản phẩm");
            }
        }

        public async Task<IEnumerable<AttributeValueDto>> GetUniqueAttributesByKeywordAsync(string keyword)
        {
            try
            {
                var data = await _repo.GetUniqueAttributesByKeywordAsync(keyword);
                var dtoList = data.Select(x => new AttributeValueDto
                {
                    AttributeName = x.AttributeName,
                    AttributeValue = x.AttributeValue
                }).ToList();
                return dtoList;
            }
            catch (Exception e)
            {
                Console.WriteLine($"[GetUniqueAttributesByKeywordAsync] Error: {e.Message}");
                throw;
            }
        }

        public Task<IEnumerable<ProductView>> Search(string keyword)
        {
            throw new NotImplementedException();
        }

        public async Task<List<ProductView>> SearchProductsWithDetailsJsonAsync(string keyword)
        {
            try
            {
                var result = await _repo.SearchProductsWithDetailsJsonAsync(keyword);
                var dataMapping = _mapper.Map<List<ProductView>>(result);
                return dataMapping;
            }
            catch(Exception e)
            {
                Console.WriteLine($"[SearchProductsWithDetailsAsync] Error: {e.Message}");
                throw ;
            }
        }

        public async Task UpdateAsync(ProductView entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));
            try
            {
                var existing = await _repo.GetByIdAsync(entity.id);

                if (existing == null)
                    throw new KeyNotFoundException($"Product with Id={entity.id} not found");
                // Map partial update by AutoMapper
                //System.Diagnostics.Debug.WriteLine($"Before map: dto.name = {entity}");
                _mapper.Map(entity, existing);
                System.Diagnostics.Debug.WriteLine($"After map: existing.name = {existing.name}");

                existing.update_at = DateTime.Now;
                await _repo.UpdateAsync(existing);
            }
            catch (Exception e)
            {
                throw new Exception($"UpdateAsync service error: {e.InnerException?.Message ?? e.Message}", e);
            }
        }
    }
}
