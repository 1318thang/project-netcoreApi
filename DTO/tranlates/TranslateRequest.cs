namespace project_ecommers.DTO.tranlates
{
    public class TranslateRequest
    {
        public string Text { get; set; }       // Văn bản tiếng Anh từ DB
        public string TargetLanguage { get; set; } // "vi" hoặc "ja"
    }
}
