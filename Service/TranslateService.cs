//using Microsoft.Extensions.Configuration;
//using project_ecommers.DTO.tranlates;
//using System.Net.Http;
//using System.Net.Http.Headers;
//using System.Text;
//using System.Text.Json;
//using System.Threading.Tasks;
//using project_ecommers.DTO;
//using project_ecommers.Interface.IService;
//public class TranslateService : ITranslateService
//{
//    private readonly IHttpClientFactory _httpClientFactory;
//    private readonly string _apiKey;

//    public TranslateService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
//    {
//        _httpClientFactory = httpClientFactory;
//        _apiKey = configuration["Lecto:ApiKey"]; // Lấy từ appsettings.json
//    }

//    public async Task<TranslateResponse> TranslateAsync(string text, string targetLanguage)
//    {
//        var client = _httpClientFactory.CreateClient();

//        var payload = new
//        {
//            text = text,
//            source = "en",             // Cố định tiếng Anh
//            target = targetLanguage    // "vi" hoặc "ja"
//        };

//        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

//        // Thay Authorization bằng X-API-Key
//        client.DefaultRequestHeaders.Add("X-API-Key", _apiKey);

//        // Endpoint chuẩn
//        var response = await client.PostAsync("https://api.lecto.ai/v1/translate/text", content);

//        var result = await response.Content.ReadAsStringAsync();

//        // Kiểm tra status code trước khi parse
//        if (!response.IsSuccessStatusCode)
//        {
//            throw new HttpRequestException($"Error from Lecto API: {response.StatusCode}, {result}");
//        }

//        // Parse JSON an toàn
//        var jsonDoc = JsonDocument.Parse(result);
//        if (!jsonDoc.RootElement.TryGetProperty("translated_text", out var translatedTextElement))
//        {
//            throw new Exception("Lecto API did not return 'translated_text'. Response: " + result);
//        }

//        return new TranslateResponse { TranslatedText = translatedTextElement.GetString() };
//    }

//}
