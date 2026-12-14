namespace Client
{
    partial class LogInForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtPhoneNumber = new TextBox();
            txtPassword = new TextBox();
            btnLogIn = new Button();
            lblPhoneNumber = new Label();
            lblPassword = new Label();
            SuspendLayout();
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.BorderStyle = BorderStyle.FixedSingle;
            txtPhoneNumber.Location = new Point(189, 51);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(305, 27);
            txtPhoneNumber.TabIndex = 0;
            txtPhoneNumber.Text = "0900000001";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Location = new Point(189, 132);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(305, 27);
            txtPassword.TabIndex = 1;
            txtPassword.Text = "zD0XZAEhGqK06easn37e+dlULUvyKYSxucYjzGmyKII=";
            // 
            // btnLogIn
            // 
            btnLogIn.Location = new Point(400, 205);
            btnLogIn.Name = "btnLogIn";
            btnLogIn.Size = new Size(94, 29);
            btnLogIn.TabIndex = 2;
            btnLogIn.Text = "Đăng Nhập";
            btnLogIn.UseVisualStyleBackColor = true;
            btnLogIn.Click += btnLogIn_Click;
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Location = new Point(46, 54);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(119, 20);
            lblPhoneNumber.TabIndex = 3;
            lblPhoneNumber.Text = "SĐT Đăng Nhập:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(46, 135);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(75, 20);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Mật Khẩu:";
            // 
            // LogInForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(554, 273);
            Controls.Add(lblPassword);
            Controls.Add(lblPhoneNumber);
            Controls.Add(btnLogIn);
            Controls.Add(txtPassword);
            Controls.Add(txtPhoneNumber);
            Name = "LogInForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPhoneNumber;
        private TextBox txtPassword;
        private Button btnLogIn;
        private Label lblPhoneNumber;
        private Label lblPassword;
    }
}
