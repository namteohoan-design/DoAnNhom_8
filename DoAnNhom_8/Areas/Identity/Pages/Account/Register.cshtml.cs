// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;

using DoAnNhom_8.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;

namespace DoAnNhom_8.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserStore<ApplicationUser> _userStore;
        private readonly IUserEmailStore<ApplicationUser>  _emailStore;
        private readonly ILogger<RegisterModel> _logger;
        private readonly IEmailSender _emailSender;

        public RegisterModel(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            IUserStore<ApplicationUser> userStore,
            SignInManager<ApplicationUser> signInManager,
            ILogger<RegisterModel> logger,
            IEmailSender emailSender)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _userStore = userStore;
            _emailStore = GetEmailStore();
            _signInManager = signInManager;
            _logger = logger;
            _emailSender = emailSender;
        }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [BindProperty]
        public InputModel Input { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public class InputModel
        {
            [Required] 
            public string Fullname { get; set; }
            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Required]
            
            [Display(Name = "UserName")]
            public string UserName { get; set; }
            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string Email { get; set; }
   
            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Required]
            [StringLength(100, ErrorMessage = "Mật khẩu phải có ít nhất {2} ký tự và tối đa {1} ký tự.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; }

            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp.")]
            public string ConfirmPassword { get; set; }
        }


        public async Task OnGetAsync(string returnUrl = null)
        {
            // Chỉ tạo 2 role: Customer và Admin
            if (!_roleManager.RoleExistsAsync(SD.Role_Customer).GetAwaiter().GetResult())
            {
                _roleManager.CreateAsync(new IdentityRole(SD.Role_Customer)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new IdentityRole(SD.Role_Admin)).GetAwaiter().GetResult();
            }
            
            // Không cần role list cho form đăng ký - tự động gán Customer
            Input = new InputModel();
            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            if (ModelState.IsValid)
            {
                // Kiểm tra xem Username hoặc Email đã tồn tại chưa
                var existingUserByName = await _userManager.FindByNameAsync(Input.UserName);
                if (existingUserByName != null)
                {
                    ModelState.AddModelError(string.Empty, "Tên đăng nhập đã được sử dụng.");
                    return Page();
                }

                var existingUserByEmail = await _userManager.FindByEmailAsync(Input.Email);
                if (existingUserByEmail != null)
                {
                    ModelState.AddModelError(string.Empty, "Email đã được sử dụng.");
                    return Page();
                }

                // Kiểm tra định dạng tài khoản theo cấu hình Identity
                var tempUser = new ApplicationUser { UserName = Input.UserName, Email = Input.Email };
                foreach (var validator in _userManager.UserValidators)
                {
                    var userValidation = await validator.ValidateAsync(_userManager, tempUser);
                    if (!userValidation.Succeeded)
                    {
                        foreach (var error in userValidation.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                        return Page();
                    }
                }

                // Kiểm tra độ phức tạp của mật khẩu theo cấu hình Identity
                foreach (var validator in _userManager.PasswordValidators)
                {
                    var passwordValidation = await validator.ValidateAsync(_userManager, tempUser, Input.Password);
                    if (!passwordValidation.Succeeded)
                    {
                        foreach (var error in passwordValidation.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                        return Page();
                    }
                }

                // Sinh mã OTP 6 chữ số ngẫu nhiên
                var otp = Random.Shared.Next(100000, 999999).ToString();

                // Lưu thông tin đăng ký vào Session
                HttpContext.Session.SetString("Register_Fullname", Input.Fullname ?? "");
                HttpContext.Session.SetString("Register_UserName", Input.UserName);
                HttpContext.Session.SetString("Register_Email", Input.Email);
                HttpContext.Session.SetString("Register_Password", Input.Password);
                HttpContext.Session.SetString("Register_OTP", otp);
                HttpContext.Session.SetString("Register_ReturnUrl", returnUrl);

                // Gửi mã OTP qua Email
                try
                {
                    var emailSubject = "[SportZone] Mã xác thực OTP đăng ký tài khoản";
                    var emailBody = $@"
                        <html>
                        <body style='font-family: Arial, sans-serif; color: #333; line-height: 1.6;'>
                            <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 8px;'>
                                <h2 style='color: #4CAF50; border-bottom: 2px solid #4CAF50; padding-bottom: 10px;'>Xác thực đăng ký tài khoản SportZone</h2>
                                <p>Xin chào <strong>{Input.Fullname}</strong>,</p>
                                <p>Cảm ơn bạn đã đăng ký tài khoản tại hệ thống của chúng tôi. Mã OTP xác thực đăng ký tài khoản của bạn là:</p>
                                <div style='background-color: #f9f9f9; padding: 15px; font-size: 28px; font-weight: bold; letter-spacing: 5px; text-align: center; border-radius: 5px; color: #4CAF50; width: 220px; margin: 20px auto; border: 1px dashed #4CAF50;'>
                                    {otp}
                                </div>
                                <p>Mã này có hiệu lực trong vòng 10 phút. Vì lý do bảo mật, vui lòng không chia sẻ mã này với bất kỳ ai.</p>
                                <p>Trân trọng,<br/>Đội ngũ SportZone</p>
                                <hr style='border: none; border-top: 1px solid #eee; margin: 20px 0;' />
                                <p style='font-size: 12px; color: #999; text-align: center; margin-bottom: 0;'>
                                    Đây là email tự động từ hệ thống SportZone.<br/>
                                    Nếu bạn không thực hiện yêu cầu này, vui lòng bỏ qua email hoặc liên hệ bộ phận hỗ trợ.<br/>
                                    <strong>Hotline:</strong> 1900 xxxx | <strong>Email:</strong> support@sportzone.vn<br/>
                                    <strong>Địa chỉ:</strong> 123 Đường Thể Thao, Quận 1, TP. Hồ Chí Minh.
                                </p>
                            </div>
                        </body>
                        </html>";

                    await _emailSender.SendEmailAsync(Input.Email, emailSubject, emailBody);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Lỗi gửi email xác thực OTP");
                }

                return RedirectToPage("./VerifyRegisterOTP");
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }



        private ApplicationUser CreateUser()
        {
            try
            {
                return Activator.CreateInstance<ApplicationUser>();
            }
            catch
            {
                throw new InvalidOperationException($"Can't create an instance of '{nameof(ApplicationUser)}'. " +
                    $"Ensure that '{nameof(ApplicationUser)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                    $"override the register page in /Areas/Identity/Pages/Account/Register.cshtml");
            }
        }

        private IUserEmailStore<ApplicationUser> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            return (IUserEmailStore<ApplicationUser>)_userStore;
        }
    }
}
