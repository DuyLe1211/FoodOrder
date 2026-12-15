namespace Client.Forms
{
    partial class CustomerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerForm));
            pnlHeader = new Panel();
            tblHeader = new Client.Controls.BufferedTableLayoutPanel();
            tblHeaderTitleStack = new Client.Controls.BufferedTableLayoutPanel();
            lblUserName = new Label();
            lblHeaderSubTitle = new Label();
            picboxMessage = new PictureBox();
            pnlCart = new Client.Controls.RoundedPanel();
            picboxCart = new PictureBox();
            pnlCartBadge = new Client.Controls.RoundedPanel();
            lblCartCount = new Label();
            btnDangXuat = new Client.Controls.RoundedButton();
            pnlHeaderBorder = new Panel();
            pnlBody = new Panel();
            pnlMenuCard = new Client.Controls.RoundedPanel();
            tblMenuCard = new Client.Controls.BufferedTableLayoutPanel();
            tblMenuHeader = new Client.Controls.BufferedTableLayoutPanel();
            pnlMenuAccentBar = new Client.Controls.RoundedPanel();
            lblMenuTitle = new Label();
            pnlMenuDivider = new Panel();
            flpFoodList = new FlowLayoutPanel();
            pnlBodySpacer = new Panel();
            pnlOrder = new Client.Controls.RoundedPanel();
            flpList = new FlowLayoutPanel();
            pnlOrderHeader = new Panel();
            tblOrderHeader = new Client.Controls.BufferedTableLayoutPanel();
            pnlOrderAccentBar = new Client.Controls.RoundedPanel();
            lblOrderList = new Label();
            btnX = new Client.Controls.RoundedButton();
            pnlHeader.SuspendLayout();
            tblHeader.SuspendLayout();
            tblHeaderTitleStack.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picboxMessage).BeginInit();
            pnlCart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picboxCart).BeginInit();
            pnlCartBadge.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlMenuCard.SuspendLayout();
            tblMenuCard.SuspendLayout();
            tblMenuHeader.SuspendLayout();
            pnlOrder.SuspendLayout();
            pnlOrderHeader.SuspendLayout();
            tblOrderHeader.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.AutoSize = true;
            pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlHeader.BackColor = Color.FromArgb(250, 248, 245);
            pnlHeader.Controls.Add(tblHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(22, 12, 22, 12);
            pnlHeader.Size = new Size(1100, 76);
            pnlHeader.TabIndex = 0;
            //
            // tblHeader
            //
            tblHeader.AutoSize = true;
            tblHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblHeader.BackColor = Color.FromArgb(250, 248, 245);
            tblHeader.ColumnCount = 4;
            tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblHeader.ColumnStyles.Add(new ColumnStyle());
            tblHeader.ColumnStyles.Add(new ColumnStyle());
            tblHeader.ColumnStyles.Add(new ColumnStyle());
            tblHeader.Controls.Add(tblHeaderTitleStack, 0, 0);
            tblHeader.Controls.Add(picboxMessage, 1, 0);
            tblHeader.Controls.Add(pnlCart, 2, 0);
            tblHeader.Controls.Add(btnDangXuat, 3, 0);
            tblHeader.Dock = DockStyle.Fill;
            tblHeader.Location = new Point(22, 12);
            tblHeader.Margin = new Padding(0);
            tblHeader.Name = "tblHeader";
            tblHeader.RowCount = 1;
            tblHeader.RowStyles.Add(new RowStyle());
            tblHeader.Size = new Size(1056, 52);
            tblHeader.TabIndex = 0;
            //
            // tblHeaderTitleStack
            //
            tblHeaderTitleStack.Anchor = AnchorStyles.Left;
            tblHeaderTitleStack.AutoSize = true;
            tblHeaderTitleStack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblHeaderTitleStack.BackColor = Color.FromArgb(250, 248, 245);
            tblHeaderTitleStack.ColumnCount = 1;
            tblHeaderTitleStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblHeaderTitleStack.Controls.Add(lblUserName, 0, 0);
            tblHeaderTitleStack.Controls.Add(lblHeaderSubTitle, 0, 1);
            tblHeaderTitleStack.Location = new Point(0, 0);
            tblHeaderTitleStack.Margin = new Padding(0);
            tblHeaderTitleStack.Name = "tblHeaderTitleStack";
            tblHeaderTitleStack.RowCount = 2;
            tblHeaderTitleStack.RowStyles.Add(new RowStyle());
            tblHeaderTitleStack.RowStyles.Add(new RowStyle());
            tblHeaderTitleStack.Size = new Size(300, 52);
            tblHeaderTitleStack.TabIndex = 0;
            //
            // lblUserName
            //
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblUserName.ForeColor = Color.FromArgb(38, 22, 16);
            lblUserName.Location = new Point(0, 0);
            lblUserName.Margin = new Padding(0);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(111, 30);
            lblUserName.TabIndex = 0;
            lblUserName.Text = "TÊN USER";
            //
            // lblHeaderSubTitle
            //
            lblHeaderSubTitle.AutoSize = true;
            lblHeaderSubTitle.Font = new Font("Segoe UI", 8.5F);
            lblHeaderSubTitle.ForeColor = Color.FromArgb(125, 110, 101);
            lblHeaderSubTitle.Location = new Point(0, 32);
            lblHeaderSubTitle.Margin = new Padding(0, 2, 0, 0);
            lblHeaderSubTitle.Name = "lblHeaderSubTitle";
            lblHeaderSubTitle.Size = new Size(300, 20);
            lblHeaderSubTitle.TabIndex = 1;
            lblHeaderSubTitle.Text = "Chọn món yêu thích và thêm vào giỏ hàng";
            //
            // picboxMessage
            //
            picboxMessage.Anchor = AnchorStyles.None;
            picboxMessage.BackColor = Color.FromArgb(250, 248, 245);
            picboxMessage.Image = (Image)resources.GetObject("picboxMessage.Image");
            picboxMessage.Location = new Point(790, 8);
            picboxMessage.Margin = new Padding(0, 0, 14, 0);
            picboxMessage.Name = "picboxMessage";
            picboxMessage.Size = new Size(36, 36);
            picboxMessage.SizeMode = PictureBoxSizeMode.Zoom;
            picboxMessage.TabIndex = 1;
            picboxMessage.TabStop = false;
            //
            // pnlCart
            //
            pnlCart.Anchor = AnchorStyles.Right;
            pnlCart.BackColor = Color.FromArgb(241, 236, 228);
            pnlCart.BorderColor = Color.FromArgb(220, 229, 225);
            pnlCart.BorderThickness = 0F;
            pnlCart.CardBackColor = Color.FromArgb(241, 236, 228);
            pnlCart.Controls.Add(pnlCartBadge);
            pnlCart.Controls.Add(picboxCart);
            pnlCart.CornerRadius = 24;
            pnlCart.Cursor = Cursors.Hand;
            pnlCart.Location = new Point(840, 2);
            pnlCart.Margin = new Padding(0, 0, 12, 0);
            pnlCart.Name = "pnlCart";
            pnlCart.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlCart.Size = new Size(96, 48);
            pnlCart.TabIndex = 2;
            pnlCart.Click += OpenCart_Click;
            //
            // picboxCart
            //
            picboxCart.BackColor = Color.FromArgb(241, 236, 228);
            picboxCart.Cursor = Cursors.Hand;
            picboxCart.Image = (Image)resources.GetObject("picboxCart.Image");
            picboxCart.Location = new Point(14, 8);
            picboxCart.Name = "picboxCart";
            picboxCart.Size = new Size(32, 32);
            picboxCart.SizeMode = PictureBoxSizeMode.Zoom;
            picboxCart.TabIndex = 0;
            picboxCart.TabStop = false;
            //
            // pnlCartBadge
            //
            pnlCartBadge.BackColor = Color.FromArgb(44, 24, 16);
            pnlCartBadge.BorderColor = Color.FromArgb(220, 229, 225);
            pnlCartBadge.BorderThickness = 0F;
            pnlCartBadge.CardBackColor = Color.FromArgb(44, 24, 16);
            pnlCartBadge.Controls.Add(lblCartCount);
            pnlCartBadge.CornerRadius = 12;
            pnlCartBadge.Cursor = Cursors.Hand;
            pnlCartBadge.Location = new Point(52, 12);
            pnlCartBadge.Name = "pnlCartBadge";
            pnlCartBadge.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlCartBadge.Size = new Size(32, 25);
            pnlCartBadge.TabIndex = 1;
            pnlCartBadge.Click += OpenCart_Click;
            //
            // lblCartCount
            //
            lblCartCount.BackColor = Color.Transparent;
            lblCartCount.Cursor = Cursors.Hand;
            lblCartCount.Dock = DockStyle.Fill;
            lblCartCount.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCartCount.ForeColor = Color.FromArgb(250, 246, 240);
            lblCartCount.Location = new Point(0, 0);
            lblCartCount.Margin = new Padding(0);
            lblCartCount.Name = "lblCartCount";
            lblCartCount.Size = new Size(32, 25);
            lblCartCount.TabIndex = 0;
            lblCartCount.Text = "0";
            lblCartCount.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnDangXuat
            //
            btnDangXuat.Anchor = AnchorStyles.Right;
            btnDangXuat.BorderColor = Color.Transparent;
            btnDangXuat.Cursor = Cursors.Hand;
            btnDangXuat.DisabledBackColor = Color.FromArgb(221, 213, 202);
            btnDangXuat.DisabledForeColor = Color.FromArgb(130, 117, 107);
            btnDangXuat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDangXuat.ForeColor = Color.FromArgb(180, 60, 46);
            btnDangXuat.GradientEndColor = Color.Empty;
            btnDangXuat.HoverBackColor = Color.FromArgb(250, 227, 223);
            btnDangXuat.HoverGradientEndColor = Color.Empty;
            btnDangXuat.Location = new Point(948, 3);
            btnDangXuat.Margin = new Padding(0);
            btnDangXuat.MinimumSize = new Size(108, 46);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.NormalBackColor = Color.FromArgb(253, 242, 240);
            btnDangXuat.Padding = new Padding(16, 8, 16, 8);
            btnDangXuat.PillShape = true;
            btnDangXuat.PressedBackColor = Color.FromArgb(244, 208, 202);
            btnDangXuat.Size = new Size(108, 46);
            btnDangXuat.TabIndex = 3;
            btnDangXuat.Text = "Đăng xuất";
            //
            // pnlHeaderBorder
            //
            pnlHeaderBorder.BackColor = Color.FromArgb(224, 217, 207);
            pnlHeaderBorder.Dock = DockStyle.Top;
            pnlHeaderBorder.Location = new Point(0, 76);
            pnlHeaderBorder.Margin = new Padding(0);
            pnlHeaderBorder.Name = "pnlHeaderBorder";
            pnlHeaderBorder.Size = new Size(1100, 2);
            pnlHeaderBorder.TabIndex = 1;
            //
            // pnlBody
            //
            pnlBody.BackColor = Color.FromArgb(239, 236, 230);
            pnlBody.Controls.Add(pnlMenuCard);
            pnlBody.Controls.Add(pnlBodySpacer);
            pnlBody.Controls.Add(pnlOrder);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 78);
            pnlBody.Margin = new Padding(0);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(22, 16, 22, 16);
            pnlBody.Size = new Size(1100, 682);
            pnlBody.TabIndex = 2;
            //
            // pnlMenuCard
            //
            pnlMenuCard.BackColor = Color.White;
            pnlMenuCard.BorderColor = Color.FromArgb(228, 221, 211);
            pnlMenuCard.Controls.Add(tblMenuCard);
            pnlMenuCard.CornerRadius = 16;
            pnlMenuCard.Dock = DockStyle.Fill;
            pnlMenuCard.Location = new Point(22, 16);
            pnlMenuCard.Margin = new Padding(0);
            pnlMenuCard.Name = "pnlMenuCard";
            pnlMenuCard.Padding = new Padding(20, 18, 20, 18);
            pnlMenuCard.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlMenuCard.Size = new Size(1056, 416);
            pnlMenuCard.TabIndex = 0;
            //
            // tblMenuCard
            //
            tblMenuCard.BackColor = Color.White;
            tblMenuCard.ColumnCount = 1;
            tblMenuCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblMenuCard.Controls.Add(tblMenuHeader, 0, 0);
            tblMenuCard.Controls.Add(pnlMenuDivider, 0, 1);
            tblMenuCard.Controls.Add(flpFoodList, 0, 2);
            tblMenuCard.Dock = DockStyle.Fill;
            tblMenuCard.Location = new Point(20, 18);
            tblMenuCard.Margin = new Padding(0);
            tblMenuCard.Name = "tblMenuCard";
            tblMenuCard.RowCount = 3;
            tblMenuCard.RowStyles.Add(new RowStyle());
            tblMenuCard.RowStyles.Add(new RowStyle());
            tblMenuCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMenuCard.Size = new Size(1016, 380);
            tblMenuCard.TabIndex = 0;
            //
            // tblMenuHeader
            //
            tblMenuHeader.AutoSize = true;
            tblMenuHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblMenuHeader.BackColor = Color.White;
            tblMenuHeader.ColumnCount = 2;
            tblMenuHeader.ColumnStyles.Add(new ColumnStyle());
            tblMenuHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblMenuHeader.Controls.Add(pnlMenuAccentBar, 0, 0);
            tblMenuHeader.Controls.Add(lblMenuTitle, 1, 0);
            tblMenuHeader.Dock = DockStyle.Fill;
            tblMenuHeader.Location = new Point(0, 0);
            tblMenuHeader.Margin = new Padding(0);
            tblMenuHeader.Name = "tblMenuHeader";
            tblMenuHeader.RowCount = 1;
            tblMenuHeader.RowStyles.Add(new RowStyle());
            tblMenuHeader.Size = new Size(1016, 28);
            tblMenuHeader.TabIndex = 0;
            //
            // pnlMenuAccentBar
            //
            pnlMenuAccentBar.Anchor = AnchorStyles.Left;
            pnlMenuAccentBar.BackColor = Color.FromArgb(44, 24, 16);
            pnlMenuAccentBar.BorderColor = Color.FromArgb(220, 229, 225);
            pnlMenuAccentBar.BorderThickness = 0F;
            pnlMenuAccentBar.CardBackColor = Color.FromArgb(44, 24, 16);
            pnlMenuAccentBar.CornerRadius = 3;
            pnlMenuAccentBar.Location = new Point(0, 0);
            pnlMenuAccentBar.Margin = new Padding(0, 0, 11, 0);
            pnlMenuAccentBar.Name = "pnlMenuAccentBar";
            pnlMenuAccentBar.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlMenuAccentBar.Size = new Size(6, 28);
            pnlMenuAccentBar.TabIndex = 0;
            //
            // lblMenuTitle
            //
            lblMenuTitle.Anchor = AnchorStyles.Left;
            lblMenuTitle.AutoSize = true;
            lblMenuTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMenuTitle.ForeColor = Color.FromArgb(38, 22, 16);
            lblMenuTitle.Location = new Point(17, 2);
            lblMenuTitle.Margin = new Padding(0);
            lblMenuTitle.Name = "lblMenuTitle";
            lblMenuTitle.Size = new Size(175, 23);
            lblMenuTitle.TabIndex = 1;
            lblMenuTitle.Text = "THỰC ĐƠN HÔM NAY";
            //
            // pnlMenuDivider
            //
            pnlMenuDivider.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlMenuDivider.BackColor = Color.FromArgb(234, 229, 221);
            pnlMenuDivider.Location = new Point(0, 40);
            pnlMenuDivider.Margin = new Padding(0, 12, 0, 12);
            pnlMenuDivider.MaximumSize = new Size(0, 2);
            pnlMenuDivider.MinimumSize = new Size(0, 2);
            pnlMenuDivider.Name = "pnlMenuDivider";
            pnlMenuDivider.Size = new Size(1016, 2);
            pnlMenuDivider.TabIndex = 1;
            //
            // flpFoodList
            //
            flpFoodList.AutoScroll = true;
            flpFoodList.BackColor = Color.White;
            flpFoodList.Dock = DockStyle.Fill;
            flpFoodList.Location = new Point(0, 54);
            flpFoodList.Margin = new Padding(0);
            flpFoodList.Name = "flpFoodList";
            flpFoodList.Size = new Size(1016, 326);
            flpFoodList.TabIndex = 2;
            //
            // pnlBodySpacer
            //
            pnlBodySpacer.BackColor = Color.FromArgb(239, 236, 230);
            pnlBodySpacer.Dock = DockStyle.Bottom;
            pnlBodySpacer.Location = new Point(22, 432);
            pnlBodySpacer.Margin = new Padding(0);
            pnlBodySpacer.Name = "pnlBodySpacer";
            pnlBodySpacer.Size = new Size(1056, 14);
            pnlBodySpacer.TabIndex = 1;
            //
            // pnlOrder
            // Lưu ý: BtnX_Click thu gọn bằng pnlOrder.Height = pnlOrderHeader.Height.
            // Vì vậy pnlOrderHeader (và tblOrderHeader) để nền Transparent: khi thu gọn,
            // header phủ cả card nhưng viền bo góc của pnlOrder vẫn hiện xuyên qua.
            //
            pnlOrder.BackColor = Color.White;
            pnlOrder.BorderColor = Color.FromArgb(228, 221, 211);
            pnlOrder.Controls.Add(flpList);
            pnlOrder.Controls.Add(pnlOrderHeader);
            pnlOrder.CornerRadius = 16;
            pnlOrder.Dock = DockStyle.Bottom;
            pnlOrder.Location = new Point(22, 446);
            pnlOrder.Margin = new Padding(0);
            pnlOrder.Name = "pnlOrder";
            pnlOrder.Padding = new Padding(20, 2, 20, 14);
            pnlOrder.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlOrder.Size = new Size(1056, 220);
            pnlOrder.TabIndex = 2;
            //
            // flpList
            //
            flpList.AutoScroll = true;
            flpList.BackColor = Color.White;
            flpList.Dock = DockStyle.Fill;
            flpList.Location = new Point(20, 56);
            flpList.Margin = new Padding(0);
            flpList.Name = "flpList";
            flpList.Size = new Size(1016, 150);
            flpList.TabIndex = 1;
            //
            // pnlOrderHeader
            //
            pnlOrderHeader.BackColor = Color.Transparent;
            pnlOrderHeader.Controls.Add(tblOrderHeader);
            pnlOrderHeader.Dock = DockStyle.Top;
            pnlOrderHeader.Location = new Point(20, 2);
            pnlOrderHeader.Margin = new Padding(0);
            pnlOrderHeader.Name = "pnlOrderHeader";
            pnlOrderHeader.Size = new Size(1016, 54);
            pnlOrderHeader.TabIndex = 0;
            //
            // tblOrderHeader
            //
            tblOrderHeader.BackColor = Color.Transparent;
            tblOrderHeader.ColumnCount = 3;
            tblOrderHeader.ColumnStyles.Add(new ColumnStyle());
            tblOrderHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblOrderHeader.ColumnStyles.Add(new ColumnStyle());
            tblOrderHeader.Controls.Add(pnlOrderAccentBar, 0, 0);
            tblOrderHeader.Controls.Add(lblOrderList, 1, 0);
            tblOrderHeader.Controls.Add(btnX, 2, 0);
            tblOrderHeader.Dock = DockStyle.Fill;
            tblOrderHeader.Location = new Point(0, 0);
            tblOrderHeader.Margin = new Padding(0);
            tblOrderHeader.Name = "tblOrderHeader";
            tblOrderHeader.RowCount = 1;
            tblOrderHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblOrderHeader.Size = new Size(1016, 54);
            tblOrderHeader.TabIndex = 0;
            //
            // pnlOrderAccentBar
            //
            pnlOrderAccentBar.Anchor = AnchorStyles.Left;
            pnlOrderAccentBar.BackColor = Color.FromArgb(140, 90, 60);
            pnlOrderAccentBar.BorderColor = Color.FromArgb(220, 229, 225);
            pnlOrderAccentBar.BorderThickness = 0F;
            pnlOrderAccentBar.CardBackColor = Color.FromArgb(140, 90, 60);
            pnlOrderAccentBar.CornerRadius = 3;
            pnlOrderAccentBar.Location = new Point(0, 13);
            pnlOrderAccentBar.Margin = new Padding(0, 0, 11, 0);
            pnlOrderAccentBar.Name = "pnlOrderAccentBar";
            pnlOrderAccentBar.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlOrderAccentBar.Size = new Size(6, 28);
            pnlOrderAccentBar.TabIndex = 0;
            //
            // lblOrderList
            //
            lblOrderList.Anchor = AnchorStyles.Left;
            lblOrderList.AutoSize = true;
            lblOrderList.BackColor = Color.Transparent;
            lblOrderList.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOrderList.ForeColor = Color.FromArgb(38, 22, 16);
            lblOrderList.Location = new Point(17, 15);
            lblOrderList.Margin = new Padding(0);
            lblOrderList.Name = "lblOrderList";
            lblOrderList.Size = new Size(201, 23);
            lblOrderList.TabIndex = 1;
            lblOrderList.Text = "DANH SÁCH ĐƠN HÀNG";
            //
            // btnX
            //
            btnX.Anchor = AnchorStyles.Right;
            btnX.BorderColor = Color.Transparent;
            btnX.CornerRadius = 9;
            btnX.Cursor = Cursors.Hand;
            btnX.DisabledBackColor = Color.FromArgb(221, 213, 202);
            btnX.DisabledForeColor = Color.FromArgb(130, 117, 107);
            btnX.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnX.ForeColor = Color.FromArgb(44, 24, 16);
            btnX.GradientEndColor = Color.Empty;
            btnX.HoverBackColor = Color.FromArgb(226, 217, 204);
            btnX.HoverGradientEndColor = Color.Empty;
            btnX.Location = new Point(980, 11);
            btnX.Margin = new Padding(0);
            btnX.Name = "btnX";
            btnX.NormalBackColor = Color.FromArgb(239, 234, 226);
            btnX.PressedBackColor = Color.FromArgb(212, 200, 184);
            btnX.Size = new Size(36, 32);
            btnX.TabIndex = 2;
            btnX.Text = "X";
            //
            // CustomerForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(239, 236, 230);
            ClientSize = new Size(1100, 760);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeaderBorder);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(760, 600);
            Name = "CustomerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thực đơn";
            Resize += CustomerForm_Resize;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tblHeader.ResumeLayout(false);
            tblHeader.PerformLayout();
            tblHeaderTitleStack.ResumeLayout(false);
            tblHeaderTitleStack.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picboxMessage).EndInit();
            pnlCart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picboxCart).EndInit();
            pnlCartBadge.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlMenuCard.ResumeLayout(false);
            tblMenuCard.ResumeLayout(false);
            tblMenuCard.PerformLayout();
            tblMenuHeader.ResumeLayout(false);
            tblMenuHeader.PerformLayout();
            pnlOrder.ResumeLayout(false);
            pnlOrderHeader.ResumeLayout(false);
            tblOrderHeader.ResumeLayout(false);
            tblOrderHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Controls.BufferedTableLayoutPanel tblHeader;
        private Controls.BufferedTableLayoutPanel tblHeaderTitleStack;
        private Label lblUserName;
        private Label lblHeaderSubTitle;
        private PictureBox picboxMessage;
        private Controls.RoundedPanel pnlCart;
        private PictureBox picboxCart;
        private Controls.RoundedPanel pnlCartBadge;
        private Label lblCartCount;
        private Controls.RoundedButton btnDangXuat;
        private Panel pnlHeaderBorder;
        private Panel pnlBody;
        private Controls.RoundedPanel pnlMenuCard;
        private Controls.BufferedTableLayoutPanel tblMenuCard;
        private Controls.BufferedTableLayoutPanel tblMenuHeader;
        private Controls.RoundedPanel pnlMenuAccentBar;
        private Label lblMenuTitle;
        private Panel pnlMenuDivider;
        private FlowLayoutPanel flpFoodList;
        private Panel pnlBodySpacer;
        private Controls.RoundedPanel pnlOrder;
        private FlowLayoutPanel flpList;
        private Panel pnlOrderHeader;
        private Controls.BufferedTableLayoutPanel tblOrderHeader;
        private Controls.RoundedPanel pnlOrderAccentBar;
        private Label lblOrderList;
        private Controls.RoundedButton btnX;
    }
}
