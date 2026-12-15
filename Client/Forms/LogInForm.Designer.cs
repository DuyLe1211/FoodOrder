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
            tblRoot = new Client.Controls.BufferedTableLayoutPanel();
            pnlLoginCard = new Client.Controls.RoundedPanel();
            tblLoginCard = new Client.Controls.BufferedTableLayoutPanel();
            tblLoginHeader = new Client.Controls.BufferedTableLayoutPanel();
            pnlLoginAccentBar = new Client.Controls.RoundedPanel();
            tblLoginTitleStack = new Client.Controls.BufferedTableLayoutPanel();
            lblTitle = new Label();
            lblSubTitle = new Label();
            pnlLoginDivider = new Panel();
            lblPhoneNumber = new Label();
            txtPhoneNumber = new Client.Controls.ModernInputBox();
            lblPassword = new Label();
            tblPasswordRow = new Client.Controls.BufferedTableLayoutPanel();
            txtPassword = new Client.Controls.ModernInputBox();
            btnTogglePassword = new Client.Controls.RoundedButton();
            btnLogIn = new Client.Controls.RoundedButton();
            llbRegister = new LinkLabel();
            llbForgotPassword = new LinkLabel();
            tblRoot.SuspendLayout();
            pnlLoginCard.SuspendLayout();
            tblLoginCard.SuspendLayout();
            tblLoginHeader.SuspendLayout();
            tblLoginTitleStack.SuspendLayout();
            tblPasswordRow.SuspendLayout();
            SuspendLayout();
            // 
            // tblRoot
            // 
            tblRoot.BackColor = Color.FromArgb(239, 236, 230);
            tblRoot.ColumnCount = 3;
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblRoot.ColumnStyles.Add(new ColumnStyle());
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblRoot.Controls.Add(pnlLoginCard, 1, 1);
            tblRoot.Dock = DockStyle.Fill;
            tblRoot.Location = new Point(0, 0);
            tblRoot.Margin = new Padding(0);
            tblRoot.Name = "tblRoot";
            tblRoot.RowCount = 3;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblRoot.RowStyles.Add(new RowStyle());
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblRoot.Size = new Size(998, 712);
            tblRoot.TabIndex = 0;
            // 
            // pnlLoginCard
            // 
            pnlLoginCard.Anchor = AnchorStyles.None;
            pnlLoginCard.BackColor = Color.White;
            pnlLoginCard.BorderColor = Color.FromArgb(228, 221, 211);
            pnlLoginCard.Controls.Add(tblLoginCard);
            pnlLoginCard.CornerRadius = 16;
            pnlLoginCard.Location = new Point(279, 139);
            pnlLoginCard.Margin = new Padding(0);
            pnlLoginCard.Name = "pnlLoginCard";
            pnlLoginCard.Padding = new Padding(28, 26, 28, 28);
            pnlLoginCard.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlLoginCard.Size = new Size(440, 434);
            pnlLoginCard.TabIndex = 0;
            // 
            // tblLoginCard
            // 
            tblLoginCard.BackColor = Color.White;
            tblLoginCard.ColumnCount = 1;
            tblLoginCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblLoginCard.Controls.Add(tblLoginHeader, 0, 0);
            tblLoginCard.Controls.Add(pnlLoginDivider, 0, 1);
            tblLoginCard.Controls.Add(lblPhoneNumber, 0, 2);
            tblLoginCard.Controls.Add(txtPhoneNumber, 0, 3);
            tblLoginCard.Controls.Add(lblPassword, 0, 4);
            tblLoginCard.Controls.Add(tblPasswordRow, 0, 5);
            tblLoginCard.Controls.Add(btnLogIn, 0, 6);
            tblLoginCard.Controls.Add(llbRegister, 0, 7);
            tblLoginCard.Controls.Add(llbForgotPassword, 0, 8);
            tblLoginCard.Dock = DockStyle.Fill;
            tblLoginCard.Location = new Point(28, 26);
            tblLoginCard.Margin = new Padding(0);
            tblLoginCard.Name = "tblLoginCard";
            tblLoginCard.RowCount = 9;
            tblLoginCard.RowStyles.Add(new RowStyle());
            tblLoginCard.RowStyles.Add(new RowStyle());
            tblLoginCard.RowStyles.Add(new RowStyle());
            tblLoginCard.RowStyles.Add(new RowStyle());
            tblLoginCard.RowStyles.Add(new RowStyle());
            tblLoginCard.RowStyles.Add(new RowStyle());
            tblLoginCard.RowStyles.Add(new RowStyle());
            tblLoginCard.RowStyles.Add(new RowStyle());
            tblLoginCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tblLoginCard.Size = new Size(384, 380);
            tblLoginCard.TabIndex = 0;
            // 
            // tblLoginHeader
            // 
            tblLoginHeader.AutoSize = true;
            tblLoginHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblLoginHeader.BackColor = Color.White;
            tblLoginHeader.ColumnCount = 2;
            tblLoginHeader.ColumnStyles.Add(new ColumnStyle());
            tblLoginHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblLoginHeader.Controls.Add(pnlLoginAccentBar, 0, 0);
            tblLoginHeader.Controls.Add(tblLoginTitleStack, 1, 0);
            tblLoginHeader.Dock = DockStyle.Fill;
            tblLoginHeader.Location = new Point(0, 0);
            tblLoginHeader.Margin = new Padding(0);
            tblLoginHeader.Name = "tblLoginHeader";
            tblLoginHeader.RowCount = 1;
            tblLoginHeader.RowStyles.Add(new RowStyle());
            tblLoginHeader.Size = new Size(384, 52);
            tblLoginHeader.TabIndex = 0;
            // 
            // pnlLoginAccentBar
            // 
            pnlLoginAccentBar.Anchor = AnchorStyles.Left;
            pnlLoginAccentBar.BackColor = Color.FromArgb(44, 24, 16);
            pnlLoginAccentBar.BorderColor = Color.FromArgb(220, 229, 225);
            pnlLoginAccentBar.BorderThickness = 0F;
            pnlLoginAccentBar.CardBackColor = Color.FromArgb(44, 24, 16);
            pnlLoginAccentBar.CornerRadius = 3;
            pnlLoginAccentBar.Location = new Point(0, 4);
            pnlLoginAccentBar.Margin = new Padding(0, 0, 12, 0);
            pnlLoginAccentBar.Name = "pnlLoginAccentBar";
            pnlLoginAccentBar.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlLoginAccentBar.Size = new Size(6, 44);
            pnlLoginAccentBar.TabIndex = 0;
            // 
            // tblLoginTitleStack
            // 
            tblLoginTitleStack.Anchor = AnchorStyles.Left;
            tblLoginTitleStack.AutoSize = true;
            tblLoginTitleStack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblLoginTitleStack.BackColor = Color.White;
            tblLoginTitleStack.ColumnCount = 1;
            tblLoginTitleStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblLoginTitleStack.Controls.Add(lblTitle, 0, 0);
            tblLoginTitleStack.Controls.Add(lblSubTitle, 0, 1);
            tblLoginTitleStack.Location = new Point(18, 0);
            tblLoginTitleStack.Margin = new Padding(0);
            tblLoginTitleStack.Name = "tblLoginTitleStack";
            tblLoginTitleStack.RowCount = 2;
            tblLoginTitleStack.RowStyles.Add(new RowStyle());
            tblLoginTitleStack.RowStyles.Add(new RowStyle());
            tblLoginTitleStack.Size = new Size(294, 52);
            tblLoginTitleStack.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(38, 22, 16);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Margin = new Padding(0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(146, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ĐĂNG NHẬP";
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 8.5F);
            lblSubTitle.ForeColor = Color.FromArgb(125, 110, 101);
            lblSubTitle.Location = new Point(0, 32);
            lblSubTitle.Margin = new Padding(0, 2, 0, 0);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(294, 20);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "Nhập số điện thoại và mật khẩu để tiếp tục";
            // 
            // pnlLoginDivider
            // 
            pnlLoginDivider.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlLoginDivider.BackColor = Color.FromArgb(234, 229, 221);
            pnlLoginDivider.Location = new Point(0, 66);
            pnlLoginDivider.Margin = new Padding(0, 14, 0, 16);
            pnlLoginDivider.MaximumSize = new Size(0, 2);
            pnlLoginDivider.MinimumSize = new Size(0, 2);
            pnlLoginDivider.Name = "pnlLoginDivider";
            pnlLoginDivider.Size = new Size(384, 2);
            pnlLoginDivider.TabIndex = 1;
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblPhoneNumber.ForeColor = Color.FromArgb(92, 74, 64);
            lblPhoneNumber.Location = new Point(0, 84);
            lblPhoneNumber.Margin = new Padding(0, 0, 0, 6);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(124, 20);
            lblPhoneNumber.TabIndex = 2;
            lblPhoneNumber.Text = "SĐT Đăng Nhập:";
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.BackColor = Color.FromArgb(250, 248, 245);
            txtPhoneNumber.BorderColor = Color.FromArgb(221, 213, 202);
            txtPhoneNumber.BorderThickness = 1.2F;
            txtPhoneNumber.CardBackColor = Color.FromArgb(250, 248, 245);
            txtPhoneNumber.CornerRadius = 10;
            txtPhoneNumber.DefaultBorderColor = Color.FromArgb(221, 213, 202);
            txtPhoneNumber.Dock = DockStyle.Fill;
            txtPhoneNumber.FocusBorderColor = Color.FromArgb(44, 24, 16);
            txtPhoneNumber.Font = new Font("Segoe UI", 9.2F);
            txtPhoneNumber.Location = new Point(0, 110);
            txtPhoneNumber.Margin = new Padding(0, 0, 0, 14);
            txtPhoneNumber.MinimumSize = new Size(5, 42);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Padding = new Padding(11, 8, 11, 8);
            txtPhoneNumber.PlaceholderText = "VD: 0901234567";
            txtPhoneNumber.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtPhoneNumber.Size = new Size(384, 42);
            txtPhoneNumber.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(92, 74, 64);
            lblPassword.Location = new Point(0, 166);
            lblPassword.Margin = new Padding(0, 0, 0, 6);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(81, 20);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Mật Khẩu:";
            // 
            // tblPasswordRow
            // 
            tblPasswordRow.AutoSize = true;
            tblPasswordRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblPasswordRow.BackColor = Color.White;
            tblPasswordRow.ColumnCount = 2;
            tblPasswordRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblPasswordRow.ColumnStyles.Add(new ColumnStyle());
            tblPasswordRow.Controls.Add(txtPassword, 0, 0);
            tblPasswordRow.Controls.Add(btnTogglePassword, 1, 0);
            tblPasswordRow.Dock = DockStyle.Fill;
            tblPasswordRow.Location = new Point(0, 192);
            tblPasswordRow.Margin = new Padding(0, 0, 0, 22);
            tblPasswordRow.Name = "tblPasswordRow";
            tblPasswordRow.RowCount = 1;
            tblPasswordRow.RowStyles.Add(new RowStyle());
            tblPasswordRow.Size = new Size(384, 42);
            tblPasswordRow.TabIndex = 5;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(250, 248, 245);
            txtPassword.BorderColor = Color.FromArgb(221, 213, 202);
            txtPassword.BorderThickness = 1.2F;
            txtPassword.CardBackColor = Color.FromArgb(250, 248, 245);
            txtPassword.CornerRadius = 10;
            txtPassword.DefaultBorderColor = Color.FromArgb(221, 213, 202);
            txtPassword.Dock = DockStyle.Fill;
            txtPassword.FocusBorderColor = Color.FromArgb(44, 24, 16);
            txtPassword.Font = new Font("Segoe UI", 9.2F);
            txtPassword.IsPassword = true;
            txtPassword.Location = new Point(0, 0);
            txtPassword.Margin = new Padding(0, 0, 8, 0);
            txtPassword.MinimumSize = new Size(5, 42);
            txtPassword.Name = "txtPassword";
            txtPassword.Padding = new Padding(11, 8, 11, 8);
            txtPassword.PlaceholderText = "Nhập mật khẩu...";
            txtPassword.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtPassword.Size = new Size(312, 42);
            txtPassword.TabIndex = 0;
            // 
            // btnTogglePassword
            // 
            btnTogglePassword.Anchor = AnchorStyles.Right;
            btnTogglePassword.BorderColor = Color.Transparent;
            btnTogglePassword.Cursor = Cursors.Hand;
            btnTogglePassword.DisabledBackColor = Color.FromArgb(221, 213, 202);
            btnTogglePassword.DisabledForeColor = Color.FromArgb(130, 117, 107);
            btnTogglePassword.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnTogglePassword.ForeColor = Color.FromArgb(44, 24, 16);
            btnTogglePassword.GradientEndColor = Color.Empty;
            btnTogglePassword.HoverBackColor = Color.FromArgb(226, 217, 204);
            btnTogglePassword.HoverGradientEndColor = Color.Empty;
            btnTogglePassword.Location = new Point(320, 0);
            btnTogglePassword.Margin = new Padding(0);
            btnTogglePassword.Name = "btnTogglePassword";
            btnTogglePassword.NormalBackColor = Color.FromArgb(239, 234, 226);
            btnTogglePassword.PressedBackColor = Color.FromArgb(212, 200, 184);
            btnTogglePassword.Size = new Size(64, 42);
            btnTogglePassword.TabIndex = 1;
            btnTogglePassword.TabStop = false;
            btnTogglePassword.Text = "Hiện";
            btnTogglePassword.Click += btnTogglePassword_Click;
            // 
            // btnLogIn
            // 
            btnLogIn.BorderColor = Color.Transparent;
            btnLogIn.CornerRadius = 21;
            btnLogIn.Cursor = Cursors.Hand;
            btnLogIn.DisabledBackColor = Color.FromArgb(221, 213, 202);
            btnLogIn.DisabledForeColor = Color.FromArgb(130, 117, 107);
            btnLogIn.Dock = DockStyle.Fill;
            btnLogIn.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnLogIn.ForeColor = Color.FromArgb(250, 246, 240);
            btnLogIn.GradientEndColor = Color.FromArgb(68, 39, 27);
            btnLogIn.HoverBackColor = Color.FromArgb(62, 35, 24);
            btnLogIn.HoverGradientEndColor = Color.FromArgb(92, 54, 38);
            btnLogIn.Location = new Point(0, 256);
            btnLogIn.Margin = new Padding(0);
            btnLogIn.MinimumSize = new Size(160, 50);
            btnLogIn.Name = "btnLogIn";
            btnLogIn.NormalBackColor = Color.FromArgb(44, 24, 16);
            btnLogIn.PressedBackColor = Color.FromArgb(28, 15, 10);
            btnLogIn.Size = new Size(384, 50);
            btnLogIn.TabIndex = 6;
            btnLogIn.Text = "ĐĂNG NHẬP  →";
            btnLogIn.Click += btnLogIn_Click;
            // 
            // llbRegister
            // 
            llbRegister.ActiveLinkColor = Color.FromArgb(44, 24, 16);
            llbRegister.Anchor = AnchorStyles.None;
            llbRegister.AutoSize = true;
            llbRegister.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            llbRegister.LinkBehavior = LinkBehavior.HoverUnderline;
            llbRegister.LinkColor = Color.FromArgb(140, 90, 60);
            llbRegister.Location = new Point(130, 320);
            llbRegister.Margin = new Padding(0, 14, 0, 0);
            llbRegister.Name = "llbRegister";
            llbRegister.Size = new Size(124, 20);
            llbRegister.TabIndex = 7;
            llbRegister.TabStop = true;
            llbRegister.Text = "Đã có tài khoản?";
            llbRegister.VisitedLinkColor = Color.FromArgb(140, 90, 60);
            llbRegister.LinkClicked += llbRegister_LinkClicked;
            // 
            // llbForgotPassword
            // 
            llbForgotPassword.ActiveLinkColor = Color.FromArgb(44, 24, 16);
            llbForgotPassword.Anchor = AnchorStyles.None;
            llbForgotPassword.AutoSize = true;
            llbForgotPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            llbForgotPassword.LinkBehavior = LinkBehavior.HoverUnderline;
            llbForgotPassword.LinkColor = Color.FromArgb(140, 90, 60);
            llbForgotPassword.Location = new Point(130, 357);
            llbForgotPassword.Margin = new Padding(0, 14, 0, 0);
            llbForgotPassword.Name = "llbForgotPassword";
            llbForgotPassword.Size = new Size(123, 20);
            llbForgotPassword.TabIndex = 9;
            llbForgotPassword.TabStop = true;
            llbForgotPassword.Text = "Quên mật khẩu?";
            llbForgotPassword.VisitedLinkColor = Color.FromArgb(140, 90, 60);
            llbForgotPassword.LinkClicked += llbForgotPassword_LinkClicked;
            // 
            // LogInForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(239, 236, 230);
            ClientSize = new Size(998, 712);
            Controls.Add(tblRoot);
            MinimumSize = new Size(520, 500);
            Name = "LogInForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập";
            tblRoot.ResumeLayout(false);
            pnlLoginCard.ResumeLayout(false);
            tblLoginCard.ResumeLayout(false);
            tblLoginCard.PerformLayout();
            tblLoginHeader.ResumeLayout(false);
            tblLoginHeader.PerformLayout();
            tblLoginTitleStack.ResumeLayout(false);
            tblLoginTitleStack.PerformLayout();
            tblPasswordRow.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Controls.BufferedTableLayoutPanel tblRoot;
        private Controls.RoundedPanel pnlLoginCard;
        private Controls.BufferedTableLayoutPanel tblLoginCard;
        private Controls.BufferedTableLayoutPanel tblLoginHeader;
        private Controls.RoundedPanel pnlLoginAccentBar;
        private Controls.BufferedTableLayoutPanel tblLoginTitleStack;
        private Label lblTitle;
        private Label lblSubTitle;
        private Panel pnlLoginDivider;
        private Label lblPhoneNumber;
        private Controls.ModernInputBox txtPhoneNumber;
        private Label lblPassword;
        private Controls.BufferedTableLayoutPanel tblPasswordRow;
        private Controls.ModernInputBox txtPassword;
        private Controls.RoundedButton btnTogglePassword;
        private Controls.RoundedButton btnLogIn;
        private LinkLabel llbRegister;
        private LinkLabel llbForgotPassword;
    }
}
