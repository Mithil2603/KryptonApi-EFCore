namespace KryptonApi_EFCore.DTOs.Auth;

public class LogoutRequest
{
    public string RefreshToken { get; set; } = null!;
}