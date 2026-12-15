using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Server.Data;
using Shared.DTOs.Auth;
using Shared.Protocol;

namespace Server.Services
{
    public class PasswordResetService
    {
        private class ResetEntry
        {
            public byte[]? CodeHash;   // null nếu email không có tài khoản
            public DateTime SentAt;
            public int FailedAttempts;
        }

        private static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan ResendDelay = TimeSpan.FromSeconds(60);
        private const int MaxAttempts = 5;

        private readonly ConcurrentDictionary<string, ResetEntry> _entries = new();
        private readonly PasswordResetRepository _repository = new();
        private readonly EmailService _emailService = new();

        public async Task HandleForgotPasswordAsync(NetworkStream stream, Packet packet)
        {
            PasswordActionResponsePayload response;
            try
            {
                var payload = Packet.Unpack<ForgotPasswordRequestPayload>(packet.BodyBytes!);
                response = await CreateCodeAsync(Normalize(payload?.Email));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[RESET] {ex.Message}");
                response = Fail("Máy chủ đang lỗi, vui lòng thử lại.");
            }

            await PacketStream.WriteAsync(stream, Packet.Pack(MessageType.S2C_ForgotPasswordResponse, response));
        }

        public async Task HandleResetPasswordAsync(NetworkStream stream, Packet packet)
        {
            PasswordActionResponsePayload response;
            try
            {
                var payload = Packet.Unpack<ResetPasswordRequestPayload>(packet.BodyBytes!);
                response = await ResetAsync(payload);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[RESET] {ex.Message}");
                response = Fail("Máy chủ đang lỗi, vui lòng lấy mã mới rồi thử lại.");
            }

            await PacketStream.WriteAsync(stream, Packet.Pack(MessageType.S2C_ResetPasswordResponse, response));
        }

        private async Task<PasswordActionResponsePayload> CreateCodeAsync(string email)
        {
            if (email.Length == 0) return Fail("Vui lòng nhập email.");

            if (_entries.TryGetValue(email, out var old) && DateTime.UtcNow - old.SentAt < ResendDelay)
                return Fail("Vui lòng đợi 60 giây rồi gửi lại.");

            var entry = new ResetEntry { SentAt = DateTime.UtcNow };

            if (await _repository.EmailExistsAsync(email))
            {
                var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
                entry.CodeHash = Hash(code);
                // Gửi nền để client không phải chờ SMTP
                _ = Task.Run(() => _emailService.SendResetCodeAsync(email, code));
            }

            _entries[email] = entry;

            // Trả lời giống nhau để không lộ email nào đã đăng ký
            return Ok("Nếu email đã đăng ký, mã xác nhận sẽ được gửi tới hộp thư của bạn.");
        }

        private async Task<PasswordActionResponsePayload> ResetAsync(ResetPasswordRequestPayload? payload)
        {
            if (payload == null) return Fail("Dữ liệu không hợp lệ.");

            var email = Normalize(payload.Email);
            if (!IsValidPassword(payload.NewPassword))
                return Fail("Mật khẩu cần ít nhất 8 ký tự, có chữ hoa, chữ thường, số và ký tự đặc biệt.");

            const string invalid = "Mã không đúng hoặc đã hết hạn.";
            if (!_entries.TryGetValue(email, out var entry)) return Fail(invalid);

            lock (entry)
            {
                if (DateTime.UtcNow - entry.SentAt > CodeLifetime || entry.FailedAttempts >= MaxAttempts)
                    return Fail(invalid + " Hãy lấy mã mới.");

                if (entry.CodeHash == null
                    || !CryptographicOperations.FixedTimeEquals(entry.CodeHash, Hash(payload.Code.Trim())))
                {
                    entry.FailedAttempts++;
                    return Fail(invalid);
                }

                // Mỗi mã chỉ dùng được một lần
                if (!_entries.TryRemove(new KeyValuePair<string, ResetEntry>(email, entry)))
                    return Fail(invalid);
            }

            var (salt, hash) = AuthService.Create(payload.NewPassword);
            return await _repository.UpdatePasswordAsync(email, hash, salt)
                ? Ok("Đổi mật khẩu thành công.")
                : Fail("Không đổi được mật khẩu.");
        }

        private static string Normalize(string? email) => (email ?? "").Trim().ToLowerInvariant();

        private static byte[] Hash(string code) => SHA256.HashData(Encoding.UTF8.GetBytes(code));

        private static bool IsValidPassword(string s) =>
            s.Length >= 8 && s.Any(char.IsLower) && s.Any(char.IsUpper)
            && s.Any(char.IsDigit) && s.Any(c => !char.IsLetterOrDigit(c));

        private static PasswordActionResponsePayload Ok(string message) => new() { Success = true, Message = message };
        private static PasswordActionResponsePayload Fail(string message) => new() { Success = false, Message = message };
    }
}
