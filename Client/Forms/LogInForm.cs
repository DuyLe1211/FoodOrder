using Client.Network;
using Client.Services;
using System.Net.Security;
using System.Text.Json.Serialization;

namespace Client
{
    public partial class LogInForm : Form
    {
        AuthService _authService;
        ClientSocket _clientSocket;
        public LogInForm(AuthService authService, ClientSocket clientSocket)
        {
            InitializeComponent();
            _authService = authService;
            _clientSocket = clientSocket;
        }

        private async void btnLogIn_Click(object sender, EventArgs e)
        {
            var stream = _clientSocket.GetStream();
            if (stream != null) await _authService.LogInAsync(_clientSocket, txtPhoneNumber.Text, txtPassword.Text);
        }
    }
}
