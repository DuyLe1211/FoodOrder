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
            SuspendLayout();
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(102, 63);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(374, 27);
            txtPhoneNumber.TabIndex = 0;
            txtPhoneNumber.Text = "0900000001";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(102, 133);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(374, 27);
            txtPassword.TabIndex = 1;
            txtPassword.Text = "zD0XZAEhGqK06easn37e+dlULUvyKYSxucYjzGmyKII=";
            // 
            // btnLogIn
            // 
            btnLogIn.Location = new Point(102, 212);
            btnLogIn.Name = "btnLogIn";
            btnLogIn.Size = new Size(94, 29);
            btnLogIn.TabIndex = 2;
            btnLogIn.Text = "Log In";
            btnLogIn.UseVisualStyleBackColor = true;
            btnLogIn.Click += btnLogIn_Click;
            // 
            // LogInForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(643, 450);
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
    }
}
