namespace Client.Forms
{
    partial class RegisterForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblPhoneNumber = new Label();
            lblPassword = new Label();
            lblComfirmPassword = new Label();
            lblName = new Label();
            lblEmail = new Label();
            llbLogIn = new LinkLabel();
            txtPhoneNumber = new TextBox();
            txtPassword = new TextBox();
            txtConfirmPassword = new TextBox();
            txtName = new TextBox();
            txtEmail = new TextBox();
            btnRegister = new Button();
            btnLeave = new Button();
            SuspendLayout();
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Location = new Point(30, 44);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(119, 20);
            lblPhoneNumber.TabIndex = 0;
            lblPhoneNumber.Text = "SĐT Đăng Nhập:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(34, 108);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(75, 20);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Mật Khẩu:";
            // 
            // lblComfirmPassword
            // 
            lblComfirmPassword.AutoSize = true;
            lblComfirmPassword.Location = new Point(30, 179);
            lblComfirmPassword.Name = "lblComfirmPassword";
            lblComfirmPassword.Size = new Size(142, 20);
            lblComfirmPassword.TabIndex = 2;
            lblComfirmPassword.Text = "Xác Nhận Mật Khẩu:";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(34, 248);
            lblName.Name = "lblName";
            lblName.Size = new Size(79, 20);
            lblName.TabIndex = 3;
            lblName.Text = "Họ Và Tên:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(34, 318);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email:";
            // 
            // llbLogIn
            // 
            llbLogIn.AutoSize = true;
            llbLogIn.Location = new Point(240, 421);
            llbLogIn.Name = "llbLogIn";
            llbLogIn.Size = new Size(120, 20);
            llbLogIn.TabIndex = 5;
            llbLogIn.TabStop = true;
            llbLogIn.Text = "Đã có tài khoản?";
            llbLogIn.LinkClicked += llbLogIn_LinkClicked;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(183, 41);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(177, 27);
            txtPhoneNumber.TabIndex = 6;
            txtPhoneNumber.Text = "0123456789";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(183, 105);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(177, 27);
            txtPassword.TabIndex = 7;
            txtPassword.Text = "123qwe!@#QWE";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(183, 176);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '*';
            txtConfirmPassword.Size = new Size(177, 27);
            txtConfirmPassword.TabIndex = 8;
            txtConfirmPassword.Text = "123qwe!@#QWE";
            // 
            // txtName
            // 
            txtName.Location = new Point(183, 245);
            txtName.Name = "txtName";
            txtName.Size = new Size(177, 27);
            txtName.TabIndex = 9;
            txtName.Text = "Tran Van A";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(183, 315);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(177, 27);
            txtEmail.TabIndex = 10;
            txtEmail.Text = "tuitena@gmail.com";
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(150, 377);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(94, 29);
            btnRegister.TabIndex = 11;
            btnRegister.Text = "Đăng Ký";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnLeave
            // 
            btnLeave.Location = new Point(266, 377);
            btnLeave.Name = "btnLeave";
            btnLeave.Size = new Size(94, 29);
            btnLeave.TabIndex = 12;
            btnLeave.Text = "Thoát";
            btnLeave.UseVisualStyleBackColor = true;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(406, 450);
            Controls.Add(btnLeave);
            Controls.Add(btnRegister);
            Controls.Add(txtEmail);
            Controls.Add(txtName);
            Controls.Add(txtConfirmPassword);
            Controls.Add(txtPassword);
            Controls.Add(txtPhoneNumber);
            Controls.Add(llbLogIn);
            Controls.Add(lblEmail);
            Controls.Add(lblName);
            Controls.Add(lblComfirmPassword);
            Controls.Add(lblPassword);
            Controls.Add(lblPhoneNumber);
            Name = "RegisterForm";
            Text = "Register";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPhoneNumber;
        private Label lblPassword;
        private Label lblComfirmPassword;
        private Label lblName;
        private Label lblEmail;
        private LinkLabel llbLogIn;
        private TextBox txtPhoneNumber;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private TextBox txtName;
        private TextBox txtEmail;
        private Button btnRegister;
        private Button btnLeave;
    }
}