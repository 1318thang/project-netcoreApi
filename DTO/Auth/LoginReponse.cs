namespace project_ecommers.DTO.Auth
{
    public class LoginReponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public string Role { get; set; }
      public int id { get; set; }
    }
}
