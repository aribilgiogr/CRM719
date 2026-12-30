using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UI.Web.Controllers
{
    public class AccountController(IAuthService auth) : Controller
    {
        [Authorize]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login(string? returnUrl = null) => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto model, string? returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                var reply = await auth.LoginAsync(model);
                if (reply.IsSuccess)
                {
                    return Redirect(returnUrl ?? "/");
                }
                foreach (var err in reply.Errors ?? [])
                {
                    ModelState.AddModelError(string.Empty, err);
                }
            }
            return View(model);
        }

        public IActionResult Register() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            if (ModelState.IsValid)
            {
                var reply = await auth.RegisterAsync(model);
                if (reply.IsSuccess)
                {
                    return Redirect("/");
                }
                foreach (var err in reply.Errors ?? [])
                {
                    ModelState.AddModelError(string.Empty, err);
                }
            }
            return View(model);
        }

        [Authorize, HttpPost]
        public async Task<IActionResult> Logout()
        {
            await auth.LogoutAsync();
            return RedirectToAction(nameof(Login));
        }

        public IActionResult ForgotPassword() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto model)
        {
            if (ModelState.IsValid)
            {
                var reply = await auth.ForgotPasswordAsync(model);
                if (reply.IsSuccess)
                {
                    return RedirectToAction(nameof(Login));
                }
                foreach (var err in reply.Errors ?? [])
                {
                    ModelState.AddModelError(string.Empty, err);
                }
            }
            return View(model);
        }
    }
}
