using System;
using System.Threading.Tasks;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;


public class MailSettings
{
    public string Mail { get; set; }
    public string DisplayName { get; set; }
    public string Password { get; set; }
    public string Host { get; set; }
    public int Port { get; set; }

}
public class SendMailService : IEmailSender
{
    private readonly MailSettings mailSettings;

    private readonly ILogger<SendMailService> logger;


    // mailSetting được Inject qua dịch vụ hệ thống
    // Có inject Logger để xuất log
    public SendMailService(IOptions<MailSettings> _mailSettings, ILogger<SendMailService> _logger)
    {
        mailSettings = _mailSettings.Value;
        logger = _logger;
        logger.LogInformation("Create SendMailService");
    }

    // Gửi email, theo nội dung trong mailContent
    
    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {

        var message = new MimeMessage();
        message.Sender = new MailboxAddress(mailSettings.DisplayName, mailSettings.Mail);
        message.From.Add(new MailboxAddress(mailSettings.DisplayName, mailSettings.Mail));
        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = subject;
        message.Date = DateTimeOffset.Now;

        var builder = new BodyBuilder();
        builder.HtmlBody = htmlMessage;
        
        // Tạo phiên bản TextBody (Plain Text) từ HTML để vượt qua bộ lọc thư rác (Spam Filter)
        var plainText = System.Text.RegularExpressions.Regex.Replace(htmlMessage, "<[^>]*>", string.Empty);
        plainText = System.Text.RegularExpressions.Regex.Replace(plainText, @"\s+", " ").Trim();
        builder.TextBody = plainText;

        message.Body = builder.ToMessageBody();

        // Luôn lưu một bản sao email vào thư mục mailssave để phục vụ việc kiểm thử / log cục bộ
        try
        {
            System.IO.Directory.CreateDirectory("mailssave");
            var emailsavefile = string.Format(@"mailssave/{0}.eml", Guid.NewGuid());
            await message.WriteToAsync(emailsavefile);
            logger.LogInformation("Đã lưu bản sao email tại - " + emailsavefile);
        }
        catch (Exception ex)
        {
            logger.LogError("Lỗi lưu bản sao email: " + ex.Message);
        }

        // dùng SmtpClient của MailKit
        using var smtp = new MailKit.Net.Smtp.SmtpClient();

        try
        {
            smtp.Connect(mailSettings.Host, mailSettings.Port, SecureSocketOptions.StartTls);
            smtp.Authenticate(mailSettings.Mail, mailSettings.Password);
            await smtp.SendAsync(message);
        }
        catch (Exception ex)
        {
            logger.LogError("Lỗi gửi mail qua SMTP: " + ex.Message);
        }

        smtp.Disconnect(true);

        logger.LogInformation("send mail to " + email);

    }
}