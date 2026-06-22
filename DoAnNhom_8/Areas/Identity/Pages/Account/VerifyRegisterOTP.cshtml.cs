using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using DoAnNhom_8.Models;
using DoAnNhom_8.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace DoAnNhom_8.Areas.Identity.Pages.Account
{
    [IgnoreAntiforgeryToken]
    public class VerifyRegisterOTPModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<VerifyRegisterOTPModel> _logger;
        private readonly IEmailSender _emailSender;

        public VerifyRegisterOTPModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<VerifyRegisterOTPModel> logger,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _emailSender = emailSender;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string Email { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Yêu cầu nhập mã OTP.")]
            [StringLength(6, MinimumLength = 6, ErrorMessage = "Mã OTP phải có đúng 6 chữ số.")]
            [RegularExpression(@"^[0-9]*$", ErrorMessage = "Mã OTP chỉ chứa các chữ số.")]
            [Display(Name = "Mã OTP")]
            public string OTP { get; set; }
        }

        public IActionResult OnGet()
        {
            Email = HttpContext.Session.GetString("Register_Email");
            if (string.IsNullOrEmpty(Email))
            {
                TempData["Error"] = "Session hết hạn. Vui lòng đăng ký lại.";
                return RedirectToPage("./Register");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Email = HttpContext.Session.GetString("Register_Email");
            var sessionOtp = HttpContext.Session.GetString("Register_OTP");

            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(sessionOtp))
            {
                ModelState.AddModelError(string.Empty, "Session hết hạn. Vui lòng thử lại.");
                return Page();
            }

            if (ModelState.IsValid)
            {
                if (Input.OTP == sessionOtp)
                {
                    var fullname = HttpContext.Session.GetString("Register_Fullname");
                    var username = HttpContext.Session.GetString("Register_UserName");
                    var password = HttpContext.Session.GetString("Register_Password");
                    var returnUrl = HttpContext.Session.GetString("Register_ReturnUrl") ?? Url.Content("~/");

                    var user = new ApplicationUser 
                    { 
                        UserName = username, 
                        Email = Email, 
                        Fullname = fullname, 
                        EmailConfirmed = true 
                    };

                    var result = await _userManager.CreateAsync(user, password);
                    if (result.Succeeded)
                    {
                        _logger.LogInformation("User created a new account with password after OTP verification.");
                        
                        await _userManager.AddToRoleAsync(user, SD.Role_Customer);
                        await _signInManager.SignInAsync(user, isPersistent: false);

                        // Clear Session
                        HttpContext.Session.Remove("Register_Fullname");
                        HttpContext.Session.Remove("Register_UserName");
                        HttpContext.Session.Remove("Register_Email");
                        HttpContext.Session.Remove("Register_Password");
                        HttpContext.Session.Remove("Register_OTP");
                        HttpContext.Session.Remove("Register_ReturnUrl");

                        TempData["Success"] = "Đăng ký tài khoản thành công!";
                        return LocalRedirect(returnUrl);
                    }

                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Mã OTP không chính xác. Vui lòng nhập lại.");
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostResendAsync()
        {
            Email = HttpContext.Session.GetString("Register_Email");
            var fullname = HttpContext.Session.GetString("Register_Fullname");

            if (string.IsNullOrEmpty(Email))
            {
                TempData["Error"] = "Không thể gửi lại mã. Vui lòng đăng ký lại.";
                return RedirectToPage("./Register");
            }

            var newOtp = Random.Shared.Next(100000, 999999).ToString();
            HttpContext.Session.SetString("Register_OTP", newOtp);

            try
            {
                var emailSubject = "[SportZone] Mã xác thực OTP đăng ký tài khoản (Gửi lại)";
                var emailBody = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif; color: #333; line-height: 1.6;'>
                        <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 8px;'>
                            <h2 style='color: #4CAF50; border-bottom: 2px solid #4CAF50; padding-bottom: 10px;'>Xác thực đăng ký tài khoản SportZone</h2>
                            <p>Xin chào <strong>{fullname}</strong>,</p>
                            <p>Yêu cầu gửi lại mã OTP đăng ký tài khoản của bạn đã được thực hiện. Mã OTP mới của bạn là:</p>
                            <div style='background-color: #f9f9f9; padding: 15px; font-size: 28px; font-weight: bold; letter-spacing: 5px; text-align: center; border-radius: 5px; color: #4CAF50; width: 220px; margin: 20px auto; border: 1px dashed #4CAF50;'>
                                {newOtp}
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

                await _emailSender.SendEmailAsync(Email, emailSubject, emailBody);
                TempData["Success"] = "Mã OTP mới đã được gửi đến email của bạn.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi gửi lại email xác thực OTP");
                TempData["Error"] = "Có lỗi xảy ra khi gửi lại mã OTP.";
            }

            return Page();
        }
    }
}

