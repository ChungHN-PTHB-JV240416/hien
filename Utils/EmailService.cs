using System;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace QuanLyBanDienThoai.Utils
{
    public static class EmailService
    {
        // THÔNG TIN ĐĂNG NHẬP ĐÃ ĐƯỢC CẬP NHẬT
        private const string SenderEmail = "nguyenhuuchung274@gmail.com"; // Thay bằng email của bạn
        private const string SenderPassword = "xoyeksgpqoedkmfq"; // Mật khẩu Ứng dụng mới 

        // LƯU Ý: Nếu email trên không phải của bạn, vui lòng thay thế nó!

        /// <summary>
        /// Gửi email chào mừng sau khi khách hàng đăng ký thành công.
        /// </summary>
        public static void SendWelcomeEmail(string recipientEmail, string recipientName)
        {
            string subject = "Chào mừng bạn đến với Shop Điện Thoại Online!";
            string body = $"Xin chào {recipientName},\n\n" +
                          $"Cảm ơn bạn đã đăng ký tài khoản tại Shop Điện Thoại Online. Chúng tôi rất vui được phục vụ bạn.\n\n" +
                          $"Chúc bạn có trải nghiệm mua sắm tuyệt vời!\n\n" +
                          $"Trân trọng,\n" +
                          $"Đội ngũ Shop Điện Thoại.";

            SendEmail(recipientEmail, subject, body);
        }

        /// <summary>
        /// Tạo và gửi mã OTP (6 chữ số) để khôi phục mật khẩu.
        /// </summary>
        /// <returns>Mã OTP đã được tạo.</returns>
        public static string GenerateAndSendOTP(string recipientEmail)
        {
            // Tạo mã OTP 6 chữ số
            Random rnd = new Random();
            string otp = rnd.Next(100000, 999999).ToString();

            string subject = "Mã Khôi phục Mật khẩu (OTP)";
            string body = $"Mã OTP của bạn để khôi phục mật khẩu là: {otp}\n\n" +
                          $"Vui lòng sử dụng mã này để đặt lại mật khẩu của bạn. Mã có hiệu lực trong 5 phút.\n" +
                          $"Nếu bạn không yêu cầu thay đổi mật khẩu, vui lòng bỏ qua email này.";

            SendEmail(recipientEmail, subject, body);

            return otp;
        }

        private static void SendEmail(string recipientEmail, string subject, string body)
        {
            // Logic gửi mail thực tế
            if (SenderEmail == "YOUR_SENDER_EMAIL@gmail.com")
            {
                Console.WriteLine("CẢNH BÁO: Vui lòng cấu hình SenderEmail và SenderPassword trong EmailService.cs để gửi mail.");
                return;
            }

            try
            {
                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(SenderEmail);
                    mail.To.Add(recipientEmail);
                    mail.Subject = subject;
                    mail.Body = body;
                    mail.IsBodyHtml = false;

                    using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.Credentials = new NetworkCredential(SenderEmail, SenderPassword);
                        smtp.EnableSsl = true;
                        smtp.Send(mail);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi gửi email đến {recipientEmail}: {ex.Message}");
                throw new Exception("Không thể gửi email. Vui lòng kiểm tra cài đặt SMTP và mật khẩu ứng dụng (App Password).", ex);
            }
        }
    }
}