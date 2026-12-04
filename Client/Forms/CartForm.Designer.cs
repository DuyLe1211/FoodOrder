using Client.Controls;

namespace Client.Forms
{
    partial class CartForm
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
            btnAddSample = new RoundedButton();
            pnlHeaderBorder = new Panel();
            pnlBody = new Panel();
            tblMainContent = new BufferedTableLayoutPanel();
            pnlLeftScroll = new Panel();
            pnlItemsCard = new RoundedPanel();
            tblItemsCard = new BufferedTableLayoutPanel();
            tblItemsHeader = new BufferedTableLayoutPanel();
            pnlItemsAccentBar = new RoundedPanel();
            lblProductListTitle = new Label();
            btnClearCart = new RoundedButton();
            pnlItemsDivider = new Panel();
            tblCartItems = new BufferedTableLayoutPanel();
            pnlRightColumn = new Panel();
            pnlShippingScroll = new Panel();
            pnlShippingCard = new RoundedPanel();
            tblShippingCard = new BufferedTableLayoutPanel();
            tblShippingHeader = new BufferedTableLayoutPanel();
            pnlShippingAccentBar = new RoundedPanel();
            lblShippingTitle = new Label();
            pnlShippingDivider = new Panel();
            tblShipping = new BufferedTableLayoutPanel();
            lblReceiver = new Label();
            lblPhone = new Label();
            txtReceiver = new ModernInputBox();
            txtPhone = new ModernInputBox();
            lblAddress = new Label();
            txtAddress = new ModernInputBox();
            lblNote = new Label();
            txtNote = new ModernInputBox();
            pnlRightSpacer = new Panel();
            pnlSummaryCard = new RoundedPanel();
            tblSummaryHeader = new BufferedTableLayoutPanel();
            pnlSummaryAccentBar = new RoundedPanel();
            lblSummaryTitle = new Label();
            pnlDeliveryTip = new RoundedPanel();
            lblDeliveryTip = new Label();
            pnlSubTotalRow = new Panel();
            lblSubTotalTitle = new Label();
            lblSubTotalValue = new Label();
            pnlShipRow = new Panel();
            lblShipTitle = new Label();
            lblShipValue = new Label();
            pnlSummaryDividerWrap = new Panel();
            pnlSummaryDivider = new Panel();
            pnlGrandTotalRow = new Panel();
            lblGrandTotalTitle = new Label();
            lblGrandTotalValue = new Label();
            btnCheckout = new RoundedButton();
            pnlHeader.SuspendLayout();
            tblHeader.SuspendLayout();
            tblHeaderTitleStack.SuspendLayout();
            pnlHeaderBadge.SuspendLayout();
            pnlBody.SuspendLayout();
            tblMainContent.SuspendLayout();
            pnlLeftScroll.SuspendLayout();
            pnlItemsCard.SuspendLayout();
            tblItemsCard.SuspendLayout();
            tblItemsHeader.SuspendLayout();
            pnlRightColumn.SuspendLayout();
            pnlShippingScroll.SuspendLayout();
            pnlShippingCard.SuspendLayout();
            tblShippingCard.SuspendLayout();
            tblShippingHeader.SuspendLayout();
            tblShipping.SuspendLayout();
            pnlSummaryCard.SuspendLayout();
            tblSummaryHeader.SuspendLayout();
            pnlDeliveryTip.SuspendLayout();
            pnlSubTotalRow.SuspendLayout();
            pnlShipRow.SuspendLayout();
            pnlSummaryDividerWrap.SuspendLayout();
            pnlGrandTotalRow.SuspendLayout();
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
            pnlHeader.Size = new Size(1400, 101);
            pnlHeader.TabIndex = 0;
            // 
            // tblHeader
            // 
            tblHeader.AutoSize = true;
            tblHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblHeader.BackColor = Color.FromArgb(250, 248, 245);
            tblHeader.ColumnCount = 4;
            tblHeader.ColumnStyles.Add(new ColumnStyle());
            tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblHeader.ColumnStyles.Add(new ColumnStyle());
            tblHeader.ColumnStyles.Add(new ColumnStyle());
            tblHeader.Controls.Add(btnBack, 0, 0);
            tblHeader.Controls.Add(tblHeaderTitleStack, 1, 0);
            tblHeader.Controls.Add(pnlHeaderBadge, 2, 0);
            tblHeader.Controls.Add(btnAddSample, 3, 0);
            tblHeader.Dock = DockStyle.Fill;
            tblHeader.Location = new Point(34, 20);
            tblHeader.Margin = new Padding(0);
            tblHeader.Name = "tblHeader";
            tblHeader.RowCount = 1;
            tblHeader.RowStyles.Add(new RowStyle());
            tblHeader.Size = new Size(1332, 61);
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
            btnBack.Margin = new Padding(0, 0, 20, 0);
            btnBack.MinimumSize = new Size(151, 60);
            btnBack.Name = "btnBack";
            btnBack.NormalBackColor = Color.FromArgb(241, 236, 228);
            btnBack.Padding = new Padding(20, 10, 20, 10);
            btnBack.PillShape = true;
            btnBack.PressedBackColor = Color.FromArgb(218, 208, 194);
            btnBack.Size = new Size(152, 60);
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
            tblHeaderTitleStack.Location = new Point(172, 0);
            tblHeaderTitleStack.Margin = new Padding(0);
            tblHeaderTitleStack.Name = "tblHeaderTitleStack";
            tblHeaderTitleStack.RowCount = 2;
            tblHeaderTitleStack.RowStyles.Add(new RowStyle());
            tblHeaderTitleStack.RowStyles.Add(new RowStyle());
            tblHeaderTitleStack.Size = new Size(388, 61);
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
            lblHeaderTitle.Size = new Size(268, 36);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "GIỎ HÀNG CỦA BẠN";
            // 
            // lblHeaderSubTitle
            // 
            lblHeaderSubTitle.AutoSize = true;
            lblHeaderSubTitle.Font = new Font("Segoe UI", 8.5F);
            lblHeaderSubTitle.ForeColor = Color.FromArgb(125, 110, 101);
            lblHeaderSubTitle.Location = new Point(0, 38);
            lblHeaderSubTitle.Margin = new Padding(0, 2, 0, 0);
            lblHeaderSubTitle.Name = "lblHeaderSubTitle";
            lblHeaderSubTitle.Size = new Size(388, 23);
            lblHeaderSubTitle.TabIndex = 1;
            lblHeaderSubTitle.Text = "Kiểm tra món ăn và hoàn tất thông tin giao hàng";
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
            pnlHeaderBadge.Location = new Point(1005, 10);
            pnlHeaderBadge.Margin = new Padding(0, 0, 14, 0);
            pnlHeaderBadge.Name = "pnlHeaderBadge";
            pnlHeaderBadge.Padding = new Padding(17, 8, 17, 8);
            pnlHeaderBadge.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlHeaderBadge.Size = new Size(99, 41);
            pnlHeaderBadge.TabIndex = 2;
            // 
            // lblHeaderCountBadge
            // 
            lblHeaderCountBadge.AutoSize = true;
            lblHeaderCountBadge.BackColor = Color.FromArgb(239, 234, 226);
            lblHeaderCountBadge.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            lblHeaderCountBadge.ForeColor = Color.FromArgb(44, 24, 16);
            lblHeaderCountBadge.Location = new Point(17, 8);
            lblHeaderCountBadge.Margin = new Padding(0);
            lblHeaderCountBadge.Name = "lblHeaderCountBadge";
            lblHeaderCountBadge.Size = new Size(65, 25);
            lblHeaderCountBadge.TabIndex = 0;
            lblHeaderCountBadge.Text = "0 món";
            // 
            // btnAddSample
            // 
            btnAddSample.Anchor = AnchorStyles.Right;
            btnAddSample.BorderColor = Color.Transparent;
            btnAddSample.Cursor = Cursors.Hand;
            btnAddSample.DisabledBackColor = Color.FromArgb(221, 213, 202);
            btnAddSample.DisabledForeColor = Color.FromArgb(130, 117, 107);
            btnAddSample.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddSample.ForeColor = Color.FromArgb(250, 246, 240);
            btnAddSample.GradientEndColor = Color.Empty;
            btnAddSample.HoverBackColor = Color.FromArgb(118, 76, 51);
            btnAddSample.HoverGradientEndColor = Color.Empty;
            btnAddSample.Location = new Point(1118, 0);
            btnAddSample.Margin = new Padding(0);
            btnAddSample.MinimumSize = new Size(214, 60);
            btnAddSample.Name = "btnAddSample";
            btnAddSample.NormalBackColor = Color.FromArgb(140, 90, 60);
            btnAddSample.Padding = new Padding(21, 10, 21, 10);
            btnAddSample.PillShape = true;
            btnAddSample.PressedBackColor = Color.FromArgb(95, 59, 38);
            btnAddSample.Size = new Size(214, 60);
            btnAddSample.TabIndex = 3;
            btnAddSample.Text = "+ Thêm món test";
            btnAddSample.Click += btnAddSample_Click;
            // 
            // pnlHeaderBorder
            // 
            pnlHeaderBorder.BackColor = Color.FromArgb(224, 217, 207);
            pnlHeaderBorder.Dock = DockStyle.Top;
            pnlHeaderBorder.Location = new Point(0, 101);
            pnlHeaderBorder.Margin = new Padding(0);
            pnlHeaderBorder.Name = "pnlHeaderBorder";
            pnlHeaderBorder.Size = new Size(1400, 2);
            pnlHeaderBorder.TabIndex = 1;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(239, 236, 230);
            pnlBody.Controls.Add(tblMainContent);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 103);
            pnlBody.Margin = new Padding(0);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(34, 27, 34, 27);
            pnlBody.Size = new Size(1400, 830);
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
            tblMainContent.Size = new Size(1332, 776);
            tblMainContent.TabIndex = 0;
            // 
            // pnlLeftScroll
            // 
            pnlLeftScroll.AutoScroll = true;
            pnlLeftScroll.BackColor = Color.FromArgb(239, 236, 230);
            pnlLeftScroll.Controls.Add(pnlItemsCard);
            pnlLeftScroll.Dock = DockStyle.Fill;
            pnlLeftScroll.Location = new Point(0, 0);
            pnlLeftScroll.Margin = new Padding(0, 0, 14, 0);
            pnlLeftScroll.Name = "pnlLeftScroll";
            pnlLeftScroll.Padding = new Padding(0, 0, 3, 7);
            pnlLeftScroll.Size = new Size(785, 776);
            pnlLeftScroll.TabIndex = 0;
            // 
            // pnlItemsCard
            // 
            pnlItemsCard.AutoSize = true;
            pnlItemsCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlItemsCard.BackColor = Color.White;
            pnlItemsCard.BorderColor = Color.FromArgb(228, 221, 211);
            pnlItemsCard.Controls.Add(tblItemsCard);
            pnlItemsCard.CornerRadius = 16;
            pnlItemsCard.Dock = DockStyle.Top;
            pnlItemsCard.Location = new Point(0, 0);
            pnlItemsCard.Margin = new Padding(0);
            pnlItemsCard.Name = "pnlItemsCard";
            pnlItemsCard.Padding = new Padding(26, 27, 26, 30);
            pnlItemsCard.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlItemsCard.Size = new Size(782, 146);
            pnlItemsCard.TabIndex = 0;
            // 
            // tblItemsCard
            // 
            tblItemsCard.AutoSize = true;
            tblItemsCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblItemsCard.BackColor = Color.White;
            tblItemsCard.ColumnCount = 1;
            tblItemsCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblItemsCard.Controls.Add(tblItemsHeader, 0, 0);
            tblItemsCard.Controls.Add(pnlItemsDivider, 0, 1);
            tblItemsCard.Controls.Add(tblCartItems, 0, 2);
            tblItemsCard.Dock = DockStyle.Top;
            tblItemsCard.Location = new Point(26, 27);
            tblItemsCard.Margin = new Padding(0);
            tblItemsCard.Name = "tblItemsCard";
            tblItemsCard.RowCount = 3;
            tblItemsCard.RowStyles.Add(new RowStyle());
            tblItemsCard.RowStyles.Add(new RowStyle());
            tblItemsCard.RowStyles.Add(new RowStyle());
            tblItemsCard.Size = new Size(730, 89);
            tblItemsCard.TabIndex = 0;
            // 
            // tblItemsHeader
            // 
            tblItemsHeader.AutoSize = true;
            tblItemsHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblItemsHeader.BackColor = Color.White;
            tblItemsHeader.ColumnCount = 3;
            tblItemsHeader.ColumnStyles.Add(new ColumnStyle());
            tblItemsHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblItemsHeader.ColumnStyles.Add(new ColumnStyle());
            tblItemsHeader.Controls.Add(pnlItemsAccentBar, 0, 0);
            tblItemsHeader.Controls.Add(lblProductListTitle, 1, 0);
            tblItemsHeader.Controls.Add(btnClearCart, 2, 0);
            tblItemsHeader.Dock = DockStyle.Fill;
            tblItemsHeader.Location = new Point(0, 0);
            tblItemsHeader.Margin = new Padding(0);
            tblItemsHeader.Name = "tblItemsHeader";
            tblItemsHeader.RowCount = 1;
            tblItemsHeader.RowStyles.Add(new RowStyle());
            tblItemsHeader.Size = new Size(730, 50);
            tblItemsHeader.TabIndex = 0;
            // 
            // pnlItemsAccentBar
            // 
            pnlItemsAccentBar.Anchor = AnchorStyles.Left;
            pnlItemsAccentBar.BackColor = Color.FromArgb(44, 24, 16);
            pnlItemsAccentBar.BorderColor = Color.FromArgb(220, 229, 225);
            pnlItemsAccentBar.BorderThickness = 0F;
            pnlItemsAccentBar.CardBackColor = Color.FromArgb(44, 24, 16);
            pnlItemsAccentBar.CornerRadius = 3;
            pnlItemsAccentBar.Location = new Point(0, 7);
            pnlItemsAccentBar.Margin = new Padding(0, 0, 14, 0);
            pnlItemsAccentBar.Name = "pnlItemsAccentBar";
            pnlItemsAccentBar.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlItemsAccentBar.Size = new Size(7, 35);
            pnlItemsAccentBar.TabIndex = 0;
            // 
            // lblProductListTitle
            // 
            lblProductListTitle.Anchor = AnchorStyles.Left;
            lblProductListTitle.AutoSize = true;
            lblProductListTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblProductListTitle.ForeColor = Color.FromArgb(38, 22, 16);
            lblProductListTitle.Location = new Point(21, 11);
            lblProductListTitle.Margin = new Padding(0);
            lblProductListTitle.Name = "lblProductListTitle";
            lblProductListTitle.Size = new Size(229, 28);
            lblProductListTitle.TabIndex = 1;
            lblProductListTitle.Text = "MÓN ĂN ĐÃ CHỌN (0)";
            // 
            // btnClearCart
            // 
            btnClearCart.Anchor = AnchorStyles.Right;
            btnClearCart.BorderColor = Color.Transparent;
            btnClearCart.CornerRadius = 9;
            btnClearCart.Cursor = Cursors.Hand;
            btnClearCart.DisabledBackColor = Color.FromArgb(221, 213, 202);
            btnClearCart.DisabledForeColor = Color.FromArgb(130, 117, 107);
            btnClearCart.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnClearCart.ForeColor = Color.FromArgb(180, 60, 46);
            btnClearCart.GradientEndColor = Color.Empty;
            btnClearCart.HoverBackColor = Color.FromArgb(250, 227, 223);
            btnClearCart.HoverGradientEndColor = Color.Empty;
            btnClearCart.Location = new Point(599, 0);
            btnClearCart.Margin = new Padding(0);
            btnClearCart.MinimumSize = new Size(131, 50);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.NormalBackColor = Color.FromArgb(253, 242, 240);
            btnClearCart.Padding = new Padding(16, 7, 16, 7);
            btnClearCart.PressedBackColor = Color.FromArgb(244, 208, 202);
            btnClearCart.Size = new Size(131, 50);
            btnClearCart.TabIndex = 2;
            btnClearCart.Text = "Xóa tất cả";
            btnClearCart.Click += btnClearCart_Click;
            // 
            // pnlItemsDivider
            // 
            pnlItemsDivider.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlItemsDivider.BackColor = Color.FromArgb(234, 229, 221);
            pnlItemsDivider.Location = new Point(0, 67);
            pnlItemsDivider.Margin = new Padding(0, 17, 0, 20);
            pnlItemsDivider.MaximumSize = new Size(0, 3);
            pnlItemsDivider.MinimumSize = new Size(0, 2);
            pnlItemsDivider.Name = "pnlItemsDivider";
            pnlItemsDivider.Size = new Size(730, 2);
            pnlItemsDivider.TabIndex = 1;
            // 
            // tblCartItems
            // 
            tblCartItems.AutoSize = true;
            tblCartItems.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblCartItems.BackColor = Color.White;
            tblCartItems.ColumnCount = 1;
            tblCartItems.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblCartItems.Dock = DockStyle.Fill;
            tblCartItems.Location = new Point(0, 89);
            tblCartItems.Margin = new Padding(0);
            tblCartItems.Name = "tblCartItems";
            tblCartItems.RowCount = 1;
            tblCartItems.RowStyles.Add(new RowStyle());
            tblCartItems.Size = new Size(730, 1);
            tblCartItems.TabIndex = 2;
            // 
            // pnlRightColumn
            // 
            pnlRightColumn.BackColor = Color.FromArgb(239, 236, 230);
            pnlRightColumn.Controls.Add(pnlShippingScroll);
            pnlRightColumn.Controls.Add(pnlRightSpacer);
            pnlRightColumn.Controls.Add(pnlSummaryCard);
            pnlRightColumn.Dock = DockStyle.Fill;
            pnlRightColumn.Location = new Point(813, 0);
            pnlRightColumn.Margin = new Padding(14, 0, 0, 0);
            pnlRightColumn.Name = "pnlRightColumn";
            pnlRightColumn.Size = new Size(519, 776);
            pnlRightColumn.TabIndex = 1;
            // 
            // pnlShippingScroll
            // 
            pnlShippingScroll.AutoScroll = true;
            pnlShippingScroll.BackColor = Color.FromArgb(239, 236, 230);
            pnlShippingScroll.Controls.Add(pnlShippingCard);
            pnlShippingScroll.Dock = DockStyle.Fill;
            pnlShippingScroll.Location = new Point(0, 0);
            pnlShippingScroll.Margin = new Padding(0);
            pnlShippingScroll.Name = "pnlShippingScroll";
            pnlShippingScroll.Size = new Size(519, 400);
            pnlShippingScroll.TabIndex = 0;
            // 
            // pnlShippingCard
            // 
            pnlShippingCard.AutoSize = true;
            pnlShippingCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlShippingCard.BackColor = Color.White;
            pnlShippingCard.BorderColor = Color.FromArgb(228, 221, 211);
            pnlShippingCard.Controls.Add(tblShippingCard);
            pnlShippingCard.CornerRadius = 16;
            pnlShippingCard.Dock = DockStyle.Top;
            pnlShippingCard.Location = new Point(0, 0);
            pnlShippingCard.Margin = new Padding(0);
            pnlShippingCard.Name = "pnlShippingCard";
            pnlShippingCard.Padding = new Padding(23, 20, 23, 20);
            pnlShippingCard.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlShippingCard.Size = new Size(519, 391);
            pnlShippingCard.TabIndex = 0;
            // 
            // tblShippingCard
            // 
            tblShippingCard.AutoSize = true;
            tblShippingCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblShippingCard.BackColor = Color.White;
            tblShippingCard.ColumnCount = 1;
            tblShippingCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblShippingCard.Controls.Add(tblShippingHeader, 0, 0);
            tblShippingCard.Controls.Add(pnlShippingDivider, 0, 1);
            tblShippingCard.Controls.Add(tblShipping, 0, 2);
            tblShippingCard.Dock = DockStyle.Top;
            tblShippingCard.Location = new Point(23, 20);
            tblShippingCard.Margin = new Padding(0);
            tblShippingCard.Name = "tblShippingCard";
            tblShippingCard.RowCount = 3;
            tblShippingCard.RowStyles.Add(new RowStyle());
            tblShippingCard.RowStyles.Add(new RowStyle());
            tblShippingCard.RowStyles.Add(new RowStyle());
            tblShippingCard.Size = new Size(473, 351);
            tblShippingCard.TabIndex = 0;
            // 
            // tblShippingHeader
            // 
            tblShippingHeader.AutoSize = true;
            tblShippingHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblShippingHeader.BackColor = Color.White;
            tblShippingHeader.ColumnCount = 2;
            tblShippingHeader.ColumnStyles.Add(new ColumnStyle());
            tblShippingHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblShippingHeader.Controls.Add(pnlShippingAccentBar, 0, 0);
            tblShippingHeader.Controls.Add(lblShippingTitle, 1, 0);
            tblShippingHeader.Dock = DockStyle.Fill;
            tblShippingHeader.Location = new Point(0, 0);
            tblShippingHeader.Margin = new Padding(0);
            tblShippingHeader.Name = "tblShippingHeader";
            tblShippingHeader.RowCount = 1;
            tblShippingHeader.RowStyles.Add(new RowStyle());
            tblShippingHeader.Size = new Size(473, 33);
            tblShippingHeader.TabIndex = 0;
            // 
            // pnlShippingAccentBar
            // 
            pnlShippingAccentBar.Anchor = AnchorStyles.Left;
            pnlShippingAccentBar.BackColor = Color.FromArgb(140, 90, 60);
            pnlShippingAccentBar.BorderColor = Color.FromArgb(220, 229, 225);
            pnlShippingAccentBar.BorderThickness = 0F;
            pnlShippingAccentBar.CardBackColor = Color.FromArgb(140, 90, 60);
            pnlShippingAccentBar.CornerRadius = 3;
            pnlShippingAccentBar.Location = new Point(0, 0);
            pnlShippingAccentBar.Margin = new Padding(0, 0, 14, 0);
            pnlShippingAccentBar.Name = "pnlShippingAccentBar";
            pnlShippingAccentBar.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlShippingAccentBar.Size = new Size(7, 33);
            pnlShippingAccentBar.TabIndex = 0;
            // 
            // lblShippingTitle
            // 
            lblShippingTitle.Anchor = AnchorStyles.Left;
            lblShippingTitle.AutoSize = true;
            lblShippingTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblShippingTitle.ForeColor = Color.FromArgb(38, 22, 16);
            lblShippingTitle.Location = new Point(21, 2);
            lblShippingTitle.Margin = new Padding(0);
            lblShippingTitle.Name = "lblShippingTitle";
            lblShippingTitle.Size = new Size(244, 28);
            lblShippingTitle.TabIndex = 1;
            lblShippingTitle.Text = "THÔNG TIN GIAO HÀNG";
            // 
            // pnlShippingDivider
            // 
            pnlShippingDivider.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlShippingDivider.BackColor = Color.FromArgb(234, 229, 221);
            pnlShippingDivider.Location = new Point(0, 46);
            pnlShippingDivider.Margin = new Padding(0, 13, 0, 13);
            pnlShippingDivider.MaximumSize = new Size(0, 3);
            pnlShippingDivider.MinimumSize = new Size(0, 2);
            pnlShippingDivider.Name = "pnlShippingDivider";
            pnlShippingDivider.Size = new Size(473, 2);
            pnlShippingDivider.TabIndex = 1;
            // 
            // tblShipping
            // 
            tblShipping.AutoSize = true;
            tblShipping.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblShipping.BackColor = Color.White;
            tblShipping.ColumnCount = 2;
            tblShipping.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblShipping.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblShipping.Controls.Add(lblReceiver, 0, 0);
            tblShipping.Controls.Add(lblPhone, 1, 0);
            tblShipping.Controls.Add(txtReceiver, 0, 1);
            tblShipping.Controls.Add(txtPhone, 1, 1);
            tblShipping.Controls.Add(lblAddress, 0, 2);
            tblShipping.Controls.Add(txtAddress, 0, 3);
            tblShipping.Controls.Add(lblNote, 0, 4);
            tblShipping.Controls.Add(txtNote, 0, 5);
            tblShipping.Dock = DockStyle.Top;
            tblShipping.Location = new Point(0, 61);
            tblShipping.Margin = new Padding(0);
            tblShipping.Name = "tblShipping";
            tblShipping.RowCount = 6;
            tblShipping.RowStyles.Add(new RowStyle());
            tblShipping.RowStyles.Add(new RowStyle());
            tblShipping.RowStyles.Add(new RowStyle());
            tblShipping.RowStyles.Add(new RowStyle());
            tblShipping.RowStyles.Add(new RowStyle());
            tblShipping.RowStyles.Add(new RowStyle());
            tblShipping.Size = new Size(473, 290);
            tblShipping.TabIndex = 2;
            // 
            // lblReceiver
            // 
            lblReceiver.AutoSize = true;
            lblReceiver.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblReceiver.ForeColor = Color.FromArgb(92, 74, 64);
            lblReceiver.Location = new Point(0, 0);
            lblReceiver.Margin = new Padding(0, 0, 9, 7);
            lblReceiver.Name = "lblReceiver";
            lblReceiver.Size = new Size(147, 23);
            lblReceiver.TabIndex = 0;
            lblReceiver.Text = "Tên người nhận *";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblPhone.ForeColor = Color.FromArgb(92, 74, 64);
            lblPhone.Location = new Point(245, 0);
            lblPhone.Margin = new Padding(9, 0, 0, 7);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(129, 23);
            lblPhone.TabIndex = 1;
            lblPhone.Text = "Số điện thoại *";
            // 
            // txtReceiver
            // 
            txtReceiver.BackColor = Color.FromArgb(250, 248, 245);
            txtReceiver.BorderColor = Color.FromArgb(221, 213, 202);
            txtReceiver.BorderThickness = 1.2F;
            txtReceiver.CardBackColor = Color.FromArgb(250, 248, 245);
            txtReceiver.CornerRadius = 10;
            txtReceiver.DefaultBorderColor = Color.FromArgb(221, 213, 202);
            txtReceiver.Dock = DockStyle.Fill;
            txtReceiver.FocusBorderColor = Color.FromArgb(44, 24, 16);
            txtReceiver.Font = new Font("Segoe UI", 9.2F);
            txtReceiver.Location = new Point(0, 30);
            txtReceiver.Margin = new Padding(0, 0, 9, 12);
            txtReceiver.MinimumSize = new Size(6, 53);
            txtReceiver.Name = "txtReceiver";
            txtReceiver.Padding = new Padding(14, 10, 14, 10);
            txtReceiver.PlaceholderText = "Nhập họ và tên...";
            txtReceiver.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtReceiver.Size = new Size(227, 53);
            txtReceiver.TabIndex = 2;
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
            txtPhone.Location = new Point(245, 30);
            txtPhone.Margin = new Padding(9, 0, 0, 12);
            txtPhone.MinimumSize = new Size(6, 53);
            txtPhone.Name = "txtPhone";
            txtPhone.Padding = new Padding(14, 10, 14, 10);
            txtPhone.PlaceholderText = "VD: 0901234567";
            txtPhone.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtPhone.Size = new Size(228, 53);
            txtPhone.TabIndex = 3;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            tblShipping.SetColumnSpan(lblAddress, 2);
            lblAddress.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblAddress.ForeColor = Color.FromArgb(92, 74, 64);
            lblAddress.Location = new Point(0, 95);
            lblAddress.Margin = new Padding(0, 0, 0, 7);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(163, 23);
            lblAddress.TabIndex = 4;
            lblAddress.Text = "Địa chỉ giao hàng *";
            // 
            // txtAddress
            // 
            txtAddress.BackColor = Color.FromArgb(250, 248, 245);
            txtAddress.BorderColor = Color.FromArgb(221, 213, 202);
            txtAddress.BorderThickness = 1.2F;
            txtAddress.CardBackColor = Color.FromArgb(250, 248, 245);
            tblShipping.SetColumnSpan(txtAddress, 2);
            txtAddress.CornerRadius = 10;
            txtAddress.DefaultBorderColor = Color.FromArgb(221, 213, 202);
            txtAddress.Dock = DockStyle.Fill;
            txtAddress.FocusBorderColor = Color.FromArgb(44, 24, 16);
            txtAddress.Font = new Font("Segoe UI", 9.2F);
            txtAddress.Location = new Point(0, 125);
            txtAddress.Margin = new Padding(0, 0, 0, 12);
            txtAddress.MinimumSize = new Size(6, 63);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Padding = new Padding(14, 10, 14, 10);
            txtAddress.PlaceholderText = "Số nhà, tên đường, phường/xã, quận/huyện...";
            txtAddress.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtAddress.Size = new Size(473, 63);
            txtAddress.TabIndex = 5;
            // 
            // lblNote
            // 
            lblNote.AutoSize = true;
            tblShipping.SetColumnSpan(lblNote, 2);
            lblNote.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblNote.ForeColor = Color.FromArgb(92, 74, 64);
            lblNote.Location = new Point(0, 200);
            lblNote.Margin = new Padding(0, 0, 0, 7);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(210, 23);
            lblNote.TabIndex = 6;
            lblNote.Text = "Ghi chú cho quán / tài xế";
            // 
            // txtNote
            // 
            txtNote.BackColor = Color.FromArgb(250, 248, 245);
            txtNote.BorderColor = Color.FromArgb(221, 213, 202);
            txtNote.BorderThickness = 1.2F;
            txtNote.CardBackColor = Color.FromArgb(250, 248, 245);
            tblShipping.SetColumnSpan(txtNote, 2);
            txtNote.CornerRadius = 10;
            txtNote.DefaultBorderColor = Color.FromArgb(221, 213, 202);
            txtNote.Dock = DockStyle.Fill;
            txtNote.FocusBorderColor = Color.FromArgb(44, 24, 16);
            txtNote.Font = new Font("Segoe UI", 9.2F);
            txtNote.Location = new Point(0, 230);
            txtNote.Margin = new Padding(0, 0, 0, 3);
            txtNote.MinimumSize = new Size(6, 57);
            txtNote.Multiline = true;
            txtNote.Name = "txtNote";
            txtNote.Padding = new Padding(14, 10, 14, 10);
            txtNote.PlaceholderText = "VD: Ít cay, gọi trước khi giao...";
            txtNote.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtNote.Size = new Size(473, 57);
            txtNote.TabIndex = 7;
            // 
            // pnlRightSpacer
            // 
            pnlRightSpacer.BackColor = Color.FromArgb(239, 236, 230);
            pnlRightSpacer.Dock = DockStyle.Bottom;
            pnlRightSpacer.Location = new Point(0, 400);
            pnlRightSpacer.Margin = new Padding(0);
            pnlRightSpacer.Name = "pnlRightSpacer";
            pnlRightSpacer.Size = new Size(519, 20);
            pnlRightSpacer.TabIndex = 1;
            // 
            // pnlSummaryCard
            // 
            pnlSummaryCard.AutoSize = true;
            pnlSummaryCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlSummaryCard.BackColor = Color.White;
            pnlSummaryCard.BorderColor = Color.FromArgb(228, 221, 211);
            pnlSummaryCard.BorderThickness = 1F;
            pnlSummaryCard.CardBackColor = Color.White;
            pnlSummaryCard.Controls.Add(btnCheckout);
            pnlSummaryCard.Controls.Add(pnlGrandTotalRow);
            pnlSummaryCard.Controls.Add(pnlSummaryDividerWrap);
            pnlSummaryCard.Controls.Add(pnlShipRow);
            pnlSummaryCard.Controls.Add(pnlSubTotalRow);
            pnlSummaryCard.Controls.Add(pnlDeliveryTip);
            pnlSummaryCard.Controls.Add(tblSummaryHeader);
            pnlSummaryCard.CornerRadius = 16;
            pnlSummaryCard.Dock = DockStyle.Bottom;
            pnlSummaryCard.DrawShadow = false;
            pnlSummaryCard.Location = new Point(0, 420);
            pnlSummaryCard.Margin = new Padding(0);
            pnlSummaryCard.Name = "pnlSummaryCard";
            pnlSummaryCard.Padding = new Padding(22, 18, 22, 20);
            pnlSummaryCard.Size = new Size(519, 340);
            pnlSummaryCard.TabIndex = 2;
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
            tblSummaryHeader.Location = new Point(22, 18);
            tblSummaryHeader.Margin = new Padding(0);
            tblSummaryHeader.Name = "tblSummaryHeader";
            tblSummaryHeader.Padding = new Padding(0, 0, 0, 12);
            tblSummaryHeader.RowCount = 1;
            tblSummaryHeader.RowStyles.Add(new RowStyle());
            tblSummaryHeader.Size = new Size(473, 45);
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
            pnlSummaryAccentBar.Margin = new Padding(0, 0, 14, 0);
            pnlSummaryAccentBar.Name = "pnlSummaryAccentBar";
            pnlSummaryAccentBar.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlSummaryAccentBar.Size = new Size(7, 33);
            pnlSummaryAccentBar.TabIndex = 0;
            // 
            // lblSummaryTitle
            // 
            lblSummaryTitle.Anchor = AnchorStyles.Left;
            lblSummaryTitle.AutoSize = true;
            lblSummaryTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSummaryTitle.ForeColor = Color.FromArgb(38, 22, 16);
            lblSummaryTitle.Location = new Point(21, 2);
            lblSummaryTitle.Margin = new Padding(0);
            lblSummaryTitle.Name = "lblSummaryTitle";
            lblSummaryTitle.Size = new Size(232, 28);
            lblSummaryTitle.TabIndex = 1;
            lblSummaryTitle.Text = "CHI TIẾT THANH TOÁN";
            // 
            // pnlDeliveryTip
            // 
            pnlDeliveryTip.AutoSize = true;
            pnlDeliveryTip.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlDeliveryTip.BackColor = Color.FromArgb(247, 243, 236);
            pnlDeliveryTip.BorderColor = Color.FromArgb(220, 229, 225);
            pnlDeliveryTip.BorderThickness = 0F;
            pnlDeliveryTip.CardBackColor = Color.FromArgb(247, 243, 236);
            pnlDeliveryTip.Controls.Add(lblDeliveryTip);
            pnlDeliveryTip.CornerRadius = 10;
            pnlDeliveryTip.Dock = DockStyle.Top;
            pnlDeliveryTip.Location = new Point(22, 63);
            pnlDeliveryTip.Margin = new Padding(0);
            pnlDeliveryTip.Name = "pnlDeliveryTip";
            pnlDeliveryTip.Padding = new Padding(14, 10, 14, 10);
            pnlDeliveryTip.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlDeliveryTip.Size = new Size(473, 43);
            pnlDeliveryTip.TabIndex = 1;
            // 
            // lblDeliveryTip
            // 
            lblDeliveryTip.AutoSize = true;
            lblDeliveryTip.BackColor = Color.FromArgb(247, 243, 236);
            lblDeliveryTip.Dock = DockStyle.Fill;
            lblDeliveryTip.Font = new Font("Segoe UI", 8.4F, FontStyle.Bold);
            lblDeliveryTip.ForeColor = Color.FromArgb(92, 64, 51);
            lblDeliveryTip.Location = new Point(14, 10);
            lblDeliveryTip.Margin = new Padding(0);
            lblDeliveryTip.Name = "lblDeliveryTip";
            lblDeliveryTip.Size = new Size(297, 23);
            lblDeliveryTip.TabIndex = 0;
            lblDeliveryTip.Text = "Giao hàng tiêu chuẩn • Phí 30.000 đ";
            // 
            // pnlSubTotalRow
            // 
            pnlSubTotalRow.BackColor = Color.White;
            pnlSubTotalRow.Controls.Add(lblSubTotalValue);
            pnlSubTotalRow.Controls.Add(lblSubTotalTitle);
            pnlSubTotalRow.Dock = DockStyle.Top;
            pnlSubTotalRow.Location = new Point(22, 106);
            pnlSubTotalRow.Name = "pnlSubTotalRow";
            pnlSubTotalRow.Padding = new Padding(0, 12, 0, 4);
            pnlSubTotalRow.Size = new Size(473, 42);
            pnlSubTotalRow.TabIndex = 2;
            // 
            // lblSubTotalTitle
            // 
            lblSubTotalTitle.AutoSize = true;
            lblSubTotalTitle.Dock = DockStyle.Left;
            lblSubTotalTitle.Font = new Font("Segoe UI", 9.2F);
            lblSubTotalTitle.ForeColor = Color.FromArgb(122, 107, 98);
            lblSubTotalTitle.Location = new Point(0, 12);
            lblSubTotalTitle.Name = "lblSubTotalTitle";
            lblSubTotalTitle.Size = new Size(156, 25);
            lblSubTotalTitle.TabIndex = 0;
            lblSubTotalTitle.Text = "Tạm tính (0 món)";
            lblSubTotalTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSubTotalValue
            // 
            lblSubTotalValue.AutoSize = true;
            lblSubTotalValue.Dock = DockStyle.Right;
            lblSubTotalValue.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblSubTotalValue.ForeColor = Color.FromArgb(38, 22, 16);
            lblSubTotalValue.Location = new Point(433, 12);
            lblSubTotalValue.Name = "lblSubTotalValue";
            lblSubTotalValue.Size = new Size(40, 25);
            lblSubTotalValue.TabIndex = 1;
            lblSubTotalValue.Text = "0 đ";
            lblSubTotalValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlShipRow
            // 
            pnlShipRow.BackColor = Color.White;
            pnlShipRow.Controls.Add(lblShipValue);
            pnlShipRow.Controls.Add(lblShipTitle);
            pnlShipRow.Dock = DockStyle.Top;
            pnlShipRow.Location = new Point(22, 148);
            pnlShipRow.Name = "pnlShipRow";
            pnlShipRow.Padding = new Padding(0, 4, 0, 8);
            pnlShipRow.Size = new Size(473, 38);
            pnlShipRow.TabIndex = 3;
            // 
            // lblShipTitle
            // 
            lblShipTitle.AutoSize = true;
            lblShipTitle.Dock = DockStyle.Left;
            lblShipTitle.Font = new Font("Segoe UI", 9.2F);
            lblShipTitle.ForeColor = Color.FromArgb(122, 107, 98);
            lblShipTitle.Location = new Point(0, 4);
            lblShipTitle.Name = "lblShipTitle";
            lblShipTitle.Size = new Size(129, 25);
            lblShipTitle.TabIndex = 0;
            lblShipTitle.Text = "Phí giao hàng";
            lblShipTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblShipValue
            // 
            lblShipValue.AutoSize = true;
            lblShipValue.Dock = DockStyle.Right;
            lblShipValue.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblShipValue.ForeColor = Color.FromArgb(111, 68, 43);
            lblShipValue.Location = new Point(433, 4);
            lblShipValue.Name = "lblShipValue";
            lblShipValue.Size = new Size(40, 25);
            lblShipValue.TabIndex = 1;
            lblShipValue.Text = "0 đ";
            lblShipValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlSummaryDividerWrap
            // 
            pnlSummaryDividerWrap.BackColor = Color.White;
            pnlSummaryDividerWrap.Controls.Add(pnlSummaryDivider);
            pnlSummaryDividerWrap.Dock = DockStyle.Top;
            pnlSummaryDividerWrap.Location = new Point(22, 186);
            pnlSummaryDividerWrap.Name = "pnlSummaryDividerWrap";
            pnlSummaryDividerWrap.Padding = new Padding(0, 6, 0, 8);
            pnlSummaryDividerWrap.Size = new Size(473, 16);
            pnlSummaryDividerWrap.TabIndex = 4;
            // 
            // pnlSummaryDivider
            // 
            pnlSummaryDivider.BackColor = Color.FromArgb(234, 229, 221);
            pnlSummaryDivider.Dock = DockStyle.Top;
            pnlSummaryDivider.Location = new Point(0, 6);
            pnlSummaryDivider.Name = "pnlSummaryDivider";
            pnlSummaryDivider.Size = new Size(473, 2);
            pnlSummaryDivider.TabIndex = 0;
            // 
            // pnlGrandTotalRow
            // 
            pnlGrandTotalRow.BackColor = Color.White;
            pnlGrandTotalRow.Controls.Add(lblGrandTotalValue);
            pnlGrandTotalRow.Controls.Add(lblGrandTotalTitle);
            pnlGrandTotalRow.Dock = DockStyle.Top;
            pnlGrandTotalRow.Location = new Point(22, 202);
            pnlGrandTotalRow.Name = "pnlGrandTotalRow";
            pnlGrandTotalRow.Padding = new Padding(0, 2, 0, 14);
            pnlGrandTotalRow.Size = new Size(473, 54);
            pnlGrandTotalRow.TabIndex = 5;
            // 
            // lblGrandTotalTitle
            // 
            lblGrandTotalTitle.AutoSize = true;
            lblGrandTotalTitle.Dock = DockStyle.Left;
            lblGrandTotalTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblGrandTotalTitle.ForeColor = Color.FromArgb(38, 22, 16);
            lblGrandTotalTitle.Location = new Point(0, 2);
            lblGrandTotalTitle.Name = "lblGrandTotalTitle";
            lblGrandTotalTitle.Size = new Size(179, 38);
            lblGrandTotalTitle.TabIndex = 0;
            lblGrandTotalTitle.Text = "Tổng thanh toán";
            lblGrandTotalTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblGrandTotalValue
            // 
            lblGrandTotalValue.AutoSize = true;
            lblGrandTotalValue.Dock = DockStyle.Right;
            lblGrandTotalValue.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblGrandTotalValue.ForeColor = Color.FromArgb(44, 24, 16);
            lblGrandTotalValue.Location = new Point(416, 2);
            lblGrandTotalValue.Name = "lblGrandTotalValue";
            lblGrandTotalValue.Size = new Size(57, 38);
            lblGrandTotalValue.TabIndex = 1;
            lblGrandTotalValue.Text = "0 đ";
            lblGrandTotalValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCheckout
            // 
            btnCheckout.BorderColor = Color.Transparent;
            btnCheckout.CornerRadius = 21;
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.DisabledBackColor = Color.FromArgb(221, 213, 202);
            btnCheckout.DisabledForeColor = Color.FromArgb(130, 117, 107);
            btnCheckout.Dock = DockStyle.Top;
            btnCheckout.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.FromArgb(250, 246, 240);
            btnCheckout.GradientEndColor = Color.FromArgb(68, 39, 27);
            btnCheckout.HoverBackColor = Color.FromArgb(62, 35, 24);
            btnCheckout.HoverGradientEndColor = Color.FromArgb(92, 54, 38);
            btnCheckout.Location = new Point(22, 256);
            btnCheckout.Margin = new Padding(0);
            btnCheckout.MinimumSize = new Size(200, 62);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.NormalBackColor = Color.FromArgb(44, 24, 16);
            btnCheckout.PressedBackColor = Color.FromArgb(28, 15, 10);
            btnCheckout.Size = new Size(473, 62);
            btnCheckout.TabIndex = 6;
            btnCheckout.Text = "THANH TOÁN  →";
            btnCheckout.Click += btnCheckout_Click;
            // 
            // CartForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(239, 236, 230);
            ClientSize = new Size(1340, 860);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeaderBorder);
            Controls.Add(pnlHeader);
            DoubleBuffered = true;
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1020, 680);
            Name = "CartForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Giỏ hàng - Foododer";
            Load += CartForm_Load;
            Resize += CartForm_Resize;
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
            pnlItemsCard.ResumeLayout(false);
            pnlItemsCard.PerformLayout();
            tblItemsCard.ResumeLayout(false);
            tblItemsCard.PerformLayout();
            tblItemsHeader.ResumeLayout(false);
            tblItemsHeader.PerformLayout();
            pnlRightColumn.ResumeLayout(false);
            pnlRightColumn.PerformLayout();
            pnlShippingScroll.ResumeLayout(false);
            pnlShippingScroll.PerformLayout();
            pnlShippingCard.ResumeLayout(false);
            pnlShippingCard.PerformLayout();
            tblShippingCard.ResumeLayout(false);
            tblShippingCard.PerformLayout();
            tblShippingHeader.ResumeLayout(false);
            tblShippingHeader.PerformLayout();
            tblShipping.ResumeLayout(false);
            tblShipping.PerformLayout();
            pnlSummaryCard.ResumeLayout(false);
            pnlSummaryCard.PerformLayout();
            tblSummaryHeader.ResumeLayout(false);
            tblSummaryHeader.PerformLayout();
            pnlDeliveryTip.ResumeLayout(false);
            pnlDeliveryTip.PerformLayout();
            pnlSubTotalRow.ResumeLayout(false);
            pnlSubTotalRow.PerformLayout();
            pnlShipRow.ResumeLayout(false);
            pnlShipRow.PerformLayout();
            pnlSummaryDividerWrap.ResumeLayout(false);
            pnlGrandTotalRow.ResumeLayout(false);
            pnlGrandTotalRow.PerformLayout();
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
        private RoundedButton btnAddSample;
        private Panel pnlHeaderBorder;
        private Panel pnlBody;
        private BufferedTableLayoutPanel tblMainContent;
        private Panel pnlLeftScroll;
        private RoundedPanel pnlItemsCard;
        private BufferedTableLayoutPanel tblItemsCard;
        private BufferedTableLayoutPanel tblItemsHeader;
        private RoundedPanel pnlItemsAccentBar;
        private Label lblProductListTitle;
        private RoundedButton btnClearCart;
        private Panel pnlItemsDivider;
        private BufferedTableLayoutPanel tblCartItems;
        private Panel pnlRightColumn;
        private Panel pnlShippingScroll;
        private RoundedPanel pnlShippingCard;
        private BufferedTableLayoutPanel tblShippingCard;
        private BufferedTableLayoutPanel tblShippingHeader;
        private RoundedPanel pnlShippingAccentBar;
        private Label lblShippingTitle;
        private Panel pnlShippingDivider;
        private BufferedTableLayoutPanel tblShipping;
        private Label lblReceiver;
        private Label lblPhone;
        private ModernInputBox txtReceiver;
        private ModernInputBox txtPhone;
        private Label lblAddress;
        private ModernInputBox txtAddress;
        private Label lblNote;
        private ModernInputBox txtNote;
        private Panel pnlRightSpacer;
        private RoundedPanel pnlSummaryCard;
        private BufferedTableLayoutPanel tblSummaryHeader;
        private RoundedPanel pnlSummaryAccentBar;
        private Label lblSummaryTitle;
        private RoundedPanel pnlDeliveryTip;
        private Label lblDeliveryTip;
        private Panel pnlSubTotalRow;
        private Label lblSubTotalTitle;
        private Label lblSubTotalValue;
        private Panel pnlShipRow;
        private Label lblShipTitle;
        private Label lblShipValue;
        private Panel pnlSummaryDividerWrap;
        private Panel pnlSummaryDivider;
        private Panel pnlGrandTotalRow;
        private Label lblGrandTotalTitle;
        private Label lblGrandTotalValue;
        private RoundedButton btnCheckout;
    }
}
