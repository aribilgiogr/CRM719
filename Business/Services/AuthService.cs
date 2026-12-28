using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Auth;
using Core.Concretes.Entities;
using Core.Concretes.Enums;
using Microsoft.AspNetCore.Identity;
using System.Diagnostics.Contracts;
using Utilities.Models;

namespace Business.Services
{
    public class AuthService(UserManager<User> userManager, SignInManager<User> signInManager) : IAuthService
    {
        public Task<Reply> ChangePasswordAsync(ChangePasswordDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<Reply> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            throw new NotImplementedException();
        }

        public async Task<Reply> LoginAsync(LoginDto dto)
        {
            var result = await signInManager.PasswordSignInAsync(dto.UserName, dto.Password, dto.RememberMe, false);
            if (result.Succeeded)
            {
                return Reply.Success();
            }
            return Reply.Fail("Kullanıcı adı veya parola hatalı!");
        }

        public async Task<Reply> LogoutAsync()
        {
            try
            {
                await signInManager.SignOutAsync();
                return Reply.Success();
            }
            catch (Exception ex)
            {
                return Reply.Fail(ex.Message);
            }
        }

        public async Task<Reply> RegisterAsync(RegisterDto dto)
        {
            var user = new User
            {
                Email = dto.Email,
                UserName = dto.UserName,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Role = UserRoleType.SalesPerson,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(user, dto.Password);
            if (result.Succeeded)
            {
                await signInManager.SignInAsync(user, false);
                return Reply.Success();
            }
            return Reply.Fail(result.Errors.Select(err => err.Description));
        }

        public Task<Reply> ResetPasswordAsync(ResetPasswordDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
