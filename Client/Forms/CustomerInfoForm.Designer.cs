using Client.Controls;

namespace Client.Forms
{
    partial class CustomerInfoForm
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
            pnlHeader = new Panel();
            tblHeader = new BufferedTableLayoutPanel();
            btnBack = new RoundedButton();
            tblHeaderTitleStack = new BufferedTableLayoutPanel();
            lblHeaderTitle = new Label();
            lblHeaderSubTitle = new Label();
            pnlHeaderBadge = new RoundedPanel();
            lblHeaderCountBadge = new Label();
            pnlHeaderBorder = new Panel();
            pnlBody = new Panel();
            tblMainContent = new BufferedTableLayoutPanel();
            pnlLeftScroll = new Panel();
            pnlOrdersCard = new RoundedPanel();
            tblOrdersCard = new BufferedTableLayoutPanel();
            tblOrdersHeader = new BufferedTableLayoutPanel();
            pnlOrdersAccentBar = new RoundedPanel();
            lblOrderListTitle = new Label();
            btnRefreshOrders = new RoundedButton();
            pnlOrdersDivider = new Panel();
            tblOrders = new BufferedTableLayoutPanel();
            pnlRightColumn = new Panel();
            pnlProfileScroll = new Panel();
            pnlProfileCard = new RoundedPanel();
            tblProfileCard = new BufferedTableLayoutPanel();
            tblProfileHeader = new BufferedTableLayoutPanel();
            pnlProfileAccentBar = new RoundedPanel();
            lblProfileTitle = new Label();
            pnlProfileDivider = new Panel();
            tblProfileBanner = new BufferedTableLayoutPanel();
            picAvatar = new RoundedPictureBox();
            tblProfileBannerText = new BufferedTableLayoutPanel();
            lblProfileName = new Label();
            pnlRoleBadge = new RoundedPanel();
            lblRoleBadge = new Label();
            tblProfileFields = new BufferedTableLayoutPanel();
            lblFullNameTitle = new Label();
            lblPhoneTitle = new Label();
            txtFullName = new ModernInputBox();
            txtPhone = new ModernInputBox();
            lblEmailTitle = new Label();
            txtEmail = new ModernInputBox();
            lblUserIdTitle = new Label();
            txtUserId = new ModernInputBox();
            pnlRightSpacer = new Panel();
            pnlSummaryCard = new RoundedPanel();
            tblSummaryCard = new BufferedTableLayoutPanel();
            tblSummaryHeader = new BufferedTableLayoutPanel();
            pnlSummaryAccentBar = new RoundedPanel();
            lblSummaryTitle = new Label();
            pnlCustomerTip = new RoundedPanel();
            lblCustomerTip = new Label();
            tblSummaryBreakdown = new BufferedTableLayoutPanel();
            lblTotalOrdersTitle = new Label();
            lblTotalOrdersValue = new Label();
            lblCompletedOrdersTitle = new Label();
            lblCompletedOrdersValue = new Label();
            lblProcessingOrdersTitle = new Label();
            lblProcessingOrdersValue = new Label();
            pnlSummaryDivider = new Panel();
            lblTotalSpentTitle = new Label();
            lblTotalSpentValue = new Label();
            btnCloseBottom = new RoundedButton();
            pnlHeader.SuspendLayout();
            tblHeader.SuspendLayout();
            tblHeaderTitleStack.SuspendLayout();
            pnlHeaderBadge.SuspendLayout();
            pnlBody.SuspendLayout();
            tblMainContent.SuspendLayout();
            pnlLeftScroll.SuspendLayout();
            pnlOrdersCard.SuspendLayout();
            tblOrdersCard.SuspendLayout();
            tblOrdersHeader.SuspendLayout();
            pnlRightColumn.SuspendLayout();
            pnlProfileScroll.SuspendLayout();
            pnlProfileCard.SuspendLayout();
            tblProfileCard.SuspendLayout();
            tblProfileHeader.SuspendLayout();
            tblProfileBanner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            tblProfileBannerText.SuspendLayout();
            pnlRoleBadge.SuspendLayout();
            tblProfileFields.SuspendLayout();
            pnlSummaryCard.SuspendLayout();
            tblSummaryCard.SuspendLayout();
            tblSummaryHeader.SuspendLayout();
            pnlCustomerTip.SuspendLayout();
            tblSummaryBreakdown.SuspendLayout();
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
            pnlHeader.Padding = new Padding(34, 20, 34, 20);
            pnlHeader.Size = new Size(1531, 110);
            pnlHeader.TabIndex = 0;
            // 
            // tblHeader
            // 
            tblHeader.AutoSize = true;
            tblHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblHeader.BackColor = Color.FromArgb(250, 248, 245);
            tblHeader.ColumnCount = 3;
            tblHeader.ColumnStyles.Add(new ColumnStyle());
            tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblHeader.ColumnStyles.Add(new ColumnStyle());
            tblHeader.Controls.Add(btnBack, 0, 0);
            tblHeader.Controls.Add(tblHeaderTitleStack, 1, 0);
            tblHeader.Controls.Add(pnlHeaderBadge, 2, 0);
            tblHeader.Dock = DockStyle.Fill;
            tblHeader.Location = new Point(34, 20);
            tblHeader.Margin = new Padding(0);
            tblHeader.Name = "tblHeader";
            tblHeader.RowCount = 1;
            tblHeader.RowStyles.Add(new RowStyle());
            tblHeader.Size = new Size(1463, 70);
            tblHeader.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Left;
            btnBack.BorderColor = Color.Transparent;
            btnBack.Cursor = Cursors.Hand;
            btnBack.DisabledBackColor = Color.FromArgb(221, 213, 202);
            btnBack.DisabledForeColor = Color.FromArgb(130, 117, 107);
            btnBack.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(44, 24, 16);
            btnBack.GradientEndColor = Color.Empty;
            btnBack.HoverBackColor = Color.FromArgb(230, 222, 211);
            btnBack.HoverGradientEndColor = Color.Empty;
            btnBack.Location = new Point(0, 0);
            btnBack.Margin = new Padding(0, 0, 23, 0);
            btnBack.MinimumSize = new Size(166, 70);
            btnBack.Name = "btnBack";
            btnBack.NormalBackColor = Color.FromArgb(241, 236, 228);
            btnBack.Padding = new Padding(21, 12, 21, 12);
            btnBack.PillShape = true;
            btnBack.PressedBackColor = Color.FromArgb(218, 208, 194);
            btnBack.Size = new Size(166, 70);
            btnBack.TabIndex = 0;
            btnBack.Text = "← Quay lại";
            btnBack.Click += btnBack_Click;
            // 
            // tblHeaderTitleStack
            // 
            tblHeaderTitleStack.Anchor = AnchorStyles.Left;
            tblHeaderTitleStack.AutoSize = true;
            tblHeaderTitleStack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblHeaderTitleStack.BackColor = Color.FromArgb(250, 248, 245);
            tblHeaderTitleStack.ColumnCount = 1;
            tblHeaderTitleStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblHeaderTitleStack.Controls.Add(lblHeaderTitle, 0, 0);
            tblHeaderTitleStack.Controls.Add(lblHeaderSubTitle, 0, 1);
            tblHeaderTitleStack.Location = new Point(189, 4);
            tblHeaderTitleStack.Margin = new Padding(0);
            tblHeaderTitleStack.Name = "tblHeaderTitleStack";
            tblHeaderTitleStack.RowCount = 2;
            tblHeaderTitleStack.RowStyles.Add(new RowStyle());
            tblHeaderTitleStack.RowStyles.Add(new RowStyle());
            tblHeaderTitleStack.Size = new Size(342, 62);
            tblHeaderTitleStack.TabIndex = 1;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(38, 22, 16);
            lblHeaderTitle.Location = new Point(0, 0);
            lblHeaderTitle.Margin = new Padding(0);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(342, 36);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "THÔNG TIN KHÁCH HÀNG";
            // 
            // lblHeaderSubTitle
            // 
            lblHeaderSubTitle.AutoSize = true;
            lblHeaderSubTitle.Font = new Font("Segoe UI", 8.5F);
            lblHeaderSubTitle.ForeColor = Color.FromArgb(125, 110, 101);
            lblHeaderSubTitle.Location = new Point(0, 39);
            lblHeaderSubTitle.Margin = new Padding(0, 3, 0, 0);
            lblHeaderSubTitle.Name = "lblHeaderSubTitle";
            lblHeaderSubTitle.Size = new Size(316, 23);
            lblHeaderSubTitle.TabIndex = 1;
            lblHeaderSubTitle.Text = "Xem hồ sơ tài khoản và lịch sử đặt hàng";
            // 
            // pnlHeaderBadge
            // 
            pnlHeaderBadge.Anchor = AnchorStyles.Right;
            pnlHeaderBadge.AutoSize = true;
            pnlHeaderBadge.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlHeaderBadge.BackColor = Color.FromArgb(239, 234, 226);
            pnlHeaderBadge.BorderColor = Color.FromArgb(220, 229, 225);
            pnlHeaderBadge.BorderThickness = 0F;
            pnlHeaderBadge.CardBackColor = Color.FromArgb(239, 234, 226);
            pnlHeaderBadge.Controls.Add(lblHeaderCountBadge);
            pnlHeaderBadge.Location = new Point(1363, 12);
            pnlHeaderBadge.Margin = new Padding(0);
            pnlHeaderBadge.Name = "pnlHeaderBadge";
            pnlHeaderBadge.Padding = new Padding(20, 10, 20, 10);
            pnlHeaderBadge.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlHeaderBadge.Size = new Size(100, 45);
            pnlHeaderBadge.TabIndex = 2;
            // 
            // lblHeaderCountBadge
            // 
            lblHeaderCountBadge.AutoSize = true;
            lblHeaderCountBadge.BackColor = Color.FromArgb(239, 234, 226);
            lblHeaderCountBadge.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            lblHeaderCountBadge.ForeColor = Color.FromArgb(44, 24, 16);
            lblHeaderCountBadge.Location = new Point(20, 10);
            lblHeaderCountBadge.Margin = new Padding(0);
            lblHeaderCountBadge.Name = "lblHeaderCountBadge";
            lblHeaderCountBadge.Size = new Size(60, 25);
            lblHeaderCountBadge.TabIndex = 0;
            lblHeaderCountBadge.Text = "0 đơn";
            // 
            // pnlHeaderBorder
            // 
            pnlHeaderBorder.BackColor = Color.FromArgb(224, 217, 207);
            pnlHeaderBorder.Dock = DockStyle.Top;
            pnlHeaderBorder.Location = new Point(0, 110);
            pnlHeaderBorder.Margin = new Padding(0);
            pnlHeaderBorder.Name = "pnlHeaderBorder";
            pnlHeaderBorder.Size = new Size(1531, 3);
            pnlHeaderBorder.TabIndex = 1;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(239, 236, 230);
            pnlBody.Controls.Add(tblMainContent);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 113);
            pnlBody.Margin = new Padding(0);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(34, 27, 34, 27);
            pnlBody.Size = new Size(1531, 1054);
            pnlBody.TabIndex = 2;
            // 
            // tblMainContent
            // 
            tblMainContent.BackColor = Color.FromArgb(239, 236, 230);
            tblMainContent.ColumnCount = 2;
            tblMainContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblMainContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblMainContent.Controls.Add(pnlLeftScroll, 0, 0);
            tblMainContent.Controls.Add(pnlRightColumn, 1, 0);
            tblMainContent.Dock = DockStyle.Fill;
            tblMainContent.Location = new Point(34, 27);
            tblMainContent.Margin = new Padding(0);
            tblMainContent.Name = "tblMainContent";
            tblMainContent.RowCount = 1;
            tblMainContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMainContent.Size = new Size(1463, 1000);
            tblMainContent.TabIndex = 0;
            // 
            // pnlLeftScroll
            // 
            pnlLeftScroll.AutoScroll = true;
            pnlLeftScroll.BackColor = Color.FromArgb(239, 236, 230);
            pnlLeftScroll.Controls.Add(pnlOrdersCard);
            pnlLeftScroll.Dock = DockStyle.Fill;
            pnlLeftScroll.Location = new Point(0, 0);
            pnlLeftScroll.Margin = new Padding(0, 0, 16, 0);
            pnlLeftScroll.Name = "pnlLeftScroll";
            pnlLeftScroll.Padding = new Padding(0, 0, 3, 10);
            pnlLeftScroll.Size = new Size(861, 1000);
            pnlLeftScroll.TabIndex = 0;
            // 
            // pnlOrdersCard
            // 
            pnlOrdersCard.AutoSize = true;
            pnlOrdersCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlOrdersCard.BackColor = Color.White;
            pnlOrdersCard.BorderColor = Color.FromArgb(228, 221, 211);
            pnlOrdersCard.Controls.Add(tblOrdersCard);
            pnlOrdersCard.CornerRadius = 16;
            pnlOrdersCard.Dock = DockStyle.Top;
            pnlOrdersCard.Location = new Point(0, 0);
            pnlOrdersCard.Margin = new Padding(0);
            pnlOrdersCard.Name = "pnlOrdersCard";
            pnlOrdersCard.Padding = new Padding(30, 30, 30, 33);
            pnlOrdersCard.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlOrdersCard.Size = new Size(858, 169);
            pnlOrdersCard.TabIndex = 0;
            // 
            // tblOrdersCard
            // 
            tblOrdersCard.AutoSize = true;
            tblOrdersCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblOrdersCard.BackColor = Color.White;
            tblOrdersCard.ColumnCount = 1;
            tblOrdersCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblOrdersCard.Controls.Add(tblOrdersHeader, 0, 0);
            tblOrdersCard.Controls.Add(pnlOrdersDivider, 0, 1);
            tblOrdersCard.Controls.Add(tblOrders, 0, 2);
            tblOrdersCard.Dock = DockStyle.Top;
            tblOrdersCard.Location = new Point(30, 30);
            tblOrdersCard.Margin = new Padding(0);
            tblOrdersCard.Name = "tblOrdersCard";
            tblOrdersCard.RowCount = 3;
            tblOrdersCard.RowStyles.Add(new RowStyle());
            tblOrdersCard.RowStyles.Add(new RowStyle());
            tblOrdersCard.RowStyles.Add(new RowStyle());
            tblOrdersCard.Size = new Size(798, 106);
            tblOrdersCard.TabIndex = 0;
            // 
            // tblOrdersHeader
            // 
            tblOrdersHeader.AutoSize = true;
            tblOrdersHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblOrdersHeader.BackColor = Color.White;
            tblOrdersHeader.ColumnCount = 3;
            tblOrdersHeader.ColumnStyles.Add(new ColumnStyle());
            tblOrdersHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblOrdersHeader.ColumnStyles.Add(new ColumnStyle());
            tblOrdersHeader.Controls.Add(pnlOrdersAccentBar, 0, 0);
            tblOrdersHeader.Controls.Add(lblOrderListTitle, 1, 0);
            tblOrdersHeader.Controls.Add(btnRefreshOrders, 2, 0);
            tblOrdersHeader.Dock = DockStyle.Fill;
            tblOrdersHeader.Location = new Point(0, 0);
            tblOrdersHeader.Margin = new Padding(0);
            tblOrdersHeader.Name = "tblOrdersHeader";
            tblOrdersHeader.RowCount = 1;
            tblOrdersHeader.RowStyles.Add(new RowStyle());
            tblOrdersHeader.Size = new Size(798, 60);
            tblOrdersHeader.TabIndex = 0;
            // 
            // pnlOrdersAccentBar
            // 
            pnlOrdersAccentBar.Anchor = AnchorStyles.Left;
            pnlOrdersAccentBar.BackColor = Color.FromArgb(44, 24, 16);
            pnlOrdersAccentBar.BorderColor = Color.FromArgb(220, 229, 225);
            pnlOrdersAccentBar.BorderThickness = 0F;
            pnlOrdersAccentBar.CardBackColor = Color.FromArgb(44, 24, 16);
            pnlOrdersAccentBar.CornerRadius = 3;
            pnlOrdersAccentBar.Location = new Point(0, 8);
            pnlOrdersAccentBar.Margin = new Padding(0, 0, 16, 0);
            pnlOrdersAccentBar.Name = "pnlOrdersAccentBar";
            pnlOrdersAccentBar.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlOrdersAccentBar.Size = new Size(9, 43);
            pnlOrdersAccentBar.TabIndex = 0;
            // 
            // lblOrderListTitle
            // 
            lblOrderListTitle.Anchor = AnchorStyles.Left;
            lblOrderListTitle.AutoSize = true;
            lblOrderListTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOrderListTitle.ForeColor = Color.FromArgb(38, 22, 16);
            lblOrderListTitle.Location = new Point(25, 16);
            lblOrderListTitle.Margin = new Padding(0);
            lblOrderListTitle.Name = "lblOrderListTitle";
            lblOrderListTitle.Size = new Size(232, 28);
            lblOrderListTitle.TabIndex = 1;
            lblOrderListTitle.Text = "LỊCH SỬ ĐẶT HÀNG (0)";
            // 
            // btnRefreshOrders
            // 
            btnRefreshOrders.Anchor = AnchorStyles.Right;
            btnRefreshOrders.BorderColor = Color.Transparent;
            btnRefreshOrders.CornerRadius = 9;
            btnRefreshOrders.Cursor = Cursors.Hand;
            btnRefreshOrders.DisabledBackColor = Color.FromArgb(221, 213, 202);
            btnRefreshOrders.DisabledForeColor = Color.FromArgb(130, 117, 107);
            btnRefreshOrders.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnRefreshOrders.ForeColor = Color.FromArgb(74, 44, 29);
            btnRefreshOrders.GradientEndColor = Color.Empty;
            btnRefreshOrders.HoverBackColor = Color.FromArgb(239, 230, 218);
            btnRefreshOrders.HoverGradientEndColor = Color.Empty;
            btnRefreshOrders.Location = new Point(644, 0);
            btnRefreshOrders.Margin = new Padding(0);
            btnRefreshOrders.MinimumSize = new Size(154, 60);
            btnRefreshOrders.Name = "btnRefreshOrders";
            btnRefreshOrders.NormalBackColor = Color.FromArgb(247, 243, 236);
            btnRefreshOrders.Padding = new Padding(17, 10, 17, 10);
            btnRefreshOrders.PressedBackColor = Color.FromArgb(226, 211, 192);
            btnRefreshOrders.Size = new Size(154, 60);
            btnRefreshOrders.TabIndex = 2;
            btnRefreshOrders.Text = "↻ Làm mới";
            btnRefreshOrders.Click += btnRefreshOrders_Click;
            // 
            // pnlOrdersDivider
            // 
            pnlOrdersDivider.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlOrdersDivider.BackColor = Color.FromArgb(234, 229, 221);
            pnlOrdersDivider.Location = new Point(0, 80);
            pnlOrdersDivider.Margin = new Padding(0, 20, 0, 23);
            pnlOrdersDivider.MaximumSize = new Size(0, 3);
            pnlOrdersDivider.MinimumSize = new Size(0, 3);
            pnlOrdersDivider.Name = "pnlOrdersDivider";
            pnlOrdersDivider.Size = new Size(798, 3);
            pnlOrdersDivider.TabIndex = 1;
            // 
            // tblOrders
            // 
            tblOrders.AutoSize = true;
            tblOrders.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblOrders.BackColor = Color.White;
            tblOrders.ColumnCount = 1;
            tblOrders.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblOrders.Dock = DockStyle.Fill;
            tblOrders.Location = new Point(0, 106);
            tblOrders.Margin = new Padding(0);
            tblOrders.Name = "tblOrders";
            tblOrders.RowCount = 1;
            tblOrders.RowStyles.Add(new RowStyle());
            tblOrders.Size = new Size(798, 1);
            tblOrders.TabIndex = 2;
            // 
            // pnlRightColumn
            // 
            pnlRightColumn.BackColor = Color.FromArgb(239, 236, 230);
            pnlRightColumn.Controls.Add(pnlProfileScroll);
            pnlRightColumn.Controls.Add(pnlRightSpacer);
            pnlRightColumn.Controls.Add(pnlSummaryCard);
            pnlRightColumn.Dock = DockStyle.Fill;
            pnlRightColumn.Location = new Point(893, 0);
            pnlRightColumn.Margin = new Padding(16, 0, 0, 0);
            pnlRightColumn.Name = "pnlRightColumn";
            pnlRightColumn.Size = new Size(570, 1000);
            pnlRightColumn.TabIndex = 1;
            // 
            // pnlProfileScroll
            // 
            pnlProfileScroll.AutoScroll = true;
            pnlProfileScroll.BackColor = Color.FromArgb(239, 236, 230);
            pnlProfileScroll.Controls.Add(pnlProfileCard);
            pnlProfileScroll.Dock = DockStyle.Fill;
            pnlProfileScroll.Location = new Point(0, 0);
            pnlProfileScroll.Margin = new Padding(0);
            pnlProfileScroll.Name = "pnlProfileScroll";
            pnlProfileScroll.Size = new Size(570, 570);
            pnlProfileScroll.TabIndex = 0;
            // 
            // pnlProfileCard
            // 
            pnlProfileCard.AutoSize = true;
            pnlProfileCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlProfileCard.BackColor = Color.White;
            pnlProfileCard.BorderColor = Color.FromArgb(228, 221, 211);
            pnlProfileCard.Controls.Add(tblProfileCard);
            pnlProfileCard.CornerRadius = 16;
            pnlProfileCard.Dock = DockStyle.Top;
            pnlProfileCard.Location = new Point(0, 0);
            pnlProfileCard.Margin = new Padding(0);
            pnlProfileCard.Name = "pnlProfileCard";
            pnlProfileCard.Padding = new Padding(26, 25, 26, 25);
            pnlProfileCard.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlProfileCard.Size = new Size(570, 529);
            pnlProfileCard.TabIndex = 0;
            // 
            // tblProfileCard
            // 
            tblProfileCard.AutoSize = true;
            tblProfileCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblProfileCard.BackColor = Color.White;
            tblProfileCard.ColumnCount = 1;
            tblProfileCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblProfileCard.Controls.Add(tblProfileHeader, 0, 0);
            tblProfileCard.Controls.Add(pnlProfileDivider, 0, 1);
            tblProfileCard.Controls.Add(tblProfileBanner, 0, 2);
            tblProfileCard.Controls.Add(tblProfileFields, 0, 3);
            tblProfileCard.Dock = DockStyle.Top;
            tblProfileCard.Location = new Point(26, 25);
            tblProfileCard.Margin = new Padding(0);
            tblProfileCard.Name = "tblProfileCard";
            tblProfileCard.RowCount = 4;
            tblProfileCard.RowStyles.Add(new RowStyle());
            tblProfileCard.RowStyles.Add(new RowStyle());
            tblProfileCard.RowStyles.Add(new RowStyle());
            tblProfileCard.RowStyles.Add(new RowStyle());
            tblProfileCard.Size = new Size(518, 479);
            tblProfileCard.TabIndex = 0;
            // 
            // tblProfileHeader
            // 
            tblProfileHeader.AutoSize = true;
            tblProfileHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblProfileHeader.BackColor = Color.White;
            tblProfileHeader.ColumnCount = 2;
            tblProfileHeader.ColumnStyles.Add(new ColumnStyle());
            tblProfileHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblProfileHeader.Controls.Add(pnlProfileAccentBar, 0, 0);
            tblProfileHeader.Controls.Add(lblProfileTitle, 1, 0);
            tblProfileHeader.Dock = DockStyle.Fill;
            tblProfileHeader.Location = new Point(0, 0);
            tblProfileHeader.Margin = new Padding(0);
            tblProfileHeader.Name = "tblProfileHeader";
            tblProfileHeader.RowCount = 1;
            tblProfileHeader.RowStyles.Add(new RowStyle());
            tblProfileHeader.Size = new Size(518, 40);
            tblProfileHeader.TabIndex = 0;
            // 
            // pnlProfileAccentBar
            // 
            pnlProfileAccentBar.Anchor = AnchorStyles.Left;
            pnlProfileAccentBar.BackColor = Color.FromArgb(140, 90, 60);
            pnlProfileAccentBar.BorderColor = Color.FromArgb(220, 229, 225);
            pnlProfileAccentBar.BorderThickness = 0F;
            pnlProfileAccentBar.CardBackColor = Color.FromArgb(140, 90, 60);
            pnlProfileAccentBar.CornerRadius = 3;
            pnlProfileAccentBar.Location = new Point(0, 0);
            pnlProfileAccentBar.Margin = new Padding(0, 0, 16, 0);
            pnlProfileAccentBar.Name = "pnlProfileAccentBar";
            pnlProfileAccentBar.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlProfileAccentBar.Size = new Size(9, 40);
            pnlProfileAccentBar.TabIndex = 0;
            // 
            // lblProfileTitle
            // 
            lblProfileTitle.Anchor = AnchorStyles.Left;
            lblProfileTitle.AutoSize = true;
            lblProfileTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblProfileTitle.ForeColor = Color.FromArgb(38, 22, 16);
            lblProfileTitle.Location = new Point(25, 6);
            lblProfileTitle.Margin = new Padding(0);
            lblProfileTitle.Name = "lblProfileTitle";
            lblProfileTitle.Size = new Size(215, 28);
            lblProfileTitle.TabIndex = 1;
            lblProfileTitle.Text = "HỒ SƠ KHÁCH HÀNG";
            // 
            // pnlProfileDivider
            // 
            pnlProfileDivider.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlProfileDivider.BackColor = Color.FromArgb(234, 229, 221);
            pnlProfileDivider.Location = new Point(0, 57);
            pnlProfileDivider.Margin = new Padding(0, 17, 0, 17);
            pnlProfileDivider.MaximumSize = new Size(0, 3);
            pnlProfileDivider.MinimumSize = new Size(0, 3);
            pnlProfileDivider.Name = "pnlProfileDivider";
            pnlProfileDivider.Size = new Size(518, 3);
            pnlProfileDivider.TabIndex = 1;
            // 
            // tblProfileBanner
            // 
            tblProfileBanner.AutoSize = true;
            tblProfileBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblProfileBanner.BackColor = Color.White;
            tblProfileBanner.ColumnCount = 2;
            tblProfileBanner.ColumnStyles.Add(new ColumnStyle());
            tblProfileBanner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblProfileBanner.Controls.Add(picAvatar, 0, 0);
            tblProfileBanner.Controls.Add(tblProfileBannerText, 1, 0);
            tblProfileBanner.Dock = DockStyle.Top;
            tblProfileBanner.Location = new Point(0, 77);
            tblProfileBanner.Margin = new Padding(0, 0, 0, 17);
            tblProfileBanner.Name = "tblProfileBanner";
            tblProfileBanner.RowCount = 1;
            tblProfileBanner.RowStyles.Add(new RowStyle());
            tblProfileBanner.Size = new Size(518, 77);
            tblProfileBanner.TabIndex = 2;
            // 
            // picAvatar
            // 
            picAvatar.AccentEnd = Color.FromArgb(226, 211, 192);
            picAvatar.AccentStart = Color.FromArgb(239, 230, 218);
            picAvatar.Anchor = AnchorStyles.Left;
            picAvatar.CornerRadius = 12;
            picAvatar.Location = new Point(0, 0);
            picAvatar.Margin = new Padding(0, 0, 17, 0);
            picAvatar.Monogram = "KH";
            picAvatar.MonogramColor = Color.FromArgb(74, 44, 29);
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new Size(66, 77);
            picAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            picAvatar.TabIndex = 0;
            picAvatar.TabStop = false;
            // 
            // tblProfileBannerText
            // 
            tblProfileBannerText.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tblProfileBannerText.AutoSize = true;
            tblProfileBannerText.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblProfileBannerText.BackColor = Color.White;
            tblProfileBannerText.ColumnCount = 1;
            tblProfileBannerText.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblProfileBannerText.Controls.Add(lblProfileName, 0, 0);
            tblProfileBannerText.Controls.Add(pnlRoleBadge, 0, 1);
            tblProfileBannerText.Location = new Point(83, 3);
            tblProfileBannerText.Margin = new Padding(0);
            tblProfileBannerText.Name = "tblProfileBannerText";
            tblProfileBannerText.RowCount = 2;
            tblProfileBannerText.RowStyles.Add(new RowStyle());
            tblProfileBannerText.RowStyles.Add(new RowStyle());
            tblProfileBannerText.Size = new Size(435, 71);
            tblProfileBannerText.TabIndex = 1;
            // 
            // lblProfileName
            // 
            lblProfileName.AutoEllipsis = true;
            lblProfileName.Dock = DockStyle.Top;
            lblProfileName.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblProfileName.ForeColor = Color.FromArgb(38, 22, 16);
            lblProfileName.Location = new Point(0, 0);
            lblProfileName.Margin = new Padding(0, 0, 0, 7);
            lblProfileName.Name = "lblProfileName";
            lblProfileName.Size = new Size(435, 37);
            lblProfileName.TabIndex = 0;
            lblProfileName.Text = "Khách hàng";
            // 
            // pnlRoleBadge
            // 
            pnlRoleBadge.Anchor = AnchorStyles.Left;
            pnlRoleBadge.AutoSize = true;
            pnlRoleBadge.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlRoleBadge.BackColor = Color.FromArgb(239, 234, 226);
            pnlRoleBadge.BorderColor = Color.FromArgb(220, 229, 225);
            pnlRoleBadge.BorderThickness = 0F;
            pnlRoleBadge.CardBackColor = Color.FromArgb(239, 234, 226);
            pnlRoleBadge.Controls.Add(lblRoleBadge);
            pnlRoleBadge.CornerRadius = 8;
            pnlRoleBadge.Location = new Point(0, 44);
            pnlRoleBadge.Margin = new Padding(0);
            pnlRoleBadge.Name = "pnlRoleBadge";
            pnlRoleBadge.Padding = new Padding(13, 3, 13, 3);
            pnlRoleBadge.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlRoleBadge.Size = new Size(126, 27);
            pnlRoleBadge.TabIndex = 1;
            // 
            // lblRoleBadge
            // 
            lblRoleBadge.AutoSize = true;
            lblRoleBadge.BackColor = Color.FromArgb(239, 234, 226);
            lblRoleBadge.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblRoleBadge.ForeColor = Color.FromArgb(111, 68, 43);
            lblRoleBadge.Location = new Point(13, 3);
            lblRoleBadge.Margin = new Padding(0);
            lblRoleBadge.Name = "lblRoleBadge";
            lblRoleBadge.Size = new Size(100, 21);
            lblRoleBadge.TabIndex = 0;
            lblRoleBadge.Text = "Khách hàng";
            // 
            // tblProfileFields
            // 
            tblProfileFields.AutoSize = true;
            tblProfileFields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblProfileFields.BackColor = Color.White;
            tblProfileFields.ColumnCount = 2;
            tblProfileFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblProfileFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblProfileFields.Controls.Add(lblFullNameTitle, 0, 0);
            tblProfileFields.Controls.Add(lblPhoneTitle, 1, 0);
            tblProfileFields.Controls.Add(txtFullName, 0, 1);
            tblProfileFields.Controls.Add(txtPhone, 1, 1);
            tblProfileFields.Controls.Add(lblEmailTitle, 0, 2);
            tblProfileFields.Controls.Add(txtEmail, 0, 3);
            tblProfileFields.Controls.Add(lblUserIdTitle, 0, 4);
            tblProfileFields.Controls.Add(txtUserId, 0, 5);
            tblProfileFields.Dock = DockStyle.Top;
            tblProfileFields.Location = new Point(0, 171);
            tblProfileFields.Margin = new Padding(0);
            tblProfileFields.Name = "tblProfileFields";
            tblProfileFields.RowCount = 6;
            tblProfileFields.RowStyles.Add(new RowStyle());
            tblProfileFields.RowStyles.Add(new RowStyle());
            tblProfileFields.RowStyles.Add(new RowStyle());
            tblProfileFields.RowStyles.Add(new RowStyle());
            tblProfileFields.RowStyles.Add(new RowStyle());
            tblProfileFields.RowStyles.Add(new RowStyle());
            tblProfileFields.Size = new Size(518, 308);
            tblProfileFields.TabIndex = 3;
            // 
            // lblFullNameTitle
            // 
            lblFullNameTitle.AutoSize = true;
            lblFullNameTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblFullNameTitle.ForeColor = Color.FromArgb(92, 74, 64);
            lblFullNameTitle.Location = new Point(0, 0);
            lblFullNameTitle.Margin = new Padding(0, 0, 10, 8);
            lblFullNameTitle.Name = "lblFullNameTitle";
            lblFullNameTitle.Size = new Size(87, 23);
            lblFullNameTitle.TabIndex = 0;
            lblFullNameTitle.Text = "Họ và tên";
            // 
            // lblPhoneTitle
            // 
            lblPhoneTitle.AutoSize = true;
            lblPhoneTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblPhoneTitle.ForeColor = Color.FromArgb(92, 74, 64);
            lblPhoneTitle.Location = new Point(269, 0);
            lblPhoneTitle.Margin = new Padding(10, 0, 0, 8);
            lblPhoneTitle.Name = "lblPhoneTitle";
            lblPhoneTitle.Size = new Size(116, 23);
            lblPhoneTitle.TabIndex = 1;
            lblPhoneTitle.Text = "Số điện thoại";
            // 
            // txtFullName
            // 
            txtFullName.BackColor = Color.FromArgb(250, 248, 245);
            txtFullName.BorderColor = Color.FromArgb(221, 213, 202);
            txtFullName.BorderThickness = 1.2F;
            txtFullName.CardBackColor = Color.FromArgb(250, 248, 245);
            txtFullName.CornerRadius = 10;
            txtFullName.DefaultBorderColor = Color.FromArgb(221, 213, 202);
            txtFullName.Dock = DockStyle.Fill;
            txtFullName.FocusBorderColor = Color.FromArgb(44, 24, 16);
            txtFullName.Font = new Font("Segoe UI", 9.2F);
            txtFullName.Location = new Point(0, 31);
            txtFullName.Margin = new Padding(0, 0, 10, 13);
            txtFullName.MinimumSize = new Size(7, 63);
            txtFullName.Name = "txtFullName";
            txtFullName.Padding = new Padding(16, 13, 16, 13);
            txtFullName.PlaceholderText = "Chưa cập nhật";
            txtFullName.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtFullName.Size = new Size(249, 63);
            txtFullName.TabIndex = 2;
            // 
            // txtPhone
            // 
            txtPhone.BackColor = Color.FromArgb(250, 248, 245);
            txtPhone.BorderColor = Color.FromArgb(221, 213, 202);
            txtPhone.BorderThickness = 1.2F;
            txtPhone.CardBackColor = Color.FromArgb(250, 248, 245);
            txtPhone.CornerRadius = 10;
            txtPhone.DefaultBorderColor = Color.FromArgb(221, 213, 202);
            txtPhone.Dock = DockStyle.Fill;
            txtPhone.FocusBorderColor = Color.FromArgb(44, 24, 16);
            txtPhone.Font = new Font("Segoe UI", 9.2F);
            txtPhone.Location = new Point(269, 31);
            txtPhone.Margin = new Padding(10, 0, 0, 13);
            txtPhone.MinimumSize = new Size(7, 63);
            txtPhone.Name = "txtPhone";
            txtPhone.Padding = new Padding(16, 13, 16, 13);
            txtPhone.PlaceholderText = "Chưa cập nhật";
            txtPhone.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtPhone.Size = new Size(249, 63);
            txtPhone.TabIndex = 3;
            // 
            // lblEmailTitle
            // 
            lblEmailTitle.AutoSize = true;
            tblProfileFields.SetColumnSpan(lblEmailTitle, 2);
            lblEmailTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblEmailTitle.ForeColor = Color.FromArgb(92, 74, 64);
            lblEmailTitle.Location = new Point(0, 107);
            lblEmailTitle.Margin = new Padding(0, 0, 0, 8);
            lblEmailTitle.Name = "lblEmailTitle";
            lblEmailTitle.Size = new Size(54, 23);
            lblEmailTitle.TabIndex = 4;
            lblEmailTitle.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(250, 248, 245);
            txtEmail.BorderColor = Color.FromArgb(221, 213, 202);
            txtEmail.BorderThickness = 1.2F;
            txtEmail.CardBackColor = Color.FromArgb(250, 248, 245);
            tblProfileFields.SetColumnSpan(txtEmail, 2);
            txtEmail.CornerRadius = 10;
            txtEmail.DefaultBorderColor = Color.FromArgb(221, 213, 202);
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.FocusBorderColor = Color.FromArgb(44, 24, 16);
            txtEmail.Font = new Font("Segoe UI", 9.2F);
            txtEmail.Location = new Point(0, 138);
            txtEmail.Margin = new Padding(0, 0, 0, 13);
            txtEmail.MinimumSize = new Size(7, 63);
            txtEmail.Name = "txtEmail";
            txtEmail.Padding = new Padding(16, 13, 16, 13);
            txtEmail.PlaceholderText = "Chưa cập nhật";
            txtEmail.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtEmail.Size = new Size(518, 63);
            txtEmail.TabIndex = 5;
            // 
            // lblUserIdTitle
            // 
            lblUserIdTitle.AutoSize = true;
            tblProfileFields.SetColumnSpan(lblUserIdTitle, 2);
            lblUserIdTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblUserIdTitle.ForeColor = Color.FromArgb(92, 74, 64);
            lblUserIdTitle.Location = new Point(0, 214);
            lblUserIdTitle.Margin = new Padding(0, 0, 0, 8);
            lblUserIdTitle.Name = "lblUserIdTitle";
            lblUserIdTitle.Size = new Size(132, 23);
            lblUserIdTitle.TabIndex = 6;
            lblUserIdTitle.Text = "Mã khách hàng";
            // 
            // txtUserId
            // 
            txtUserId.BackColor = Color.FromArgb(250, 248, 245);
            txtUserId.BorderColor = Color.FromArgb(221, 213, 202);
            txtUserId.BorderThickness = 1.2F;
            txtUserId.CardBackColor = Color.FromArgb(250, 248, 245);
            tblProfileFields.SetColumnSpan(txtUserId, 2);
            txtUserId.CornerRadius = 10;
            txtUserId.DefaultBorderColor = Color.FromArgb(221, 213, 202);
            txtUserId.Dock = DockStyle.Fill;
            txtUserId.FocusBorderColor = Color.FromArgb(44, 24, 16);
            txtUserId.Font = new Font("Segoe UI", 8.8F);
            txtUserId.Location = new Point(0, 245);
            txtUserId.Margin = new Padding(0, 0, 0, 3);
            txtUserId.MinimumSize = new Size(7, 60);
            txtUserId.Name = "txtUserId";
            txtUserId.Padding = new Padding(16, 13, 16, 13);
            txtUserId.PlaceholderText = "Chưa xác định";
            txtUserId.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtUserId.Size = new Size(518, 60);
            txtUserId.TabIndex = 7;
            // 
            // pnlRightSpacer
            // 
            pnlRightSpacer.BackColor = Color.FromArgb(239, 236, 230);
            pnlRightSpacer.Dock = DockStyle.Bottom;
            pnlRightSpacer.Location = new Point(0, 570);
            pnlRightSpacer.Margin = new Padding(0);
            pnlRightSpacer.Name = "pnlRightSpacer";
            pnlRightSpacer.Size = new Size(570, 20);
            pnlRightSpacer.TabIndex = 1;
            // 
            // pnlSummaryCard
            // 
            pnlSummaryCard.AutoSize = true;
            pnlSummaryCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlSummaryCard.BackColor = Color.White;
            pnlSummaryCard.BorderColor = Color.FromArgb(228, 221, 211);
            pnlSummaryCard.Controls.Add(tblSummaryCard);
            pnlSummaryCard.CornerRadius = 16;
            pnlSummaryCard.Dock = DockStyle.Bottom;
            pnlSummaryCard.Location = new Point(0, 590);
            pnlSummaryCard.Margin = new Padding(0);
            pnlSummaryCard.Name = "pnlSummaryCard";
            pnlSummaryCard.Padding = new Padding(26, 23, 26, 23);
            pnlSummaryCard.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlSummaryCard.Size = new Size(570, 410);
            pnlSummaryCard.TabIndex = 2;
            // 
            // tblSummaryCard
            // 
            tblSummaryCard.AutoSize = true;
            tblSummaryCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblSummaryCard.BackColor = Color.White;
            tblSummaryCard.ColumnCount = 1;
            tblSummaryCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblSummaryCard.Controls.Add(tblSummaryHeader, 0, 0);
            tblSummaryCard.Controls.Add(pnlCustomerTip, 0, 1);
            tblSummaryCard.Controls.Add(tblSummaryBreakdown, 0, 2);
            tblSummaryCard.Controls.Add(btnCloseBottom, 0, 3);
            tblSummaryCard.Dock = DockStyle.Top;
            tblSummaryCard.Location = new Point(26, 23);
            tblSummaryCard.Margin = new Padding(0);
            tblSummaryCard.Name = "tblSummaryCard";
            tblSummaryCard.RowCount = 4;
            tblSummaryCard.RowStyles.Add(new RowStyle());
            tblSummaryCard.RowStyles.Add(new RowStyle());
            tblSummaryCard.RowStyles.Add(new RowStyle());
            tblSummaryCard.RowStyles.Add(new RowStyle());
            tblSummaryCard.Size = new Size(518, 364);
            tblSummaryCard.TabIndex = 0;
            // 
            // tblSummaryHeader
            // 
            tblSummaryHeader.AutoSize = true;
            tblSummaryHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblSummaryHeader.BackColor = Color.White;
            tblSummaryHeader.ColumnCount = 2;
            tblSummaryHeader.ColumnStyles.Add(new ColumnStyle());
            tblSummaryHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblSummaryHeader.Controls.Add(pnlSummaryAccentBar, 0, 0);
            tblSummaryHeader.Controls.Add(lblSummaryTitle, 1, 0);
            tblSummaryHeader.Dock = DockStyle.Top;
            tblSummaryHeader.Location = new Point(0, 0);
            tblSummaryHeader.Margin = new Padding(0, 0, 0, 13);
            tblSummaryHeader.Name = "tblSummaryHeader";
            tblSummaryHeader.RowCount = 1;
            tblSummaryHeader.RowStyles.Add(new RowStyle());
            tblSummaryHeader.Size = new Size(518, 40);
            tblSummaryHeader.TabIndex = 0;
            // 
            // pnlSummaryAccentBar
            // 
            pnlSummaryAccentBar.Anchor = AnchorStyles.Left;
            pnlSummaryAccentBar.BackColor = Color.FromArgb(44, 24, 16);
            pnlSummaryAccentBar.BorderColor = Color.FromArgb(220, 229, 225);
            pnlSummaryAccentBar.BorderThickness = 0F;
            pnlSummaryAccentBar.CardBackColor = Color.FromArgb(44, 24, 16);
            pnlSummaryAccentBar.CornerRadius = 3;
            pnlSummaryAccentBar.Location = new Point(0, 0);
            pnlSummaryAccentBar.Margin = new Padding(0, 0, 16, 0);
            pnlSummaryAccentBar.Name = "pnlSummaryAccentBar";
            pnlSummaryAccentBar.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlSummaryAccentBar.Size = new Size(9, 40);
            pnlSummaryAccentBar.TabIndex = 0;
            // 
            // lblSummaryTitle
            // 
            lblSummaryTitle.Anchor = AnchorStyles.Left;
            lblSummaryTitle.AutoSize = true;
            lblSummaryTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSummaryTitle.ForeColor = Color.FromArgb(38, 22, 16);
            lblSummaryTitle.Location = new Point(25, 6);
            lblSummaryTitle.Margin = new Padding(0);
            lblSummaryTitle.Name = "lblSummaryTitle";
            lblSummaryTitle.Size = new Size(246, 28);
            lblSummaryTitle.TabIndex = 1;
            lblSummaryTitle.Text = "TỔNG QUAN ĐẶT HÀNG";
            // 
            // pnlCustomerTip
            // 
            pnlCustomerTip.AutoSize = true;
            pnlCustomerTip.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlCustomerTip.BackColor = Color.FromArgb(247, 243, 236);
            pnlCustomerTip.BorderColor = Color.FromArgb(220, 229, 225);
            pnlCustomerTip.BorderThickness = 0F;
            pnlCustomerTip.CardBackColor = Color.FromArgb(247, 243, 236);
            pnlCustomerTip.Controls.Add(lblCustomerTip);
            pnlCustomerTip.CornerRadius = 10;
            pnlCustomerTip.Dock = DockStyle.Top;
            pnlCustomerTip.Location = new Point(0, 53);
            pnlCustomerTip.Margin = new Padding(0, 0, 0, 17);
            pnlCustomerTip.Name = "pnlCustomerTip";
            pnlCustomerTip.Padding = new Padding(16, 12, 16, 12);
            pnlCustomerTip.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlCustomerTip.Size = new Size(518, 47);
            pnlCustomerTip.TabIndex = 1;
            // 
            // lblCustomerTip
            // 
            lblCustomerTip.AutoSize = true;
            lblCustomerTip.BackColor = Color.FromArgb(247, 243, 236);
            lblCustomerTip.Dock = DockStyle.Fill;
            lblCustomerTip.Font = new Font("Segoe UI", 8.4F, FontStyle.Bold);
            lblCustomerTip.ForeColor = Color.FromArgb(92, 64, 51);
            lblCustomerTip.Location = new Point(16, 12);
            lblCustomerTip.Margin = new Padding(0);
            lblCustomerTip.Name = "lblCustomerTip";
            lblCustomerTip.Size = new Size(330, 23);
            lblCustomerTip.TabIndex = 0;
            lblCustomerTip.Text = "Nhấn vào một đơn hàng để xem chi tiết";
            // 
            // tblSummaryBreakdown
            // 
            tblSummaryBreakdown.AutoSize = true;
            tblSummaryBreakdown.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblSummaryBreakdown.BackColor = Color.White;
            tblSummaryBreakdown.ColumnCount = 2;
            tblSummaryBreakdown.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tblSummaryBreakdown.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tblSummaryBreakdown.Controls.Add(lblTotalOrdersTitle, 0, 0);
            tblSummaryBreakdown.Controls.Add(lblTotalOrdersValue, 1, 0);
            tblSummaryBreakdown.Controls.Add(lblCompletedOrdersTitle, 0, 1);
            tblSummaryBreakdown.Controls.Add(lblCompletedOrdersValue, 1, 1);
            tblSummaryBreakdown.Controls.Add(lblProcessingOrdersTitle, 0, 2);
            tblSummaryBreakdown.Controls.Add(lblProcessingOrdersValue, 1, 2);
            tblSummaryBreakdown.Controls.Add(pnlSummaryDivider, 0, 3);
            tblSummaryBreakdown.Controls.Add(lblTotalSpentTitle, 0, 4);
            tblSummaryBreakdown.Controls.Add(lblTotalSpentValue, 1, 4);
            tblSummaryBreakdown.Dock = DockStyle.Top;
            tblSummaryBreakdown.Location = new Point(0, 117);
            tblSummaryBreakdown.Margin = new Padding(0, 0, 0, 17);
            tblSummaryBreakdown.Name = "tblSummaryBreakdown";
            tblSummaryBreakdown.RowCount = 5;
            tblSummaryBreakdown.RowStyles.Add(new RowStyle());
            tblSummaryBreakdown.RowStyles.Add(new RowStyle());
            tblSummaryBreakdown.RowStyles.Add(new RowStyle());
            tblSummaryBreakdown.RowStyles.Add(new RowStyle());
            tblSummaryBreakdown.RowStyles.Add(new RowStyle());
            tblSummaryBreakdown.Size = new Size(518, 157);
            tblSummaryBreakdown.TabIndex = 2;
            // 
            // lblTotalOrdersTitle
            // 
            lblTotalOrdersTitle.Anchor = AnchorStyles.Left;
            lblTotalOrdersTitle.AutoSize = true;
            lblTotalOrdersTitle.Font = new Font("Segoe UI", 9.2F);
            lblTotalOrdersTitle.ForeColor = Color.FromArgb(122, 107, 98);
            lblTotalOrdersTitle.Location = new Point(0, 0);
            lblTotalOrdersTitle.Margin = new Padding(0, 0, 0, 8);
            lblTotalOrdersTitle.Name = "lblTotalOrdersTitle";
            lblTotalOrdersTitle.Size = new Size(165, 25);
            lblTotalOrdersTitle.TabIndex = 0;
            lblTotalOrdersTitle.Text = "Tổng số đơn hàng";
            // 
            // lblTotalOrdersValue
            // 
            lblTotalOrdersValue.Anchor = AnchorStyles.Right;
            lblTotalOrdersValue.AutoSize = true;
            lblTotalOrdersValue.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblTotalOrdersValue.ForeColor = Color.FromArgb(38, 22, 16);
            lblTotalOrdersValue.Location = new Point(454, 0);
            lblTotalOrdersValue.Margin = new Padding(0, 0, 0, 8);
            lblTotalOrdersValue.Name = "lblTotalOrdersValue";
            lblTotalOrdersValue.Size = new Size(64, 25);
            lblTotalOrdersValue.TabIndex = 1;
            lblTotalOrdersValue.Text = "0 đơn";
            // 
            // lblCompletedOrdersTitle
            // 
            lblCompletedOrdersTitle.Anchor = AnchorStyles.Left;
            lblCompletedOrdersTitle.AutoSize = true;
            lblCompletedOrdersTitle.Font = new Font("Segoe UI", 9.2F);
            lblCompletedOrdersTitle.ForeColor = Color.FromArgb(122, 107, 98);
            lblCompletedOrdersTitle.Location = new Point(0, 33);
            lblCompletedOrdersTitle.Margin = new Padding(0, 0, 0, 8);
            lblCompletedOrdersTitle.Name = "lblCompletedOrdersTitle";
            lblCompletedOrdersTitle.Size = new Size(175, 25);
            lblCompletedOrdersTitle.TabIndex = 2;
            lblCompletedOrdersTitle.Text = "Đơn đã hoàn thành";
            // 
            // lblCompletedOrdersValue
            // 
            lblCompletedOrdersValue.Anchor = AnchorStyles.Right;
            lblCompletedOrdersValue.AutoSize = true;
            lblCompletedOrdersValue.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblCompletedOrdersValue.ForeColor = Color.FromArgb(22, 101, 52);
            lblCompletedOrdersValue.Location = new Point(454, 33);
            lblCompletedOrdersValue.Margin = new Padding(0, 0, 0, 8);
            lblCompletedOrdersValue.Name = "lblCompletedOrdersValue";
            lblCompletedOrdersValue.Size = new Size(64, 25);
            lblCompletedOrdersValue.TabIndex = 3;
            lblCompletedOrdersValue.Text = "0 đơn";
            // 
            // lblProcessingOrdersTitle
            // 
            lblProcessingOrdersTitle.Anchor = AnchorStyles.Left;
            lblProcessingOrdersTitle.AutoSize = true;
            lblProcessingOrdersTitle.Font = new Font("Segoe UI", 9.2F);
            lblProcessingOrdersTitle.ForeColor = Color.FromArgb(122, 107, 98);
            lblProcessingOrdersTitle.Location = new Point(0, 66);
            lblProcessingOrdersTitle.Margin = new Padding(0, 0, 0, 13);
            lblProcessingOrdersTitle.Name = "lblProcessingOrdersTitle";
            lblProcessingOrdersTitle.Size = new Size(139, 25);
            lblProcessingOrdersTitle.TabIndex = 4;
            lblProcessingOrdersTitle.Text = "Đơn đang xử lý";
            // 
            // lblProcessingOrdersValue
            // 
            lblProcessingOrdersValue.Anchor = AnchorStyles.Right;
            lblProcessingOrdersValue.AutoSize = true;
            lblProcessingOrdersValue.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblProcessingOrdersValue.ForeColor = Color.FromArgb(111, 68, 43);
            lblProcessingOrdersValue.Location = new Point(454, 66);
            lblProcessingOrdersValue.Margin = new Padding(0, 0, 0, 13);
            lblProcessingOrdersValue.Name = "lblProcessingOrdersValue";
            lblProcessingOrdersValue.Size = new Size(64, 25);
            lblProcessingOrdersValue.TabIndex = 5;
            lblProcessingOrdersValue.Text = "0 đơn";
            // 
            // pnlSummaryDivider
            // 
            pnlSummaryDivider.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlSummaryDivider.BackColor = Color.FromArgb(234, 229, 221);
            tblSummaryBreakdown.SetColumnSpan(pnlSummaryDivider, 2);
            pnlSummaryDivider.Location = new Point(0, 104);
            pnlSummaryDivider.Margin = new Padding(0, 0, 0, 13);
            pnlSummaryDivider.MaximumSize = new Size(0, 3);
            pnlSummaryDivider.MinimumSize = new Size(0, 3);
            pnlSummaryDivider.Name = "pnlSummaryDivider";
            pnlSummaryDivider.Size = new Size(518, 3);
            pnlSummaryDivider.TabIndex = 6;
            // 
            // lblTotalSpentTitle
            // 
            lblTotalSpentTitle.Anchor = AnchorStyles.Left;
            lblTotalSpentTitle.AutoSize = true;
            lblTotalSpentTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblTotalSpentTitle.ForeColor = Color.FromArgb(38, 22, 16);
            lblTotalSpentTitle.Location = new Point(0, 125);
            lblTotalSpentTitle.Margin = new Padding(0, 3, 0, 0);
            lblTotalSpentTitle.Name = "lblTotalSpentTitle";
            lblTotalSpentTitle.Size = new Size(143, 30);
            lblTotalSpentTitle.TabIndex = 7;
            lblTotalSpentTitle.Text = "Tổng chi tiêu";
            // 
            // lblTotalSpentValue
            // 
            lblTotalSpentValue.Anchor = AnchorStyles.Right;
            lblTotalSpentValue.AutoSize = true;
            lblTotalSpentValue.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblTotalSpentValue.ForeColor = Color.FromArgb(44, 24, 16);
            lblTotalSpentValue.Location = new Point(461, 120);
            lblTotalSpentValue.Margin = new Padding(0);
            lblTotalSpentValue.Name = "lblTotalSpentValue";
            lblTotalSpentValue.Size = new Size(57, 37);
            lblTotalSpentValue.TabIndex = 8;
            lblTotalSpentValue.Text = "0 đ";
            // 
            // btnCloseBottom
            // 
            btnCloseBottom.BorderColor = Color.Transparent;
            btnCloseBottom.CornerRadius = 21;
            btnCloseBottom.Cursor = Cursors.Hand;
            btnCloseBottom.DisabledBackColor = Color.FromArgb(221, 213, 202);
            btnCloseBottom.DisabledForeColor = Color.FromArgb(130, 117, 107);
            btnCloseBottom.Dock = DockStyle.Top;
            btnCloseBottom.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCloseBottom.ForeColor = Color.FromArgb(250, 246, 240);
            btnCloseBottom.GradientEndColor = Color.FromArgb(68, 39, 27);
            btnCloseBottom.HoverBackColor = Color.FromArgb(62, 35, 24);
            btnCloseBottom.HoverGradientEndColor = Color.FromArgb(92, 54, 38);
            btnCloseBottom.Location = new Point(0, 291);
            btnCloseBottom.Margin = new Padding(0);
            btnCloseBottom.MinimumSize = new Size(229, 73);
            btnCloseBottom.Name = "btnCloseBottom";
            btnCloseBottom.NormalBackColor = Color.FromArgb(44, 24, 16);
            btnCloseBottom.PressedBackColor = Color.FromArgb(28, 15, 10);
            btnCloseBottom.Size = new Size(518, 73);
            btnCloseBottom.TabIndex = 3;
            btnCloseBottom.Text = "ĐÓNG";
            btnCloseBottom.Click += btnBack_Click;
            // 
            // CustomerInfoForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(239, 236, 230);
            ClientSize = new Size(1531, 1167);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeaderBorder);
            Controls.Add(pnlHeader);
            DoubleBuffered = true;
            Margin = new Padding(4, 7, 4, 7);
            MinimumSize = new Size(1162, 896);
            Name = "CustomerInfoForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thông tin khách hàng - Foododer";
            Load += CustomerInfoForm_Load;
            Resize += CustomerInfoForm_Resize;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tblHeader.ResumeLayout(false);
            tblHeader.PerformLayout();
            tblHeaderTitleStack.ResumeLayout(false);
            tblHeaderTitleStack.PerformLayout();
            pnlHeaderBadge.ResumeLayout(false);
            pnlHeaderBadge.PerformLayout();
            pnlBody.ResumeLayout(false);
            tblMainContent.ResumeLayout(false);
            pnlLeftScroll.ResumeLayout(false);
            pnlLeftScroll.PerformLayout();
            pnlOrdersCard.ResumeLayout(false);
            pnlOrdersCard.PerformLayout();
            tblOrdersCard.ResumeLayout(false);
            tblOrdersCard.PerformLayout();
            tblOrdersHeader.ResumeLayout(false);
            tblOrdersHeader.PerformLayout();
            pnlRightColumn.ResumeLayout(false);
            pnlRightColumn.PerformLayout();
            pnlProfileScroll.ResumeLayout(false);
            pnlProfileScroll.PerformLayout();
            pnlProfileCard.ResumeLayout(false);
            pnlProfileCard.PerformLayout();
            tblProfileCard.ResumeLayout(false);
            tblProfileCard.PerformLayout();
            tblProfileHeader.ResumeLayout(false);
            tblProfileHeader.PerformLayout();
            tblProfileBanner.ResumeLayout(false);
            tblProfileBanner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            tblProfileBannerText.ResumeLayout(false);
            tblProfileBannerText.PerformLayout();
            pnlRoleBadge.ResumeLayout(false);
            pnlRoleBadge.PerformLayout();
            tblProfileFields.ResumeLayout(false);
            tblProfileFields.PerformLayout();
            pnlSummaryCard.ResumeLayout(false);
            pnlSummaryCard.PerformLayout();
            tblSummaryCard.ResumeLayout(false);
            tblSummaryCard.PerformLayout();
            tblSummaryHeader.ResumeLayout(false);
            tblSummaryHeader.PerformLayout();
            pnlCustomerTip.ResumeLayout(false);
            pnlCustomerTip.PerformLayout();
            tblSummaryBreakdown.ResumeLayout(false);
            tblSummaryBreakdown.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private BufferedTableLayoutPanel tblHeader;
        private RoundedButton btnBack;
        private BufferedTableLayoutPanel tblHeaderTitleStack;
        private Label lblHeaderTitle;
        private Label lblHeaderSubTitle;
        private RoundedPanel pnlHeaderBadge;
        private Label lblHeaderCountBadge;
        private Panel pnlHeaderBorder;
        private Panel pnlBody;
        private BufferedTableLayoutPanel tblMainContent;
        private Panel pnlLeftScroll;
        private RoundedPanel pnlOrdersCard;
        private BufferedTableLayoutPanel tblOrdersCard;
        private BufferedTableLayoutPanel tblOrdersHeader;
        private RoundedPanel pnlOrdersAccentBar;
        private Label lblOrderListTitle;
        private RoundedButton btnRefreshOrders;
        private Panel pnlOrdersDivider;
        private BufferedTableLayoutPanel tblOrders;
        private Panel pnlRightColumn;
        private Panel pnlProfileScroll;
        private RoundedPanel pnlProfileCard;
        private BufferedTableLayoutPanel tblProfileCard;
        private BufferedTableLayoutPanel tblProfileHeader;
        private RoundedPanel pnlProfileAccentBar;
        private Label lblProfileTitle;
        private Panel pnlProfileDivider;
        private BufferedTableLayoutPanel tblProfileBanner;
        private RoundedPictureBox picAvatar;
        private BufferedTableLayoutPanel tblProfileBannerText;
        private Label lblProfileName;
        private RoundedPanel pnlRoleBadge;
        private Label lblRoleBadge;
        private BufferedTableLayoutPanel tblProfileFields;
        private Label lblFullNameTitle;
        private Label lblPhoneTitle;
        private ModernInputBox txtFullName;
        private ModernInputBox txtPhone;
        private Label lblEmailTitle;
        private ModernInputBox txtEmail;
        private Label lblUserIdTitle;
        private ModernInputBox txtUserId;
        private Panel pnlRightSpacer;
        private RoundedPanel pnlSummaryCard;
        private BufferedTableLayoutPanel tblSummaryCard;
        private BufferedTableLayoutPanel tblSummaryHeader;
        private RoundedPanel pnlSummaryAccentBar;
        private Label lblSummaryTitle;
        private RoundedPanel pnlCustomerTip;
        private Label lblCustomerTip;
        private BufferedTableLayoutPanel tblSummaryBreakdown;
        private Label lblTotalOrdersTitle;
        private Label lblTotalOrdersValue;
        private Label lblCompletedOrdersTitle;
        private Label lblCompletedOrdersValue;
        private Label lblProcessingOrdersTitle;
        private Label lblProcessingOrdersValue;
        private Panel pnlSummaryDivider;
        private Label lblTotalSpentTitle;
        private Label lblTotalSpentValue;
        private RoundedButton btnCloseBottom;
    }
}
