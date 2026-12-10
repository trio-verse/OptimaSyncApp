namespace OptimaSyncApp.Dtos.Authentication
{
    public class VerifyOtpRequest
    {
        public required string Email { get;  set; }
        public required int Otp { get; set; }
    }
}
