using Client.Forms;
using Client.Network;
using Client.Services;
using System.Diagnostics;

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
                if (response != null && response.User != null)
                {
                    Debug.WriteLine(response.User.Role.ToString());
                    switch (response.User.Role)
                    {
                        case 0:
                            var adminForm = new OrderManagementForm(_clientSocket);
                            adminForm.Show();
                            Hide();
                            break;
                        case 1:
                            var customerForm = new CustomerForm(_clientSocket);
                            customerForm.Show();
                            Hide();
                            break;
                    }
                }
                else
                {
                    MessageBox.Show("Đăng nhập thất bại! Vui lòng kiểm tra lại số điện thoại hoặc mật khẩu.");
                }
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var form = new ForgotPasswordForm(_clientSocket))
            {
                this.Hide();
                form.ShowDialog();
            }
            this.Show();
        }

        private void llbForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();                       

            using (var f = new ForgotPasswordForm(_clientSocket))
            {
                f.ShowDialog();                
            }

            this.Show();
        }
    }
}