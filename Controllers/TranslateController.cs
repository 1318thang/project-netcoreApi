//using Microsoft.AspNetCore.Mvc;
//using project_ecommers.DTO.tranlates;
//using System.Threading.Tasks;
//using project_ecommers.DTO;
//using project_ecommers.Service;
//using project_ecommers.Interface.IService;

//[ApiController]
//[Route("api/[controller]")]
//public class TranslateController : ControllerBase
//{
//    private readonly ITranslateService _translateService;

//    public TranslateController(ITranslateService translateService)
//    {
//        _translateService = translateService;
//    }

//    [HttpPost]
//    public async Task<IActionResult> Translate([FromBody] TranslateRequest request)
//    {
//        if (string.IsNullOrWhiteSpace(request.Text) || string.IsNullOrWhiteSpace(request.TargetLanguage))
//        {
//            return BadRequest("Text and TargetLanguage are required");
//        }

//        try
//        {
//            var result = await _translateService.TranslateAsync(request.Text, request.TargetLanguage);
//            return Ok(result);
//        }
//        catch (HttpRequestException ex)
//        {
//            return StatusCode(500, ex.Message);
//        }
//    }
//}
