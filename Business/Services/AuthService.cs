using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Auth;
using Core.Concretes.Entities;
using Core.Concretes.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Net;
using Utilities.Extensions;
using Utilities.Models;

namespace Business.Services
{
    public class AuthService(UserManager<User> userManager, SignInManager<User> signInManager, IEmailSender emailSender) : IAuthService
    {
        public Task<Reply> ChangePasswordAsync(ChangePasswordDto dto)
        {
            throw new NotImplementedException();
        }

        public async Task<Reply> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await userManager.FindByEmailAsync(dto.Email);
            if (user != null)
            {
                string resetPasswordToken = await userManager.GeneratePasswordResetTokenAsync(user);
                string validToken = resetPasswordToken.Base64UrlEncode();
                var message = $"Parolanıcı sıfırlamak için https://localhost:7196/account/resetpassword?token={validToken}";

                try
                {
                    await emailSender.SendEmailAsync(dto.Email, "Parola Sıfırlama", message);
                }
                catch (Exception ex)
                {
                    return Reply.Fail(ex.Message);
                }

                return Reply.Success();
            }
            return Reply.Fail("Bu Eposta adresine kayıtlı kullanıcı bulunamadı!");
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
