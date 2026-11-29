using ClientApp.Network;
using ClientApp.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClientApp.Services
{
    public class NetworkManager
    {
        // 1. Biến static giữ instance duy nhất của Singleton
        private static NetworkManager _instance;

        // 2. Lock object đảm bảo Thread-safe khi khởi tạo trong môi trường đa luồng
        private static readonly object _lock = new object();

        // 3. Property truy cập Singleton Instance từ bất kỳ đâu trong App
        public static NetworkManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new NetworkManager();
                        }
                    }
                }
                return _instance;
            }
        }

        // 4. Quản lý instance SocketClient duy nhất
        public ServerListener Client { get; }

        // Cấu hình Server mặc định (Có thể đọc từ App.config hoặc UI)
        public string ServerIp { get; set; } = "127.0.0.1";
        public int ServerPort { get; set; } = 8080;

        // 5. Private Constructor: Ngăn không cho bên ngoài dùng từ khóa `new NetworkManager()`
        private NetworkManager()
        {
            Client = new ServerListener();
        }

        /// <summary>
        /// Hàm tiện ích hỗ trợ kết nối tới Server nhanh từ NetworkManager
        /// </summary>
        public async Task<bool> ConnectAsync(string ip = null, int port = 0)
        {
            if (!string.IsNullOrEmpty(ip)) ServerIp = ip;
            if (port > 0) ServerPort = port;

            return await Client.ConnectAsync(ServerIp, ServerPort);
        }

        /// <summary>
        /// Ngắt kết nối TCP khi người dùng Đăng xuất hoặc Đóng ứng dụng
        /// </summary>
        public void Disconnect()
        {
            Client.Disconnect();
        }
    }
}
