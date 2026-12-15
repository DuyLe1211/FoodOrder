using Client.Network;
using Client.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Client.Forms
{
    public partial class RegisterForm : Form
    {
        AuthService _auth_service;
        ClientSocket _clientSocket;
        public RegisterForm(ClientSocket clientSocket, AuthService authService)
        {
            InitializeComponent();

            _auth_service = authService;
            _clientSocket = clientSocket;
        }

        static bool IsValidPhoneNumber(string s)
        {
            return s.Length == 10 && s[0] == '0' && s.All(c => c >= '0' && c <= '9');
        }

        static bool IsValidPassword(string s)
        {
            return s.Length >= 8
                    && s.Any(c => c >= 'a' && c <= 'z')
                    && s.Any(c => c >= 'A' && c <= 'Z')
                    && s.Any(c => c >= '0' && c <= '9')
                    && s.Any(c => !char.IsLetterOrDigit(c));
        }

        static bool IsValidName(string s)
        {
            return Regex.IsMatch(s, @"^[\p{L} ]+$");
        }

        static bool IsValidEmail(string s)
        {
            s = s.Trim();
            return MailAddress.TryCreate(s, out var addr)
                && addr.Address == s
                && addr.Host.Contains('.');
        }

        private bool ValidateInput()
        {
            if (txtPhoneNumber.Text.Trim().Length == 0)
            {
                txtPhoneNumber.InnerTextBox.Focus();
                lblPhoneNumberError.Text = "SĐT không được để trống!";
                return false;
            }
            else if (!IsValidPhoneNumber(txtPhoneNumber.Text.Trim()))
            {
                txtPhoneNumber.InnerTextBox.Focus();
                lblPhoneNumberError.Text = "SĐT phải có đúng 10 kí tự số và bắt đầu bằng số 0!";
                return false;
            }

            if (txtPassword.Text.Trim().Length == 0)
            {
                txtPassword.InnerTextBox.Focus();
                lblPasswordError.Text = "Mật khẩu không được để trống!";
                return false;
            }
            else if (!IsValidPassword(txtPassword.Text.Trim()))
            {
                txtPassword.InnerTextBox.Focus();
                lblPasswordError.Text = "Mật khẩu phải có it nhất 8 kí tự và phải có it nhất 1 chữ thướng, 1 chữ hoa, 1 chữ số và 1 kí tự đặc biệt!";
                return false;
            }

            if (txtConfirmPassword.Text.Trim().Length == 0)
            {
                txtConfirmPassword.InnerTextBox.Focus();
                lblConfirmPasswordError.Text = "Xác nhận mật khẩu không được để trống!";
                return false;
            }
            else if (txtPassword.Text != txtConfirmPassword.Text)
            {
                txtConfirmPassword.InnerTextBox.Focus();
                lblConfirmPasswordError.Text = "Xác nhận mật khẩu không khớp!";
                return false;
            }

            if (txtName.Text.Trim().Length == 0)
            {
                txtName.InnerTextBox.Focus();
                lblNameError.Text = "Họ và tên không được để trống!";
                return false;
            }
            else if (!IsValidName(txtName.Text.Trim()))
            {
                txtName.InnerTextBox.Focus();
                lblNameError.Text = "Họ tên chỉ được chứa chữ cái và khoảng trắng!";
                return false;
            }

            if (txtEmail.Text.Trim().Length == 0)
            {
                txtEmail.InnerTextBox.Focus();
                lblEmailError.Text = "Email không được để trống!";
                return false;
            }
            else if (!IsValidEmail(txtEmail.Text.Trim()))
            {
                txtEmail.InnerTextBox.Focus();
                lblEmailError.Text = "Email không hợp lệ, ví dụ: ten@mien.com!";
                return false;
            }

            return true;
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            btnRegister.Enabled = false;
            txtPhoneNumber.Enabled = false;
            txtConfirmPassword.Enabled = false;
            txtName.Enabled = false;
            txtEmail.Enabled = false;

            lblPhoneNumberError.Text = "";
            lblPasswordError.Text = "";
            lblConfirmPasswordError.Text = "";
            lblNameError.Text = "";
            lblEmailError.Text = "";

            if (ValidateInput())
            {
                var stream = _clientSocket.GetStream();
                if (stream != null)
                {
                    if (await _auth_service.RegisterAsync(_clientSocket, txtPhoneNumber.Text, txtPassword.Text, txtName.Text, txtEmail.Text))
                    {
                        var logInForm = new LogInForm(_clientSocket, _auth_service);
                        logInForm.Show();
                        Hide();
                    }
                    else
                    {
                        MessageBox.Show("Dang Ky That Bai");
                    }
                }
            }

            txtPhoneNumber.Enabled = true;
            txtConfirmPassword.Enabled = true;
            txtName.Enabled = true;
            txtEmail.Enabled = true;
            btnRegister.Enabled = true;
        }

        private void llbLogIn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var logInForm = new LogInForm(_clientSocket, _auth_service);
            logInForm.Show();
            Hide();
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            txtPassword.IsPassword = !txtPassword.IsPassword;
            btnTogglePassword.Text = txtPassword.IsPassword ? "Hiện" : "Ẩn";
        }

        private void btnToggleConfirmPassword_Click(object sender, EventArgs e)
        {
            txtConfirmPassword.IsPassword = !txtConfirmPassword.IsPassword;
            btnToggleConfirmPassword.Text = txtConfirmPassword.IsPassword ? "Hiện" : "Ẩn";
        }
    }
}
