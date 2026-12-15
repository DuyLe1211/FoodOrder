using Client.Network;
using Client.Services;

namespace Client.Forms
{
    public partial class ForgotPasswordForm : Form
    {
        private readonly PasswordService _passwordService;

        public ForgotPasswordForm(ClientSocket clientSocket)
        {
            InitializeComponent();
            _passwordService = new PasswordService(clientSocket);
        }

        private async void btnSend_Click(object? sender, EventArgs e)
        {
            btnSend.Enabled = false;
            var response = await _passwordService.RequestCodeAsync(txtEmail.Text.Trim());
            if (IsDisposed) return;

            MessageBox.Show(response?.Message ?? "Không kết nối được máy chủ.");
            if (response?.Success == true) btnReset.Enabled = true;
            btnSend.Enabled = true;
        }

        private async void btnReset_Click(object? sender, EventArgs e)
        {
            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Hai mật khẩu không khớp.");
                return;
            }

            btnReset.Enabled = false;
            var response = await _passwordService.ResetAsync(
                txtEmail.Text.Trim(), txtCode.Text.Trim(), txtNewPassword.Text);
            if (IsDisposed) return;

            MessageBox.Show(response?.Message ?? "Không kết nối được máy chủ.");
            if (response?.Success == true) Close();
            else btnReset.Enabled = true;
        }
    }
}