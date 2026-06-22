using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using DoAnNhom_8.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace DoAnNhom_8.Areas.Identity.Pages.Account
{
    [IgnoreAntiforgeryToken]
    public class ResetPasswordWithOTPModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<ResetPasswordWithOTPModel> _logger;
        private readonly IEmailSender _emailSender;

        public ResetPasswordWithOTPModel(
            UserManager<ApplicationUser> userManager,
            ILogger<ResetPasswordWithOTPModel> logger,
            IEmailSender emailSender)
        {
            _userManager = userManager;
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

            [Required(ErrorMessage = "Yêu cầu nhập mật khẩu mới.")]
            [StringLength(100, ErrorMessage = "Mật khẩu phải từ {2} đến tối đa {1} ký tự.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Mật khẩu mới")]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Xác nhận mật khẩu")]
            [Compare("Password", ErrorMessage = "Mật khẩu mới và mật khẩu xác nhận không khớp.")]
            public string ConfirmPassword { get; set; }
        }

        public IActionResult OnGet()
        {
            Email = HttpContext.Session.GetString("ForgotPassword_Email");
            if (string.IsNullOrEmpty(Email))
            {
                TempData["Error"] = "Phiên làm việc đã hết hạn. Vui lòng nhập lại email khôi phục.";
                return RedirectToPage("./ForgotPassword");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Email = HttpContext.Session.GetString("ForgotPassword_Email");
            var sessionOtp = HttpContext.Session.GetString("ForgotPassword_OTP");

            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(sessionOtp))
            {
                ModelState.AddModelError(string.Empty, "Phiên làm việc đã hết hạn. Vui lòng gửi lại yêu cầu.");
                return Page();
            }

            if (ModelState.IsValid)
            {
                if (Input.OTP == sessionOtp)
                {
                    var user = await _userManager.FindByEmailAsync(Email);
                    if (user == null)
                    {
                        ModelState.AddModelError(string.Empty, "Không tìm thấy tài khoản tương ứng với email.");
                        return Page();
                    }

                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var result = await _userManager.ResetPasswordAsync(user, token, Input.Password);

                    if (result.Succeeded)
                    {
                        _logger.LogInformation("User reset password successfully using OTP verification.");

                        // Clear Session
                        HttpContext.Session.Remove("ForgotPassword_Email");
                        HttpContext.Session.Remove("ForgotPassword_OTP");

                        TempData["Success"] = "Đặt lại mật khẩu thành công! Vui lòng đăng nhập bằng mật khẩu mới.";
                        return RedirectToPage("./Login");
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
            Email = HttpContext.Session.GetString("ForgotPassword_Email");

            if (string.IsNullOrEmpty(Email))
            {
                TempData["Error"] = "Không thể gửi lại mã. Vui lòng thử lại.";
                return RedirectToPage("./ForgotPassword");
            }

            var newOtp = Random.Shared.Next(100000, 999999).ToString();
            HttpContext.Session.SetString("ForgotPassword_OTP", newOtp);

            try
            {
                var emailSubject = "[SportZone] Mã OTP khôi phục mật khẩu tài khoản (Gửi lại)";
                var emailBody = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif; color: #333; line-height: 1.6;'>
                        <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 8px;'>
                            <h2 style='color: #FF5722; border-bottom: 2px solid #FF5722; padding-bottom: 10px;'>Yêu cầu khôi phục mật khẩu SportZone</h2>
                            <p>Xin chào,</p>
                            <p>Chúng tôi nhận được yêu cầu gửi lại mã OTP đặt lại mật khẩu cho tài khoản liên kết với email này. Mã OTP mới của bạn là:</p>
                            <div style='background-color: #f9f9f9; padding: 15px; font-size: 28px; font-weight: bold; letter-spacing: 5px; text-align: center; border-radius: 5px; color: #FF5722; width: 220px; margin: 20px auto; border: 1px dashed #FF5722;'>
                                {newOtp}
                            </div>
                            <p>Mã này có hiệu lực trong vòng 10 phút. Nếu bạn không yêu cầu khôi phục mật khẩu, vui lòng bỏ qua email này.</p>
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
                _logger.LogError(ex, "Lỗi gửi lại email khôi phục OTP");
                TempData["Error"] = "Có lỗi xảy ra khi gửi lại mã OTP.";
            }

            return Page();
        }
    }
}

