using Core.Concretes.DTOs.Auth;
using Utilities.Models;

namespace Core.Abstracts.IServices
{
    public interface IAuthService
    {
        Task<Reply> LoginAsync(LoginDto dto);
        Task<Reply> LogoutAsync();
        Task<Reply> RegisterAsync(RegisterDto dto);
        Task<Reply> ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<Reply> ChangePasswordAsync(ChangePasswordDto dto);
        Task<Reply> ResetPasswordAsync(ResetPasswordDto dto);
    }
}
