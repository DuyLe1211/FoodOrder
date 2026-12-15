namespace Client.Forms
{
    partial class ForgotPasswordForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tblRoot = new Client.Controls.BufferedTableLayoutPanel();
            pnlCard = new Client.Controls.RoundedPanel();
            tblCard = new Client.Controls.BufferedTableLayoutPanel();
            tblHeader = new Client.Controls.BufferedTableLayoutPanel();
            pnlAccentBar = new Client.Controls.RoundedPanel();
            tblTitleStack = new Client.Controls.BufferedTableLayoutPanel();
            lblTitle = new Label();
            lblSubTitle = new Label();
            pnlDivider = new Panel();
            lblEmail = new Label();
            tblEmailRow = new Client.Controls.BufferedTableLayoutPanel();
            txtEmail = new Client.Controls.ModernInputBox();
            btnSend = new Client.Controls.RoundedButton();
            lblCode = new Label();
            txtCode = new Client.Controls.ModernInputBox();
            lblNewPassword = new Label();
            txtNewPassword = new Client.Controls.ModernInputBox();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new Client.Controls.ModernInputBox();
            btnReset = new Client.Controls.RoundedButton();
            tblRoot.SuspendLayout();
            pnlCard.SuspendLayout();
            tblCard.SuspendLayout();
            tblHeader.SuspendLayout();
            tblTitleStack.SuspendLayout();
            tblEmailRow.SuspendLayout();
            SuspendLayout();
            //
            // tblRoot
            //
            tblRoot.BackColor = Color.FromArgb(239, 236, 230);
            tblRoot.ColumnCount = 3;
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblRoot.ColumnStyles.Add(new ColumnStyle());
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblRoot.Controls.Add(pnlCard, 1, 1);
            tblRoot.Dock = DockStyle.Fill;
            tblRoot.Location = new Point(0, 0);
            tblRoot.Margin = new Padding(0);
            tblRoot.Name = "tblRoot";
            tblRoot.RowCount = 3;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblRoot.RowStyles.Add(new RowStyle());
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblRoot.Size = new Size(520, 620);
            tblRoot.TabIndex = 0;
            //
            // pnlCard
            //
            pnlCard.Anchor = AnchorStyles.None;
            pnlCard.BackColor = Color.White;
            pnlCard.BorderColor = Color.FromArgb(228, 221, 211);
            pnlCard.Controls.Add(tblCard);
            pnlCard.CornerRadius = 16;
            pnlCard.Location = new Point(40, 40);
            pnlCard.Margin = new Padding(0);
            pnlCard.Name = "pnlCard";
            pnlCard.Padding = new Padding(28, 26, 28, 28);
            pnlCard.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlCard.Size = new Size(440, 540);
            pnlCard.TabIndex = 0;
            //
            // tblCard
            //
            tblCard.BackColor = Color.White;
            tblCard.ColumnCount = 1;
            tblCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblCard.Controls.Add(tblHeader, 0, 0);
            tblCard.Controls.Add(pnlDivider, 0, 1);
            tblCard.Controls.Add(lblEmail, 0, 2);
            tblCard.Controls.Add(tblEmailRow, 0, 3);
            tblCard.Controls.Add(lblCode, 0, 4);
            tblCard.Controls.Add(txtCode, 0, 5);
            tblCard.Controls.Add(lblNewPassword, 0, 6);
            tblCard.Controls.Add(txtNewPassword, 0, 7);
            tblCard.Controls.Add(lblConfirmPassword, 0, 8);
            tblCard.Controls.Add(txtConfirmPassword, 0, 9);
            tblCard.Controls.Add(btnReset, 0, 10);
            tblCard.Dock = DockStyle.Fill;
            tblCard.Location = new Point(28, 26);
            tblCard.Margin = new Padding(0);
            tblCard.Name = "tblCard";
            tblCard.RowCount = 11;
            tblCard.RowStyles.Add(new RowStyle());
            tblCard.RowStyles.Add(new RowStyle());
            tblCard.RowStyles.Add(new RowStyle());
            tblCard.RowStyles.Add(new RowStyle());
            tblCard.RowStyles.Add(new RowStyle());
            tblCard.RowStyles.Add(new RowStyle());
            tblCard.RowStyles.Add(new RowStyle());
            tblCard.RowStyles.Add(new RowStyle());
            tblCard.RowStyles.Add(new RowStyle());
            tblCard.RowStyles.Add(new RowStyle());
            tblCard.RowStyles.Add(new RowStyle());
            tblCard.Size = new Size(384, 486);
            tblCard.TabIndex = 0;
            //
            // tblHeader
            //
            tblHeader.AutoSize = true;
            tblHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblHeader.BackColor = Color.White;
            tblHeader.ColumnCount = 2;
            tblHeader.ColumnStyles.Add(new ColumnStyle());
            tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblHeader.Controls.Add(pnlAccentBar, 0, 0);
            tblHeader.Controls.Add(tblTitleStack, 1, 0);
            tblHeader.Dock = DockStyle.Fill;
            tblHeader.Location = new Point(0, 0);
            tblHeader.Margin = new Padding(0);
            tblHeader.Name = "tblHeader";
            tblHeader.RowCount = 1;
            tblHeader.RowStyles.Add(new RowStyle());
            tblHeader.Size = new Size(384, 52);
            tblHeader.TabIndex = 0;
            //
            // pnlAccentBar
            //
            pnlAccentBar.Anchor = AnchorStyles.Left;
            pnlAccentBar.BackColor = Color.FromArgb(44, 24, 16);
            pnlAccentBar.BorderColor = Color.FromArgb(220, 229, 225);
            pnlAccentBar.BorderThickness = 0F;
            pnlAccentBar.CardBackColor = Color.FromArgb(44, 24, 16);
            pnlAccentBar.CornerRadius = 3;
            pnlAccentBar.Location = new Point(0, 4);
            pnlAccentBar.Margin = new Padding(0, 0, 12, 0);
            pnlAccentBar.Name = "pnlAccentBar";
            pnlAccentBar.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlAccentBar.Size = new Size(6, 44);
            pnlAccentBar.TabIndex = 0;
            //
            // tblTitleStack
            //
            tblTitleStack.Anchor = AnchorStyles.Left;
            tblTitleStack.AutoSize = true;
            tblTitleStack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblTitleStack.BackColor = Color.White;
            tblTitleStack.ColumnCount = 1;
            tblTitleStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblTitleStack.Controls.Add(lblTitle, 0, 0);
            tblTitleStack.Controls.Add(lblSubTitle, 0, 1);
            tblTitleStack.Location = new Point(18, 0);
            tblTitleStack.Margin = new Padding(0);
            tblTitleStack.Name = "tblTitleStack";
            tblTitleStack.RowCount = 2;
            tblTitleStack.RowStyles.Add(new RowStyle());
            tblTitleStack.RowStyles.Add(new RowStyle());
            tblTitleStack.Size = new Size(320, 52);
            tblTitleStack.TabIndex = 1;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(38, 22, 16);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Margin = new Padding(0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(170, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUÊN MẬT KHẨU";
            //
            // lblSubTitle
            //
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 8.5F);
            lblSubTitle.ForeColor = Color.FromArgb(125, 110, 101);
            lblSubTitle.Location = new Point(0, 32);
            lblSubTitle.Margin = new Padding(0, 2, 0, 0);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(280, 20);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "Nhập email để nhận mã xác nhận";
            //
            // pnlDivider
            //
            pnlDivider.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlDivider.BackColor = Color.FromArgb(234, 229, 221);
            pnlDivider.Location = new Point(0, 66);
            pnlDivider.Margin = new Padding(0, 14, 0, 16);
            pnlDivider.MaximumSize = new Size(0, 2);
            pnlDivider.MinimumSize = new Size(0, 2);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(384, 2);
            pnlDivider.TabIndex = 1;
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(92, 74, 64);
            lblEmail.Location = new Point(0, 84);
            lblEmail.Margin = new Padding(0, 0, 0, 6);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email:";
            //
            // tblEmailRow
            //
            tblEmailRow.AutoSize = true;
            tblEmailRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblEmailRow.BackColor = Color.White;
            tblEmailRow.ColumnCount = 2;
            tblEmailRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblEmailRow.ColumnStyles.Add(new ColumnStyle());
            tblEmailRow.Controls.Add(txtEmail, 0, 0);
            tblEmailRow.Controls.Add(btnSend, 1, 0);
            tblEmailRow.Dock = DockStyle.Fill;
            tblEmailRow.Location = new Point(0, 110);
            tblEmailRow.Margin = new Padding(0, 0, 0, 14);
            tblEmailRow.Name = "tblEmailRow";
            tblEmailRow.RowCount = 1;
            tblEmailRow.RowStyles.Add(new RowStyle());
            tblEmailRow.Size = new Size(384, 42);
            tblEmailRow.TabIndex = 3;
            //
            // txtEmail
            //
            txtEmail.BackColor = Color.FromArgb(250, 248, 245);
            txtEmail.BorderColor = Color.FromArgb(221, 213, 202);
            txtEmail.BorderThickness = 1.2F;
            txtEmail.CardBackColor = Color.FromArgb(250, 248, 245);
            txtEmail.CornerRadius = 10;
            txtEmail.DefaultBorderColor = Color.FromArgb(221, 213, 202);
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.FocusBorderColor = Color.FromArgb(44, 24, 16);
            txtEmail.Font = new Font("Segoe UI", 9.2F);
            txtEmail.Location = new Point(0, 0);
            txtEmail.Margin = new Padding(0, 0, 8, 0);
            txtEmail.MinimumSize = new Size(5, 42);
            txtEmail.Name = "txtEmail";
            txtEmail.Padding = new Padding(11, 8, 11, 8);
            txtEmail.PlaceholderText = "VD: ten@gmail.com";
            txtEmail.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtEmail.Size = new Size(280, 42);
            txtEmail.TabIndex = 0;
            //
            // btnSend
            //
            btnSend.Anchor = AnchorStyles.Right;
            btnSend.BorderColor = Color.Transparent;
            btnSend.Cursor = Cursors.Hand;
            btnSend.DisabledBackColor = Color.FromArgb(221, 213, 202);
            btnSend.DisabledForeColor = Color.FromArgb(130, 117, 107);
            btnSend.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSend.ForeColor = Color.FromArgb(44, 24, 16);
            btnSend.GradientEndColor = Color.Empty;
            btnSend.HoverBackColor = Color.FromArgb(226, 217, 204);
            btnSend.HoverGradientEndColor = Color.Empty;
            btnSend.Location = new Point(288, 0);
            btnSend.Margin = new Padding(0);
            btnSend.Name = "btnSend";
            btnSend.NormalBackColor = Color.FromArgb(239, 234, 226);
            btnSend.PressedBackColor = Color.FromArgb(212, 200, 184);
            btnSend.Size = new Size(96, 42);
            btnSend.TabIndex = 1;
            btnSend.Text = "Gửi mã";
            btnSend.Click += btnSend_Click;
            //
            // lblCode
            //
            lblCode.AutoSize = true;
            lblCode.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCode.ForeColor = Color.FromArgb(92, 74, 64);
            lblCode.Location = new Point(0, 166);
            lblCode.Margin = new Padding(0, 0, 0, 6);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(101, 20);
            lblCode.TabIndex = 4;
            lblCode.Text = "Mã xác nhận:";
            //
            // txtCode
            //
            txtCode.BackColor = Color.FromArgb(250, 248, 245);
            txtCode.BorderColor = Color.FromArgb(221, 213, 202);
            txtCode.BorderThickness = 1.2F;
            txtCode.CardBackColor = Color.FromArgb(250, 248, 245);
            txtCode.CornerRadius = 10;
            txtCode.DefaultBorderColor = Color.FromArgb(221, 213, 202);
            txtCode.Dock = DockStyle.Fill;
            txtCode.FocusBorderColor = Color.FromArgb(44, 24, 16);
            txtCode.Font = new Font("Segoe UI", 9.2F);
            txtCode.Location = new Point(0, 192);
            txtCode.Margin = new Padding(0, 0, 0, 14);
            txtCode.MinimumSize = new Size(5, 42);
            txtCode.Name = "txtCode";
            txtCode.Padding = new Padding(11, 8, 11, 8);
            txtCode.PlaceholderText = "Nhập mã 6 số trong email";
            txtCode.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtCode.Size = new Size(384, 42);
            txtCode.TabIndex = 5;
            //
            // lblNewPassword
            //
            lblNewPassword.AutoSize = true;
            lblNewPassword.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblNewPassword.ForeColor = Color.FromArgb(92, 74, 64);
            lblNewPassword.Location = new Point(0, 248);
            lblNewPassword.Margin = new Padding(0, 0, 0, 6);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.Size = new Size(106, 20);
            lblNewPassword.TabIndex = 6;
            lblNewPassword.Text = "Mật khẩu mới:";
            //
            // txtNewPassword
            //
            txtNewPassword.BackColor = Color.FromArgb(250, 248, 245);
            txtNewPassword.BorderColor = Color.FromArgb(221, 213, 202);
            txtNewPassword.BorderThickness = 1.2F;
            txtNewPassword.CardBackColor = Color.FromArgb(250, 248, 245);
            txtNewPassword.CornerRadius = 10;
            txtNewPassword.DefaultBorderColor = Color.FromArgb(221, 213, 202);
            txtNewPassword.Dock = DockStyle.Fill;
            txtNewPassword.FocusBorderColor = Color.FromArgb(44, 24, 16);
            txtNewPassword.Font = new Font("Segoe UI", 9.2F);
            txtNewPassword.IsPassword = true;
            txtNewPassword.Location = new Point(0, 274);
            txtNewPassword.Margin = new Padding(0, 0, 0, 14);
            txtNewPassword.MinimumSize = new Size(5, 42);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Padding = new Padding(11, 8, 11, 8);
            txtNewPassword.PlaceholderText = "Ít nhất 8 ký tự, có hoa, thường, số, ký tự đặc biệt";
            txtNewPassword.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtNewPassword.Size = new Size(384, 42);
            txtNewPassword.TabIndex = 7;
            //
            // lblConfirmPassword
            //
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblConfirmPassword.ForeColor = Color.FromArgb(92, 74, 64);
            lblConfirmPassword.Location = new Point(0, 330);
            lblConfirmPassword.Margin = new Padding(0, 0, 0, 6);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(148, 20);
            lblConfirmPassword.TabIndex = 8;
            lblConfirmPassword.Text = "Nhập lại mật khẩu:";
            //
            // txtConfirmPassword
            //
            txtConfirmPassword.BackColor = Color.FromArgb(250, 248, 245);
            txtConfirmPassword.BorderColor = Color.FromArgb(221, 213, 202);
            txtConfirmPassword.BorderThickness = 1.2F;
            txtConfirmPassword.CardBackColor = Color.FromArgb(250, 248, 245);
            txtConfirmPassword.CornerRadius = 10;
            txtConfirmPassword.DefaultBorderColor = Color.FromArgb(221, 213, 202);
            txtConfirmPassword.Dock = DockStyle.Fill;
            txtConfirmPassword.FocusBorderColor = Color.FromArgb(44, 24, 16);
            txtConfirmPassword.Font = new Font("Segoe UI", 9.2F);
            txtConfirmPassword.IsPassword = true;
            txtConfirmPassword.Location = new Point(0, 356);
            txtConfirmPassword.Margin = new Padding(0, 0, 0, 22);
            txtConfirmPassword.MinimumSize = new Size(5, 42);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Padding = new Padding(11, 8, 11, 8);
            txtConfirmPassword.PlaceholderText = "Nhập lại mật khẩu mới...";
            txtConfirmPassword.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtConfirmPassword.Size = new Size(384, 42);
            txtConfirmPassword.TabIndex = 9;
            //
            // btnReset
            //
            btnReset.BorderColor = Color.Transparent;
            btnReset.CornerRadius = 21;
            btnReset.Cursor = Cursors.Hand;
            btnReset.DisabledBackColor = Color.FromArgb(221, 213, 202);
            btnReset.DisabledForeColor = Color.FromArgb(130, 117, 107);
            btnReset.Dock = DockStyle.Fill;
            btnReset.Enabled = false;
            btnReset.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnReset.ForeColor = Color.FromArgb(250, 246, 240);
            btnReset.GradientEndColor = Color.FromArgb(68, 39, 27);
            btnReset.HoverBackColor = Color.FromArgb(62, 35, 24);
            btnReset.HoverGradientEndColor = Color.FromArgb(92, 54, 38);
            btnReset.Location = new Point(0, 420);
            btnReset.Margin = new Padding(0);
            btnReset.MinimumSize = new Size(160, 50);
            btnReset.Name = "btnReset";
            btnReset.NormalBackColor = Color.FromArgb(44, 24, 16);
            btnReset.PressedBackColor = Color.FromArgb(28, 15, 10);
            btnReset.Size = new Size(384, 50);
            btnReset.TabIndex = 10;
            btnReset.Text = "ĐỔI MẬT KHẨU";
            btnReset.Click += btnReset_Click;
            //
            // ForgotPasswordForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(239, 236, 230);
            ClientSize = new Size(520, 620);
            Controls.Add(tblRoot);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ForgotPasswordForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quên mật khẩu";
            tblRoot.ResumeLayout(false);
            pnlCard.ResumeLayout(false);
            tblCard.ResumeLayout(false);
            tblCard.PerformLayout();
            tblHeader.ResumeLayout(false);
            tblHeader.PerformLayout();
            tblTitleStack.ResumeLayout(false);
            tblTitleStack.PerformLayout();
            tblEmailRow.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Controls.BufferedTableLayoutPanel tblRoot;
        private Controls.RoundedPanel pnlCard;
        private Controls.BufferedTableLayoutPanel tblCard;
        private Controls.BufferedTableLayoutPanel tblHeader;
        private Controls.RoundedPanel pnlAccentBar;
        private Controls.BufferedTableLayoutPanel tblTitleStack;
        private Label lblTitle;
        private Label lblSubTitle;
        private Panel pnlDivider;
        private Label lblEmail;
        private Controls.BufferedTableLayoutPanel tblEmailRow;
        private Controls.ModernInputBox txtEmail;
        private Controls.RoundedButton btnSend;
        private Label lblCode;
        private Controls.ModernInputBox txtCode;
        private Label lblNewPassword;
        private Controls.ModernInputBox txtNewPassword;
        private Label lblConfirmPassword;
        private Controls.ModernInputBox txtConfirmPassword;
        private Controls.RoundedButton btnReset;
    }
}
