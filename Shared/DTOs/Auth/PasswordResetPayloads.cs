namespace Shared.DTOs.Auth
{
    public class ForgotPasswordRequestPayload
    {
        public string Email { get; set; } = "";
    }

    public class ResetPasswordRequestPayload
    {
        public string Email { get; set; } = "";
        public string Code { get; set; } = "";
        public string NewPassword { get; set; } = "";
    }

    public class PasswordActionResponsePayload
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
    }
}
