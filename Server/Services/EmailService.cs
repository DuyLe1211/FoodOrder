using System;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Server.Services
{
    public class EmailService
    {
        public async Task SendResetCodeAsync(string toEmail, string code)
        {
            // Lấy từ biến môi trường để mật khẩu email không bị đưa lên git
            var user = Environment.GetEnvironmentVariable("FOODORDER_SMTP_USER", EnvironmentVariableTarget.User);
            var pass = Environment.GetEnvironmentVariable("FOODORDER_SMTP_PASS", EnvironmentVariableTarget.User);

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
#if DEBUG

                // Chưa cấu hình email: in mã ra cửa sổ Output để test
                Debug.WriteLine($"[RESET] Mã của {toEmail}: {code}");
#endif
                return;
            }

            try
            {
                using var message = new MailMessage(user, toEmail)
                {
                    Subject = "FoodOrder - Mã đặt lại mật khẩu",
                    Body = $"Mã xác nhận của bạn là: {code}\nMã có hiệu lực trong 5 phút.\n" +
                           "Nếu bạn không yêu cầu đổi mật khẩu, hãy bỏ qua email này."
                };

                using var smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(user, pass.Replace(" ", ""))
                };

                await smtp.SendMailAsync(message);

                Debug.WriteLine($"[RESET] Đã gửi mail tới {toEmail}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[RESET] Gửi mail lỗi: {ex.Message} {ex.InnerException?.Message}");
            }
        }
    }
}
