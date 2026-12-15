using Client.Forms;
using Client.Network;
using Client.Services;

namespace Client
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var authService = new AuthService();
            var clientSocket = new ClientSocket("127.0.0.1", 8080);
            var mainForm = new RegisterForm(clientSocket, authService);

            // RegisterForm là form chính, sống suốt vòng đời app (chỉ bị Hide), nên dùng nó để về luồng UI
            clientSocket.ConnectionLost += () =>
            {
                if (mainForm.IsDisposed || !mainForm.IsHandleCreated) return;
                mainForm.BeginInvoke(() => MessageBox.Show(
                    "Mất kết nối tới máy chủ. Vui lòng kiểm tra máy chủ rồi thử lại.",
                    "Mất kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning));
            };

            _ = clientSocket.ConnectAsync();
            Application.Run(mainForm);
        }
    }
}