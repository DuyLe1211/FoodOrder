using Client.Network;
using Client.Services;

namespace Client.Forms
{
    public class ForgotPasswordForm : Form
    {
        private readonly PasswordService _passwordService;

        private readonly TextBox txtEmail = new() { Width = 260 };
        private readonly TextBox txtCode = new() { Width = 260, MaxLength = 6 };
        private readonly TextBox txtPassword = new() { Width = 260, UseSystemPasswordChar = true };
        private readonly TextBox txtConfirm = new() { Width = 260, UseSystemPasswordChar = true };
        private readonly Button btnSend = new() { Text = "Gửi mã", AutoSize = true };
        private readonly Button btnReset = new() { Text = "Đổi mật khẩu", AutoSize = true, Enabled = false };

        public ForgotPasswordForm(ClientSocket clientSocket)
        {
            _passwordService = new PasswordService(clientSocket);

            Text = "Quên mật khẩu";
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(470, 300);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(20) };
            AddRow(table, "Email:", txtEmail);
            AddRow(table, "", btnSend);
            AddRow(table, "Mã xác nhận:", txtCode);
            AddRow(table, "Mật khẩu mới:", txtPassword);
            AddRow(table, "Nhập lại:", txtConfirm);
            AddRow(table, "", btnReset);
            Controls.Add(table);

            btnSend.Click += BtnSend_Click;
            btnReset.Click += BtnReset_Click;
        }

        private static void AddRow(TableLayoutPanel table, string label, Control control)
        {
            table.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(3, 8, 10, 8) });
            table.Controls.Add(control);
        }

        private async void BtnSend_Click(object? sender, EventArgs e)
        {
            btnSend.Enabled = false;
            var response = await _passwordService.RequestCodeAsync(txtEmail.Text.Trim());
            if (IsDisposed) return;

            MessageBox.Show(response?.Message ?? "Không kết nối được máy chủ.");
            if (response?.Success == true) btnReset.Enabled = true;
            btnSend.Enabled = true;
        }

        private async void BtnReset_Click(object? sender, EventArgs e)
        {
            if (txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("Hai mật khẩu không khớp.");
                return;
            }

            btnReset.Enabled = false;
            var response = await _passwordService.ResetAsync(txtEmail.Text.Trim(), txtCode.Text.Trim(), txtPassword.Text);
            if (IsDisposed) return;

            MessageBox.Show(response?.Message ?? "Không kết nối được máy chủ.");
            if (response?.Success == true) Close();
            else btnReset.Enabled = true;
        }
    }
}
