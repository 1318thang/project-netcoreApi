using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using project_ecommers.DTO;
using project_ecommers.Hubs;
using project_ecommers.Interface.IService;
using project_ecommers.Model;
using project_ecommers.Service;
using StructuresOfClassFunction.Interface.Service;
using System.Threading.Tasks;
using System.Text.Json;

namespace project_ecommers.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly IProService _proService;
        private readonly ICartService _cartService;
        private readonly IHubContext<ProductHub> _hubContext;
        private readonly ICloudinaryService _cloudinaryService;
        public HomeController(IProService proService, IHubContext<ProductHub> hubContext, ICartService cartService, ICloudinaryService cloudinaryService)
        {
            _proService = proService;
            _cartService = cartService;
            _hubContext = hubContext;
            _cloudinaryService = cloudinaryService;
        }
        [HttpGet("productshome")]
        public async Task<IActionResult> GetHomeProducts()
        {
            try
            {
                var data = await _proService.GetHomeProductsAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("search")]
        public async Task<IActionResult> SearchProducts([FromQuery] string name, [FromQuery] string? filterJson)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                    return Ok(new List<ProductModel>()); // không có dữ liệu thì trả rỗng
                                                         // Deserialize lại thành Dictionary<string, List<string>>
                var data = await _proService.GetProductsByNameAsync(name, filterJson);
                return Ok(data);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("products")]
        public async Task<IActionResult> AddProduct([FromForm] ProductView entity)
        {
            // tạo mới sản phẩm
            try
            {
                if (entity == null)
                    return BadRequest("Product data is required");

                //var attributes = JsonConvert.DeserializeObject<List<ProductAttributeValuesView>>(entity.productAttributeValues);
                var attributesList = JsonConvert.DeserializeObject<List<ProductAttributeValuesView>>(entity.productAttributeValues);

                foreach (var attr in attributesList)
                {
                    // Chuyển mảng sang JSON string để lưu DB
                    attr.Value = JsonConvert.SerializeObject(attr.ValuesForInsert);
                }


                //upload image to cloudinary
                string imageUrl = null;
                string publicId = null;
                // Upload main image if exists
                if (entity.MainImageFile != null)
                {
                    // Assuming MainImage is a string containing the file path or URL.
                    // If it's a file path, use File.OpenRead to get the stream and Path.GetFileName to get the file name.
                    var uploadResult = await _cloudinaryService.UploadImageAsync(entity.MainImageFile);
                    entity.MainImage = uploadResult.Url; // Assuming uploadResult is a string containing the image URL
                    entity.PublicIdImageMain = uploadResult.PublicId;
                }
                // Upload secondary images if exist
                if (entity.secondaryImagesFile != null)
                {
                    var uploadImages = new List<ViewProductImage>();
                    var urls = new List<string>();// url image secondary array
                    var publicIds = new List<string>();// publicId image secondary array
                    foreach (var file in entity.secondaryImagesFile)
                    {
                        // Upload each image file to Cloudinary
                        var uploadResult = await _cloudinaryService.UploadImageAsync(file);
                        // Add each uploaded image to the list
                        uploadImages.Add(new ViewProductImage
                        {
                            ImageUrl = uploadResult.Url,
                            PublicId = uploadResult.PublicId,
                            ProductId = entity.id,

                        });
                        // url for secondaryImage array
                        urls.Add(uploadResult.Url);
                        publicIds.Add(uploadResult.PublicId);
                    }
                    // Assign the list of uploaded images secondary to the entity
                    entity.secondaryImage = urls.ToArray();
                    entity.PublicIdImageSecondary = publicIds.ToArray();
                }
                // Save product to database
                var result = await _proService.CreateAsync(entity, attributesList);

                // 🔹 broadcast realtime

                await _hubContext.Clients.All.SendAsync("ReviceProduct", result);
                //await _hubContext.Clients.Group(entity.category).SendAsync("ReviceProduct", result);
                return Ok(result);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }
        [HttpGet("products/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var data = await _proService.GetByIdAsync(id);
                if (data == null)
                    return NotFound($"Product with ID {id} not found.");
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("products/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductView productView)
        {
            try
            {
                if (productView == null || id != productView.id)
                    return BadRequest("Invalid product data.");

                await _proService.UpdateAsync(productView);
                return Ok(productView);

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        // Cart Section
        [Authorize(Roles = "User, Admin")]
        [HttpPost("cart")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartRequestDTO request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request data is required");
                var updatedCart = await _cartService.AddToCartAsync(request);
                return Ok(updatedCart);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }
        [Authorize(Roles = "User, Admin")]
        [HttpPut("cart")]
        public async Task<IActionResult> UpdateCartItem([FromBody] AddToCartRequestDTO request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request data is required");
                var updatedCart = await _cartService.UpdateCartAsync(request);
                if (updatedCart == null)
                    return NotFound($"Cart item with ID {request.CartId} not found.");
                return Ok(updatedCart);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }
        [Authorize(Roles = "User, Admin")]
        [HttpGet("cart/{userId}")]
        public async Task<IActionResult> GetCart(int userId)
        {
            try
            {
                var cartItems = await _cartService.GetCartWithProductsByUserService(userId);
                return Ok(cartItems);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }
        [Authorize(Roles = "User, Admin")]
        [HttpDelete("cart/{id}")]
        public async Task<IActionResult> RemoveFromCart(int id)
        {
            try
            {
                var success = await _cartService.RemoveFromCartAsync(id);
                if (!success)
                    return NotFound($"Cart item with ID {id} not found.");
                return Ok(new { Message = "Item removed from cart successfully." });
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("images")]
        public async Task<IActionResult> DeleteProductImages([FromBody] IEnumerable<int> imageIds)
        {
            if (imageIds == null || !imageIds.Any())
            {
                return BadRequest("No image IDs provided.");
            }

            try
            {


                await _proService.DeleteProductImagesAsync(imageIds);
                return Ok(new { message = "Selected images deleted successfully." });
            }
            catch (Exception e)
            {
                // Có thể log e.Message ở đây
                return StatusCode(500, new { message = "Failed to delete images.", error = e.Message });
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("images/{productId}")]
        public async Task<IActionResult> AddProductImages(int productId, [FromForm] IFormFile[] files)
        {
            //[FromBody] IEnumerable<ProductImages> images
            //thêm ảnh phụ cho sản phẩm trước đó    
            if (files == null || files.Length == 0)
                return BadRequest("No images provided.");

            try
            {
                var uploadedImages = new List<ProductImages>();

                foreach (var file in files)
                {
                    var uploadResult = await _cloudinaryService.UploadImageAsync(file);

                    uploadedImages.Add(new ProductImages
                    {
                        ProductId = productId,
                        ImageUrl = uploadResult.Url,
                        PublicId = uploadResult.PublicId
                    });
                }

                await _proService.AddProductImagesAsync(productId, uploadedImages);

                return Ok(new { message = "Images added successfully.", images = uploadedImages });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { message = "Failed to add images.", error = e.Message });
            }
        }
        [HttpGet("searchFilterProductNameJson")]
        public async Task<IActionResult> SearchFilterProductNameJson([FromQuery] string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return Ok(new List<ProductModel>()); // không có dữ liệu thì trả rỗng
                var data = await _proService.SearchProductsWithDetailsJsonAsync(keyword);
                return Ok(data);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }
        [HttpGet("filterAttributes")]
        public async Task<IActionResult> FilterProductsByAttributes([FromQuery] string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return Ok(new List<ProductModel>()); // không có dữ liệu thì trả rỗng
                var data = await _proService.GetUniqueAttributesByKeywordAsync(keyword);
                return Ok(data);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }
        [HttpGet("productsRandomImage")]
        public async Task<IActionResult> GetProductsRandomImage([FromQuery] int maxProduct)
        {
            try
            {
                var data = await _proService.GetImageProductRandom(maxProduct);
                return Ok(data);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }
    }
}
