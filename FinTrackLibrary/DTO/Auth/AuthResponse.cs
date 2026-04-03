namespace FinTrackLibrary.DTO.Auth
{
    public class AuthResponse
    {
        public int Id { get; set; }

        //public string AccessToken { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool IsEmailConfirmed { get; set; }
    }
}
