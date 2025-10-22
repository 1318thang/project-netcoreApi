using project_ecommers.DTO.tranlates;

namespace project_ecommers.Interface.IService
{
    public interface ITranslateService
    {
        Task<TranslateResponse> TranslateAsync(string text, string targetLanguage);
    }
}
