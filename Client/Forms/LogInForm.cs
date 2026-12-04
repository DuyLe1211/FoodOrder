using Client.Forms;
using Client.Network;
using Client.Services;
using System.Diagnostics;
using System.Net.Security;
using System.Text.Json.Serialization;

namespace Client
{
    public partial class LogInForm : Form
    {
        AuthService _authService;
        ClientSocket _clientSocket;
        public LogInForm(ClientSocket clientSocket, AuthService authService)
        {
            InitializeComponent();
            _authService = authService;
            _clientSocket = clientSocket;
        }

        private async void btnLogIn_Click(object sender, EventArgs e)
        {
            var stream = _clientSocket.GetStream();
            if (stream != null) 
            {
                var response = await _authService.LogInAsync(_clientSocket, txtPhoneNumber.Text, txtPassword.Text);
                Debug.WriteLine(response.User.Role.ToString());
                Debug.WriteLine(response.User.Role.ToString());
                Debug.WriteLine(response.User.Role.ToString());
                Debug.WriteLine(response.User.Role.ToString());
                if (response != null)
                {
                    switch (response.User.Role)
                    {
                        case 1:
                            var customerForm = new CustomerForm(_clientSocket);
                            customerForm.Show();
                            Hide();
                            break;
                    }
                    
                }
                else
                {
                    MessageBox.Show("Dang Nhap That Bai!");
                }
            }
        }
    }
}
