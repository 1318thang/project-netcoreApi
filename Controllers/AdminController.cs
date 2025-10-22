using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using project_ecommers.DTO.test;
using project_ecommers.Hubs;
using project_ecommers.Interface.IService;

namespace project_ecommers.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IRedisService _redis;
        private readonly IProService _proService;
        private readonly ICategoryAttributeService _categoryService;
        private readonly IProductAttributeValuesService _productAttributeValuesService;
        private readonly IHubContext<ProductHub> _hubContext;
        private readonly ICloudinaryService _cloudinaryService;
        public AdminController(IProService proService, IHubContext<ProductHub> hubContext, ICloudinaryService cloudinaryService, ICategoryAttributeService categoryAttributeService, IProductAttributeValuesService productAttributeValuesService, IRedisService redisService)
        {
            _proService = proService;
            _hubContext = hubContext;
            _cloudinaryService = cloudinaryService;
            _categoryService = categoryAttributeService;
            _productAttributeValuesService = productAttributeValuesService;
            _redis = redisService;
        }
        //[Authorize(Roles = "Admin")]
        [HttpGet("products")]
        public async Task<IActionResult> GetAllProduct() //xong 1
        {
            try
            {
                var data = await _proService.GetAllAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        //[Authorize(Roles = "Admin")]
        [HttpGet("productslate")]
        public async Task<IActionResult> GetLatestProducts()
        {
            try
            {
                var data = await _proService.GetLatestProductsAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("categories/{categoryName}/attributes")]
        public async Task<IActionResult> GetCategoryAttribute([FromRoute] string categoryName)
        {

            try
            {
                var data = await _categoryService.GetAttributesByCategoryAsync(categoryName);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("categories")]
        public async Task<IActionResult> GetAllAttribue()
        {
            try
            {
                var data = await _categoryService.GetCategoryName();
                return Ok(data);

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("colorProduct")]
        public async Task<IActionResult> ListColorProduct()
        {
            try
            {
                var data = await _productAttributeValuesService.ListColorProduct();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }


        }
        [HttpPost("testRedis")]
        public async Task<IActionResult> TestRedis([FromBody] ColorFilterDto dto)
        {
            try
            {
                var filtered = new List<string>();

                foreach (var color in dto.Colors)
                {
                    bool added = await _redis.AddToSetAsync("colors", color);
                    if (added) filtered.Add(color);
                }

                return Ok(new { FilteredColors = filtered });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}