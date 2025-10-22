using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.IdentityModel.Tokens;
using project_ecommers.DTO;
using project_ecommers.Hubs;
using project_ecommers.Interface.IRepo;
using project_ecommers.Interface.IService;
using project_ecommers.Jwt;
using project_ecommers.Model;
using project_ecommers.Profiles;
using project_ecommers.Repository;
using project_ecommers.Service;
using StructuresOfClassFunction.DTO;
using StructuresOfClassFunction.Interface.Repository;
using StructuresOfClassFunction.Interface.Service;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// 🔹 Đăng ký Cloudinary Service
builder.Services.AddScoped<ICloudinaryService, CloudinaryService>();

// Add DbContext configuration  
builder.Services.AddDbContext<project_ecommers.Data.AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register service package in DI container
builder.Services.AddScoped<IProRepo, ProductRepo>();
builder.Services.AddScoped<IProService, ProService>();
builder.Services.AddScoped<ICartRepo, CartRepo>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IUserRepo, UserRepository>();
builder.Services.AddScoped<IRefreshTokenRepo, RefreshTokenRepo>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<ICloudinaryService, CloudinaryService>();
builder.Services.AddScoped<IProductImages, ProductImageRepo>();
builder.Services.AddScoped<ICategoryAttributeRepo, CategoryRepository>();
builder.Services.AddScoped<ICategoryAttributeService, CategoryService>();
builder.Services.AddScoped<IProductAttributeValuesRepo, ProductAttributesValueRepo>();
builder.Services.AddScoped<IProductAttributeValuesService, ProductAttributeValuesService>();
builder.Services.AddSingleton<IRedisService, RedisService>();
builder.Services.AddHttpClient();
//builder.Services.AddScoped<ITranslateService, TranslateService>();
// AutoMapper

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// ==================== 2️⃣ JWT Authentication ==================== 
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // chỉ nên false ở localhost
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.Zero
    };
});


// 🔹 Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // URL frontend
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // BẮT BUỘC
    });
});

// Bật log console ở mức Debug
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Debug);

// SignalR
builder.Services.AddSignalR();

var app = builder.Build();

// ⭐ Thêm đoạn này để Render.com lấy port từ môi trường
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
{
    app.Urls.Add($"http://*:{port}");
}

app.UseDefaultFiles();
app.UseStaticFiles();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

//app.MapPost("/products", async (ProductView product, IHubContext<ProductHub> hubContext, project_ecommers.Data.AppDbContext db) => { 
//    // 1. Lưu product vào database (tùy bạn)
//    var entity = new ProductModel {
//        id = product.id, 
//        name = product.name, 
//        price = (decimal)product.price, 
//        description = product.description, 
//        imageUrl = product.imageUrl, 
//        category = product.category,
//        created_at = DateTime.UtcNow 
//        // thêm các field khác nếu có
//        };
//    db.Products.Add(entity); await db.SaveChangesAsync(); 
//    // 2. Gửi tín hiệu cho tất cả client qua SignalR
//     await hubContext.Clients.All.SendAsync("ReviceProduct", product); 
//    // 3. Trả về response
//    return Results.Ok(new { Message = "Product created", Product = product }); });


// 👇 cần thêm
app.UseRouting();

app.UseCors("AllowFrontend"); // dùng policy CORS

app.UseAuthentication(); // 👈 Thêm dòng này

app.UseAuthorization();

app.MapControllers();

// 👇 map hub
app.MapHub<ProductHub>("/productHub"); 


app.Run();
