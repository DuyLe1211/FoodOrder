using ClientApp.Network;
using ClientApp.Protocols;
using ClientApp.Protocols.Payloads;
using ServerApp.Protocols;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ClientApp.Services
{
    public class AuthService
    {
        private readonly ServerListener _socketClient;

        // Dùng TaskCompletionSource để biến Event thành Async Method (đợi kết quả từ Server)
        private TaskCompletionSource<LoginResponsePayload> _loginTcs;

        public AuthService()
        {
            // Lấy instance SocketClient dùng chung từ NetworkManager Singleton
            _socketClient = NetworkManager.Instance.Client;
        }

        /// <summary>
        /// Gửi yêu cầu đăng nhập sang Server và chờ phản hồi kết quả bất đồng bộ
        /// </summary>
        /// <param name="username">Tên đăng nhập</param>
        /// <param name="password">Mật khẩu</param>
        /// <param name="timeoutMs">Thời gian chờ tối đa (mặc định 5000ms)</param>
        public async Task<LoginResponsePayload> LoginAsync(string username, string password, int timeoutMs = 5000)
        {
            if (!_socketClient.IsConnected)
            {
                return new LoginResponsePayload
                {
                    IsSuccess = false,
                    Message = "Chưa kết nối tới máy chủ!"
                };
            }

            // 1. Khởi tạo TCS mới cho phiên đăng nhập này
            _loginTcs = new TaskCompletionSource<LoginResponsePayload>();

            // 2. Đăng ký lắng nghe Event nhận gói tin từ SocketClient
            _socketClient.OnPacketReceived += OnPacketReceivedHandler;

            try
            {
                // 3. Tạo Payload và đóng gói theo Custom Protocol (Header + JSON Body)
                var requestPayload = new LoginRequestPayload
                {
                    Username = username,
                    Password = password
                };

                byte[] packetBytes = PacketFormatter.Pack<LoginRequestPayload>(OpCode.C2S_Login, requestPayload);

                // 4. Gửi mảng byte sang Server
                await _socketClient.SendAsync(packetBytes);

                // 5. Chờ Server phản hồi HOẶC Timeout nếu mạng có sự cố
                var timeoutTask = Task.Delay(timeoutMs);
                var completedTask = await Task.WhenAny(_loginTcs.Task, timeoutTask);

                if (completedTask == timeoutTask)
                {
                    return new LoginResponsePayload
                    {
                        IsSuccess = false,
                        Message = "Yêu cầu đăng nhập quá thời gian chờ (Timeout)!"
                    };
                }

                // Trả về kết quả giải mã từ Server
                return await _loginTcs.Task;
            }
            catch (Exception ex)
            {
                return new LoginResponsePayload
                {
                    IsSuccess = false,
                    Message = $"Lỗi khi gửi dữ liệu: {ex.Message}"
                };
            }
            finally
            {
                // 6. Hủy đăng ký Event để tránh rò rỉ bộ nhớ (Memory Leak)
                _socketClient.OnPacketReceived -= OnPacketReceivedHandler;
            }
        }

        /// <summary>
        /// Lắng nghe gói tin từ SocketClient và trích xuất dữ liệu đăng nhập
        /// </summary>
        private void OnPacketReceivedHandler(object sender, PacketReceivedEventArgs e)
        {
            // Chỉ xử lý nếu gói tin nhận được đúng là OpCode S2C_LoginResult
            if (e.CommandId == OpCode.S2C_LoginResult)
            {
                try
                {
                    string jsonBody = Encoding.UTF8.GetString(e.BodyData);
                    var response = JsonSerializer.Deserialize<LoginResponsePayload>(jsonBody);

                    // Gán kết quả vào TCS để giải phóng hàm LoginAsync đang đứng đợi
                    _loginTcs?.TrySetResult(response);
                }
                catch (Exception ex)
                {
                    _loginTcs?.TrySetResult(new LoginResponsePayload
                    {
                        IsSuccess = false,
                        Message = $"Lỗi parse gói tin phản hồi: {ex.Message}"
                    });
                }
            }
        }
    }
}
