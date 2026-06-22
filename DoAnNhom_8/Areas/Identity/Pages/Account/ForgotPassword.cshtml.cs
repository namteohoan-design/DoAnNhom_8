// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using DoAnNhom_8.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace DoAnNhom_8.Areas.Identity.Pages.Account
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;

        public ForgotPasswordModel(UserManager<ApplicationUser> userManager, IEmailSender emailSender)
        {
            _userManager = userManager;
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
        public class InputModel
        {
            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Required]
            [EmailAddress]
            public string Email { get; set; }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(Input.Email);
                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Email không tồn tại trong hệ thống.");
                    return Page();
                }

                // Sinh mã OTP 6 chữ số ngẫu nhiên
                var otp = Random.Shared.Next(100000, 999999).ToString();

                // Lưu email và OTP vào Session
                HttpContext.Session.SetString("ForgotPassword_Email", Input.Email);
                HttpContext.Session.SetString("ForgotPassword_OTP", otp);

                // Gửi email chứa mã OTP khôi phục mật khẩu
                try
                {
                    var emailSubject = "[SportZone] Mã OTP khôi phục mật khẩu tài khoản";
                    var emailBody = $@"
                        <html>
                        <body style='font-family: Arial, sans-serif; color: #333; line-height: 1.6;'>
                            <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 8px;'>
                                <h2 style='color: #FF5722; border-bottom: 2px solid #FF5722; padding-bottom: 10px;'>Yêu cầu khôi phục mật khẩu SportZone</h2>
                                <p>Xin chào,</p>
                                <p>Chúng tôi nhận được yêu cầu đặt lại mật khẩu cho tài khoản liên kết với email này. Mã OTP xác thực đặt lại mật khẩu của bạn là:</p>
                                <div style='background-color: #f9f9f9; padding: 15px; font-size: 28px; font-weight: bold; letter-spacing: 5px; text-align: center; border-radius: 5px; color: #FF5722; width: 220px; margin: 20px auto; border: 1px dashed #FF5722;'>
                                    {otp}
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

                    await _emailSender.SendEmailAsync(Input.Email, emailSubject, emailBody);
                }
                catch (Exception)
                {
                }

                return RedirectToPage("./ResetPasswordWithOTP");
            } 

            return Page();
        }
    }
}
