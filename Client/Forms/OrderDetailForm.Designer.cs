using Client.Controls;

namespace Client.Forms
{
    partial class OrderDetailForm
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
            btnClose = new RoundedButton();
            tblHeaderTitleStack = new BufferedTableLayoutPanel();
            lblTitle = new Label();
            lblOrderMeta = new Label();
            pnlStatusBadge = new RoundedPanel();
            lblStatus = new Label();
            pnlHeaderBorder = new Panel();
            pnlBody = new Panel();
            tblMainContent = new BufferedTableLayoutPanel();
            pnlLeftScroll = new Panel();
            pnlItemsCard = new RoundedPanel();
            tblItemsCard = new BufferedTableLayoutPanel();
            tblItemsHeader = new BufferedTableLayoutPanel();
            pnlItemsAccentBar = new RoundedPanel();
            lblItemsTitle = new Label();
            pnlItemsDivider = new Panel();
            tblOrderItems = new BufferedTableLayoutPanel();
            pnlRightColumn = new Panel();
            pnlCustomerScroll = new Panel();
            pnlCustomerCard = new RoundedPanel();
            tblCustomerCard = new BufferedTableLayoutPanel();
            tblCustomerHeader = new BufferedTableLayoutPanel();
            pnlCustomerAccentBar = new RoundedPanel();
            lblCustomerTitle = new Label();
            pnlCustomerDivider = new Panel();
            tblCustomerInfo = new BufferedTableLayoutPanel();
            lblCustomerNameTitle = new Label();
            lblCustomerName = new Label();
            lblPhoneTitle = new Label();
            lblPhone = new Label();
            lblAddressTitle = new Label();
            lblAddress = new Label();
            lblNoteTitle = new Label();
            lblNote = new Label();
            pnlRightSpacer = new Panel();
            pnlSummaryCard = new RoundedPanel();
            tblSummaryCard = new BufferedTableLayoutPanel();
            tblSummaryHeader = new BufferedTableLayoutPanel();
            pnlSummaryAccentBar = new RoundedPanel();
            lblSummaryTitle = new Label();
            tblBreakdown = new BufferedTableLayoutPanel();
            lblSubTotalTitle = new Label();
            lblSubTotal = new Label();
            lblShippingFeeTitle = new Label();
            lblShippingFee = new Label();
            pnlSummaryDivider = new Panel();
            lblTotalAmountTitle = new Label();
            lblTotalAmount = new Label();
            btnCloseBottom = new RoundedButton();

            pnlHeader.SuspendLayout();
            tblHeader.SuspendLayout();
            tblHeaderTitleStack.SuspendLayout();
            pnlStatusBadge.SuspendLayout();
            pnlBody.SuspendLayout();
            tblMainContent.SuspendLayout();
            pnlLeftScroll.SuspendLayout();
            pnlItemsCard.SuspendLayout();
            tblItemsCard.SuspendLayout();
            tblItemsHeader.SuspendLayout();
            pnlRightColumn.SuspendLayout();
            pnlCustomerScroll.SuspendLayout();
            pnlCustomerCard.SuspendLayout();
            tblCustomerCard.SuspendLayout();
            tblCustomerHeader.SuspendLayout();
            tblCustomerInfo.SuspendLayout();
            pnlSummaryCard.SuspendLayout();
            tblSummaryCard.SuspendLayout();
            tblSummaryHeader.SuspendLayout();
            tblBreakdown.SuspendLayout();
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
            pnlHeader.Padding = new Padding(24, 12, 24, 12);
            pnlHeader.Size = new Size(920, 64);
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
            tblHeader.Controls.Add(btnClose, 0, 0);
            tblHeader.Controls.Add(tblHeaderTitleStack, 1, 0);
            tblHeader.Controls.Add(pnlStatusBadge, 2, 0);
            tblHeader.Dock = DockStyle.Fill;
            tblHeader.Location = new Point(24, 12);
            tblHeader.Margin = new Padding(0);
            tblHeader.Name = "tblHeader";
            tblHeader.RowCount = 1;
            tblHeader.RowStyles.Add(new RowStyle());
            tblHeader.Size = new Size(872, 40);
            tblHeader.TabIndex = 0;

            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Left;
            btnClose.AutoSize = true;
            btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnClose.BorderThickness = 0F;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(44, 24, 16);
            btnClose.HoverBackColor = Color.FromArgb(230, 222, 211);
            btnClose.Location = new Point(0, 2);
            btnClose.Margin = new Padding(0, 0, 14, 0);
            btnClose.MinimumSize = new Size(96, 36);
            btnClose.Name = "btnClose";
            btnClose.NormalBackColor = Color.FromArgb(241, 236, 228);
            btnClose.Padding = new Padding(14, 6, 14, 6);
            btnClose.PillShape = true;
            btnClose.PressedBackColor = Color.FromArgb(218, 208, 194);
            btnClose.Size = new Size(96, 36);
            btnClose.TabIndex = 0;
            btnClose.Text = "← Đóng";
            btnClose.Click += btnClose_Click;

            // 
            // tblHeaderTitleStack
            // 
            tblHeaderTitleStack.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tblHeaderTitleStack.AutoSize = true;
            tblHeaderTitleStack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblHeaderTitleStack.BackColor = Color.FromArgb(250, 248, 245);
            tblHeaderTitleStack.ColumnCount = 1;
            tblHeaderTitleStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblHeaderTitleStack.Controls.Add(lblTitle, 0, 0);
            tblHeaderTitleStack.Controls.Add(lblOrderMeta, 0, 1);
            tblHeaderTitleStack.Location = new Point(110, 0);
            tblHeaderTitleStack.Margin = new Padding(0, 0, 12, 0);
            tblHeaderTitleStack.Name = "tblHeaderTitleStack";
            tblHeaderTitleStack.RowCount = 2;
            tblHeaderTitleStack.RowStyles.Add(new RowStyle());
            tblHeaderTitleStack.RowStyles.Add(new RowStyle());
            tblHeaderTitleStack.Size = new Size(600, 40);
            tblHeaderTitleStack.TabIndex = 1;

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(38, 22, 16);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Margin = new Padding(0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(184, 24);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "CHI TIẾT ĐƠN HÀNG";

            // 
            // lblOrderMeta
            // 
            lblOrderMeta.AutoEllipsis = true;
            lblOrderMeta.AutoSize = false;
            lblOrderMeta.Dock = DockStyle.Top;
            lblOrderMeta.Font = new Font("Segoe UI", 8.5F);
            lblOrderMeta.ForeColor = Color.FromArgb(125, 110, 101);
            lblOrderMeta.Location = new Point(0, 24);
            lblOrderMeta.Margin = new Padding(0, 1, 0, 0);
            lblOrderMeta.Name = "lblOrderMeta";
            lblOrderMeta.Size = new Size(600, 16);
            lblOrderMeta.TabIndex = 1;
            lblOrderMeta.Text = "Mã đơn: ... • Ngày đặt: ...";

            // 
            // pnlStatusBadge
            // 
            pnlStatusBadge.Anchor = AnchorStyles.Right;
            pnlStatusBadge.AutoSize = true;
            pnlStatusBadge.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlStatusBadge.BorderThickness = 0F;
            pnlStatusBadge.CardBackColor = Color.FromArgb(245, 230, 211);
            pnlStatusBadge.Controls.Add(lblStatus);
            pnlStatusBadge.CornerRadius = 14;
            pnlStatusBadge.Location = new Point(740, 6);
            pnlStatusBadge.Margin = new Padding(0);
            pnlStatusBadge.Name = "pnlStatusBadge";
            pnlStatusBadge.Padding = new Padding(14, 6, 14, 6);
            pnlStatusBadge.Size = new Size(132, 28);
            pnlStatusBadge.TabIndex = 2;

            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.FromArgb(245, 230, 211);
            lblStatus.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(124, 71, 34);
            lblStatus.Location = new Point(14, 6);
            lblStatus.Margin = new Padding(0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(104, 15);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Đang tải...";

            // 
            // pnlHeaderBorder
            // 
            pnlHeaderBorder.BackColor = Color.FromArgb(224, 217, 207);
            pnlHeaderBorder.Dock = DockStyle.Top;
            pnlHeaderBorder.Location = new Point(0, 64);
            pnlHeaderBorder.Margin = new Padding(0);
            pnlHeaderBorder.Name = "pnlHeaderBorder";
            pnlHeaderBorder.Size = new Size(920, 1);
            pnlHeaderBorder.TabIndex = 1;

            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(239, 236, 230);
            pnlBody.Controls.Add(tblMainContent);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 65);
            pnlBody.Margin = new Padding(0);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(24, 16, 24, 16);
            pnlBody.Size = new Size(920, 475);
            pnlBody.TabIndex = 2;

            // 
            // tblMainContent
            // 
            tblMainContent.BackColor = Color.FromArgb(239, 236, 230);
            tblMainContent.ColumnCount = 2;
            tblMainContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tblMainContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tblMainContent.Controls.Add(pnlLeftScroll, 0, 0);
            tblMainContent.Controls.Add(pnlRightColumn, 1, 0);
            tblMainContent.Dock = DockStyle.Fill;
            tblMainContent.Location = new Point(24, 16);
            tblMainContent.Margin = new Padding(0);
            tblMainContent.Name = "tblMainContent";
            tblMainContent.RowCount = 1;
            tblMainContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMainContent.Size = new Size(872, 443);
            tblMainContent.TabIndex = 0;

            // 
            // pnlLeftScroll
            // 
            pnlLeftScroll.AutoScroll = true;
            pnlLeftScroll.BackColor = Color.FromArgb(239, 236, 230);
            pnlLeftScroll.Controls.Add(pnlItemsCard);
            pnlLeftScroll.Dock = DockStyle.Fill;
            pnlLeftScroll.Location = new Point(0, 0);
            pnlLeftScroll.Margin = new Padding(0, 0, 10, 0);
            pnlLeftScroll.Name = "pnlLeftScroll";
            pnlLeftScroll.Padding = new Padding(0, 0, 2, 4);
            pnlLeftScroll.Size = new Size(495, 443);
            pnlLeftScroll.TabIndex = 0;

            // 
            // pnlItemsCard
            // 
            pnlItemsCard.AutoSize = true;
            pnlItemsCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlItemsCard.BorderColor = Color.FromArgb(228, 221, 211);
            pnlItemsCard.BorderThickness = 1F;
            pnlItemsCard.CardBackColor = Color.White;
            pnlItemsCard.Controls.Add(tblItemsCard);
            pnlItemsCard.CornerRadius = 16;
            pnlItemsCard.Dock = DockStyle.Top;
            pnlItemsCard.DrawShadow = false;
            pnlItemsCard.Location = new Point(0, 0);
            pnlItemsCard.Margin = new Padding(0);
            pnlItemsCard.Name = "pnlItemsCard";
            pnlItemsCard.Padding = new Padding(18, 16, 18, 18);
            pnlItemsCard.Size = new Size(493, 140);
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
            tblItemsCard.Controls.Add(tblOrderItems, 0, 2);
            tblItemsCard.Dock = DockStyle.Top;
            tblItemsCard.Location = new Point(18, 16);
            tblItemsCard.Margin = new Padding(0);
            tblItemsCard.Name = "tblItemsCard";
            tblItemsCard.RowCount = 3;
            tblItemsCard.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblItemsCard.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblItemsCard.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblItemsCard.Size = new Size(457, 104);
            tblItemsCard.TabIndex = 0;

            // 
            // tblItemsHeader
            // 
            tblItemsHeader.AutoSize = true;
            tblItemsHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblItemsHeader.BackColor = Color.White;
            tblItemsHeader.ColumnCount = 2;
            tblItemsHeader.ColumnStyles.Add(new ColumnStyle());
            tblItemsHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblItemsHeader.Controls.Add(pnlItemsAccentBar, 0, 0);
            tblItemsHeader.Controls.Add(lblItemsTitle, 1, 0);
            tblItemsHeader.Dock = DockStyle.Fill;
            tblItemsHeader.Location = new Point(0, 0);
            tblItemsHeader.Margin = new Padding(0);
            tblItemsHeader.Name = "tblItemsHeader";
            tblItemsHeader.RowCount = 1;
            tblItemsHeader.RowStyles.Add(new RowStyle());
            tblItemsHeader.Size = new Size(457, 24);
            tblItemsHeader.TabIndex = 0;

            // 
            // pnlItemsAccentBar
            // 
            pnlItemsAccentBar.Anchor = AnchorStyles.Left;
            pnlItemsAccentBar.BorderThickness = 0F;
            pnlItemsAccentBar.CardBackColor = Color.FromArgb(44, 24, 16);
            pnlItemsAccentBar.CornerRadius = 3;
            pnlItemsAccentBar.Location = new Point(0, 1);
            pnlItemsAccentBar.Margin = new Padding(0, 0, 10, 0);
            pnlItemsAccentBar.Name = "pnlItemsAccentBar";
            pnlItemsAccentBar.Size = new Size(5, 21);
            pnlItemsAccentBar.TabIndex = 0;

            // 
            // lblItemsTitle
            // 
            lblItemsTitle.Anchor = AnchorStyles.Left;
            lblItemsTitle.AutoSize = true;
            lblItemsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblItemsTitle.ForeColor = Color.FromArgb(38, 22, 16);
            lblItemsTitle.Location = new Point(15, 2);
            lblItemsTitle.Margin = new Padding(0);
            lblItemsTitle.Name = "lblItemsTitle";
            lblItemsTitle.Size = new Size(192, 19);
            lblItemsTitle.TabIndex = 1;
            lblItemsTitle.Text = "DANH SÁCH MÓN ĐÃ ĐẶT (0)";

            // 
            // pnlItemsDivider
            // 
            pnlItemsDivider.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlItemsDivider.BackColor = Color.FromArgb(234, 229, 221);
            pnlItemsDivider.Location = new Point(0, 34);
            pnlItemsDivider.Margin = new Padding(0, 10, 0, 12);
            pnlItemsDivider.MaximumSize = new Size(0, 2);
            pnlItemsDivider.MinimumSize = new Size(0, 1);
            pnlItemsDivider.Name = "pnlItemsDivider";
            pnlItemsDivider.Size = new Size(457, 1);
            pnlItemsDivider.TabIndex = 1;

            // 
            // tblOrderItems
            // 
            tblOrderItems.AutoSize = true;
            tblOrderItems.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblOrderItems.BackColor = Color.White;
            tblOrderItems.ColumnCount = 1;
            tblOrderItems.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblOrderItems.Dock = DockStyle.Fill;
            tblOrderItems.Location = new Point(0, 47);
            tblOrderItems.Margin = new Padding(0);
            tblOrderItems.Name = "tblOrderItems";
            tblOrderItems.RowCount = 1;
            tblOrderItems.RowStyles.Add(new RowStyle());
            tblOrderItems.Size = new Size(457, 49);
            tblOrderItems.TabIndex = 2;

            // 
            // pnlRightColumn
            // 
            pnlRightColumn.BackColor = Color.FromArgb(239, 236, 230);
            pnlRightColumn.Controls.Add(pnlCustomerScroll);
            pnlRightColumn.Controls.Add(pnlRightSpacer);
            pnlRightColumn.Controls.Add(pnlSummaryCard);
            pnlRightColumn.Dock = DockStyle.Fill;
            pnlRightColumn.Location = new Point(515, 0);
            pnlRightColumn.Margin = new Padding(10, 0, 0, 0);
            pnlRightColumn.Name = "pnlRightColumn";
            pnlRightColumn.Size = new Size(357, 443);
            pnlRightColumn.TabIndex = 1;

            // 
            // pnlCustomerScroll
            // 
            pnlCustomerScroll.AutoScroll = true;
            pnlCustomerScroll.BackColor = Color.FromArgb(239, 236, 230);
            pnlCustomerScroll.Controls.Add(pnlCustomerCard);
            pnlCustomerScroll.Dock = DockStyle.Fill;
            pnlCustomerScroll.Location = new Point(0, 0);
            pnlCustomerScroll.Margin = new Padding(0);
            pnlCustomerScroll.Name = "pnlCustomerScroll";
            pnlCustomerScroll.Size = new Size(357, 236);
            pnlCustomerScroll.TabIndex = 0;

            // 
            // pnlCustomerCard
            // 
            pnlCustomerCard.AutoSize = true;
            pnlCustomerCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlCustomerCard.BorderColor = Color.FromArgb(228, 221, 211);
            pnlCustomerCard.BorderThickness = 1F;
            pnlCustomerCard.CardBackColor = Color.White;
            pnlCustomerCard.Controls.Add(tblCustomerCard);
            pnlCustomerCard.CornerRadius = 16;
            pnlCustomerCard.Dock = DockStyle.Top;
            pnlCustomerCard.DrawShadow = false;
            pnlCustomerCard.Location = new Point(0, 0);
            pnlCustomerCard.Margin = new Padding(0);
            pnlCustomerCard.Name = "pnlCustomerCard";
            pnlCustomerCard.Padding = new Padding(16, 14, 16, 14);
            pnlCustomerCard.Size = new Size(357, 220);
            pnlCustomerCard.TabIndex = 0;

            // 
            // tblCustomerCard
            // 
            tblCustomerCard.AutoSize = true;
            tblCustomerCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblCustomerCard.BackColor = Color.White;
            tblCustomerCard.ColumnCount = 1;
            tblCustomerCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblCustomerCard.Controls.Add(tblCustomerHeader, 0, 0);
            tblCustomerCard.Controls.Add(pnlCustomerDivider, 0, 1);
            tblCustomerCard.Controls.Add(tblCustomerInfo, 0, 2);
            tblCustomerCard.Dock = DockStyle.Top;
            tblCustomerCard.Location = new Point(16, 14);
            tblCustomerCard.Margin = new Padding(0);
            tblCustomerCard.Name = "tblCustomerCard";
            tblCustomerCard.RowCount = 3;
            tblCustomerCard.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblCustomerCard.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblCustomerCard.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblCustomerCard.Size = new Size(325, 192);
            tblCustomerCard.TabIndex = 0;

            // 
            // tblCustomerHeader
            // 
            tblCustomerHeader.AutoSize = true;
            tblCustomerHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblCustomerHeader.BackColor = Color.White;
            tblCustomerHeader.ColumnCount = 2;
            tblCustomerHeader.ColumnStyles.Add(new ColumnStyle());
            tblCustomerHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblCustomerHeader.Controls.Add(pnlCustomerAccentBar, 0, 0);
            tblCustomerHeader.Controls.Add(lblCustomerTitle, 1, 0);
            tblCustomerHeader.Dock = DockStyle.Fill;
            tblCustomerHeader.Location = new Point(0, 0);
            tblCustomerHeader.Margin = new Padding(0);
            tblCustomerHeader.Name = "tblCustomerHeader";
            tblCustomerHeader.RowCount = 1;
            tblCustomerHeader.RowStyles.Add(new RowStyle());
            tblCustomerHeader.Size = new Size(325, 22);
            tblCustomerHeader.TabIndex = 0;

            // 
            // pnlCustomerAccentBar
            // 
            pnlCustomerAccentBar.Anchor = AnchorStyles.Left;
            pnlCustomerAccentBar.BorderThickness = 0F;
            pnlCustomerAccentBar.CardBackColor = Color.FromArgb(140, 90, 60);
            pnlCustomerAccentBar.CornerRadius = 3;
            pnlCustomerAccentBar.Location = new Point(0, 1);
            pnlCustomerAccentBar.Margin = new Padding(0, 0, 10, 0);
            pnlCustomerAccentBar.Name = "pnlCustomerAccentBar";
            pnlCustomerAccentBar.Size = new Size(5, 20);
            pnlCustomerAccentBar.TabIndex = 0;

            // 
            // lblCustomerTitle
            // 
            lblCustomerTitle.Anchor = AnchorStyles.Left;
            lblCustomerTitle.AutoSize = true;
            lblCustomerTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCustomerTitle.ForeColor = Color.FromArgb(38, 22, 16);
            lblCustomerTitle.Location = new Point(15, 1);
            lblCustomerTitle.Margin = new Padding(0);
            lblCustomerTitle.Name = "lblCustomerTitle";
            lblCustomerTitle.Size = new Size(176, 19);
            lblCustomerTitle.TabIndex = 1;
            lblCustomerTitle.Text = "THÔNG TIN NGƯỜI NHẬN";

            // 
            // pnlCustomerDivider
            // 
            pnlCustomerDivider.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlCustomerDivider.BackColor = Color.FromArgb(234, 229, 221);
            pnlCustomerDivider.Location = new Point(0, 30);
            pnlCustomerDivider.Margin = new Padding(0, 8, 0, 10);
            pnlCustomerDivider.MaximumSize = new Size(0, 2);
            pnlCustomerDivider.MinimumSize = new Size(0, 1);
            pnlCustomerDivider.Name = "pnlCustomerDivider";
            pnlCustomerDivider.Size = new Size(325, 1);
            pnlCustomerDivider.TabIndex = 1;

            // 
            // tblCustomerInfo
            // 
            tblCustomerInfo.AutoSize = true;
            tblCustomerInfo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblCustomerInfo.BackColor = Color.White;
            tblCustomerInfo.ColumnCount = 2;
            tblCustomerInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tblCustomerInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tblCustomerInfo.Controls.Add(lblCustomerNameTitle, 0, 0);
            tblCustomerInfo.Controls.Add(lblPhoneTitle, 1, 0);
            tblCustomerInfo.Controls.Add(lblCustomerName, 0, 1);
            tblCustomerInfo.Controls.Add(lblPhone, 1, 1);
            tblCustomerInfo.Controls.Add(lblAddressTitle, 0, 2);
            tblCustomerInfo.Controls.Add(lblAddress, 0, 3);
            tblCustomerInfo.Controls.Add(lblNoteTitle, 0, 4);
            tblCustomerInfo.Controls.Add(lblNote, 0, 5);
            tblCustomerInfo.Dock = DockStyle.Top;
            tblCustomerInfo.Location = new Point(0, 41);
            tblCustomerInfo.Margin = new Padding(0);
            tblCustomerInfo.Name = "tblCustomerInfo";
            tblCustomerInfo.RowCount = 6;
            tblCustomerInfo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblCustomerInfo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblCustomerInfo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblCustomerInfo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblCustomerInfo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblCustomerInfo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblCustomerInfo.Size = new Size(325, 151);
            tblCustomerInfo.TabIndex = 2;

            // 
            // lblCustomerNameTitle
            // 
            lblCustomerNameTitle.AutoSize = true;
            lblCustomerNameTitle.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
            lblCustomerNameTitle.ForeColor = Color.FromArgb(122, 107, 98);
            lblCustomerNameTitle.Location = new Point(0, 0);
            lblCustomerNameTitle.Margin = new Padding(0, 0, 6, 2);
            lblCustomerNameTitle.Name = "lblCustomerNameTitle";
            lblCustomerNameTitle.Size = new Size(72, 14);
            lblCustomerNameTitle.TabIndex = 0;
            lblCustomerNameTitle.Text = "Người nhận";

            // 
            // lblPhoneTitle
            // 
            lblPhoneTitle.AutoSize = true;
            lblPhoneTitle.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
            lblPhoneTitle.ForeColor = Color.FromArgb(122, 107, 98);
            lblPhoneTitle.Location = new Point(184, 0);
            lblPhoneTitle.Margin = new Padding(6, 0, 0, 2);
            lblPhoneTitle.Name = "lblPhoneTitle";
            lblPhoneTitle.Size = new Size(80, 14);
            lblPhoneTitle.TabIndex = 1;
            lblPhoneTitle.Text = "Số điện thoại";

            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCustomerName.ForeColor = Color.FromArgb(38, 22, 16);
            lblCustomerName.Location = new Point(0, 16);
            lblCustomerName.Margin = new Padding(0, 0, 6, 10);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(21, 17);
            lblCustomerName.TabIndex = 2;
            lblCustomerName.Text = "...";

            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPhone.ForeColor = Color.FromArgb(38, 22, 16);
            lblPhone.Location = new Point(184, 16);
            lblPhone.Margin = new Padding(6, 0, 0, 10);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(21, 17);
            lblPhone.TabIndex = 3;
            lblPhone.Text = "...";

            // 
            // lblAddressTitle
            // 
            lblAddressTitle.AutoSize = true;
            tblCustomerInfo.SetColumnSpan(lblAddressTitle, 2);
            lblAddressTitle.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
            lblAddressTitle.ForeColor = Color.FromArgb(122, 107, 98);
            lblAddressTitle.Location = new Point(0, 43);
            lblAddressTitle.Margin = new Padding(0, 0, 0, 2);
            lblAddressTitle.Name = "lblAddressTitle";
            lblAddressTitle.Size = new Size(104, 14);
            lblAddressTitle.TabIndex = 4;
            lblAddressTitle.Text = "Địa chỉ giao hàng";

            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            tblCustomerInfo.SetColumnSpan(lblAddress, 2);
            lblAddress.Dock = DockStyle.Fill;
            lblAddress.Font = new Font("Segoe UI", 9.5F);
            lblAddress.ForeColor = Color.FromArgb(38, 22, 16);
            lblAddress.Location = new Point(0, 59);
            lblAddress.Margin = new Padding(0, 0, 0, 10);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(325, 17);
            lblAddress.TabIndex = 5;
            lblAddress.Text = "...";

            // 
            // lblNoteTitle
            // 
            lblNoteTitle.AutoSize = true;
            tblCustomerInfo.SetColumnSpan(lblNoteTitle, 2);
            lblNoteTitle.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
            lblNoteTitle.ForeColor = Color.FromArgb(122, 107, 98);
            lblNoteTitle.Location = new Point(0, 86);
            lblNoteTitle.Margin = new Padding(0, 0, 0, 2);
            lblNoteTitle.Name = "lblNoteTitle";
            lblNoteTitle.Size = new Size(51, 14);
            lblNoteTitle.TabIndex = 6;
            lblNoteTitle.Text = "Ghi chú";

            // 
            // lblNote
            // 
            lblNote.AutoSize = true;
            tblCustomerInfo.SetColumnSpan(lblNote, 2);
            lblNote.Dock = DockStyle.Fill;
            lblNote.Font = new Font("Segoe UI", 9.2F);
            lblNote.ForeColor = Color.FromArgb(92, 74, 64);
            lblNote.Location = new Point(0, 102);
            lblNote.Margin = new Padding(0, 0, 0, 2);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(325, 16);
            lblNote.TabIndex = 7;
            lblNote.Text = "...";

            // 
            // pnlRightSpacer
            // 
            pnlRightSpacer.BackColor = Color.FromArgb(239, 236, 230);
            pnlRightSpacer.Dock = DockStyle.Bottom;
            pnlRightSpacer.Location = new Point(0, 236);
            pnlRightSpacer.Margin = new Padding(0);
            pnlRightSpacer.Name = "pnlRightSpacer";
            pnlRightSpacer.Size = new Size(357, 12);
            pnlRightSpacer.TabIndex = 1;

            // 
            // pnlSummaryCard
            // 
            pnlSummaryCard.AutoSize = true;
            pnlSummaryCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlSummaryCard.BorderColor = Color.FromArgb(228, 221, 211);
            pnlSummaryCard.BorderThickness = 1F;
            pnlSummaryCard.CardBackColor = Color.White;
            pnlSummaryCard.Controls.Add(tblSummaryCard);
            pnlSummaryCard.CornerRadius = 16;
            pnlSummaryCard.Dock = DockStyle.Bottom;
            pnlSummaryCard.DrawShadow = false;
            pnlSummaryCard.Location = new Point(0, 248);
            pnlSummaryCard.Margin = new Padding(0);
            pnlSummaryCard.Name = "pnlSummaryCard";
            pnlSummaryCard.Padding = new Padding(16, 14, 16, 14);
            pnlSummaryCard.Size = new Size(357, 195);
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
            tblSummaryCard.Controls.Add(tblBreakdown, 0, 1);
            tblSummaryCard.Controls.Add(btnCloseBottom, 0, 2);
            tblSummaryCard.Dock = DockStyle.Top;
            tblSummaryCard.Location = new Point(16, 14);
            tblSummaryCard.Margin = new Padding(0);
            tblSummaryCard.Name = "tblSummaryCard";
            tblSummaryCard.RowCount = 3;
            tblSummaryCard.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblSummaryCard.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblSummaryCard.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblSummaryCard.Size = new Size(325, 167);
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
            tblSummaryHeader.Dock = DockStyle.Fill;
            tblSummaryHeader.Location = new Point(0, 0);
            tblSummaryHeader.Margin = new Padding(0, 0, 0, 10);
            tblSummaryHeader.Name = "tblSummaryHeader";
            tblSummaryHeader.RowCount = 1;
            tblSummaryHeader.RowStyles.Add(new RowStyle());
            tblSummaryHeader.Size = new Size(325, 22);
            tblSummaryHeader.TabIndex = 0;

            // 
            // pnlSummaryAccentBar
            // 
            pnlSummaryAccentBar.Anchor = AnchorStyles.Left;
            pnlSummaryAccentBar.BorderThickness = 0F;
            pnlSummaryAccentBar.CardBackColor = Color.FromArgb(44, 24, 16);
            pnlSummaryAccentBar.CornerRadius = 3;
            pnlSummaryAccentBar.Location = new Point(0, 1);
            pnlSummaryAccentBar.Margin = new Padding(0, 0, 10, 0);
            pnlSummaryAccentBar.Name = "pnlSummaryAccentBar";
            pnlSummaryAccentBar.Size = new Size(5, 20);
            pnlSummaryAccentBar.TabIndex = 0;

            // 
            // lblSummaryTitle
            // 
            lblSummaryTitle.Anchor = AnchorStyles.Left;
            lblSummaryTitle.AutoSize = true;
            lblSummaryTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSummaryTitle.ForeColor = Color.FromArgb(38, 22, 16);
            lblSummaryTitle.Location = new Point(15, 1);
            lblSummaryTitle.Margin = new Padding(0);
            lblSummaryTitle.Name = "lblSummaryTitle";
            lblSummaryTitle.Size = new Size(162, 19);
            lblSummaryTitle.TabIndex = 1;
            lblSummaryTitle.Text = "TỔNG KẾT ĐƠN HÀNG";

            // 
            // tblBreakdown
            // 
            tblBreakdown.AutoSize = true;
            tblBreakdown.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblBreakdown.BackColor = Color.White;
            tblBreakdown.ColumnCount = 2;
            tblBreakdown.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tblBreakdown.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tblBreakdown.Controls.Add(lblSubTotalTitle, 0, 0);
            tblBreakdown.Controls.Add(lblSubTotal, 1, 0);
            tblBreakdown.Controls.Add(lblShippingFeeTitle, 0, 1);
            tblBreakdown.Controls.Add(lblShippingFee, 1, 1);
            tblBreakdown.Controls.Add(pnlSummaryDivider, 0, 2);
            tblBreakdown.Controls.Add(lblTotalAmountTitle, 0, 3);
            tblBreakdown.Controls.Add(lblTotalAmount, 1, 3);
            tblBreakdown.Dock = DockStyle.Top;
            tblBreakdown.Location = new Point(0, 32);
            tblBreakdown.Margin = new Padding(0, 0, 0, 12);
            tblBreakdown.Name = "tblBreakdown";
            tblBreakdown.RowCount = 4;
            tblBreakdown.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblBreakdown.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblBreakdown.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblBreakdown.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblBreakdown.Size = new Size(325, 79);
            tblBreakdown.TabIndex = 1;

            // 
            // lblSubTotalTitle
            // 
            lblSubTotalTitle.Anchor = AnchorStyles.Left;
            lblSubTotalTitle.AutoSize = true;
            lblSubTotalTitle.Font = new Font("Segoe UI", 9.2F);
            lblSubTotalTitle.ForeColor = Color.FromArgb(122, 107, 98);
            lblSubTotalTitle.Location = new Point(0, 0);
            lblSubTotalTitle.Margin = new Padding(0, 0, 0, 6);
            lblSubTotalTitle.Name = "lblSubTotalTitle";
            lblSubTotalTitle.Size = new Size(58, 16);
            lblSubTotalTitle.TabIndex = 0;
            lblSubTotalTitle.Text = "Tạm tính";

            // 
            // lblSubTotal
            // 
            lblSubTotal.Anchor = AnchorStyles.Right;
            lblSubTotal.AutoSize = true;
            lblSubTotal.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblSubTotal.ForeColor = Color.FromArgb(38, 22, 16);
            lblSubTotal.Location = new Point(296, 0);
            lblSubTotal.Margin = new Padding(0, 0, 0, 6);
            lblSubTotal.Name = "lblSubTotal";
            lblSubTotal.Size = new Size(29, 16);
            lblSubTotal.TabIndex = 1;
            lblSubTotal.Text = "0 đ";

            // 
            // lblShippingFeeTitle
            // 
            lblShippingFeeTitle.Anchor = AnchorStyles.Left;
            lblShippingFeeTitle.AutoSize = true;
            lblShippingFeeTitle.Font = new Font("Segoe UI", 9.2F);
            lblShippingFeeTitle.ForeColor = Color.FromArgb(122, 107, 98);
            lblShippingFeeTitle.Location = new Point(0, 22);
            lblShippingFeeTitle.Margin = new Padding(0, 0, 0, 8);
            lblShippingFeeTitle.Name = "lblShippingFeeTitle";
            lblShippingFeeTitle.Size = new Size(94, 16);
            lblShippingFeeTitle.TabIndex = 2;
            lblShippingFeeTitle.Text = "Phí vận chuyển";

            // 
            // lblShippingFee
            // 
            lblShippingFee.Anchor = AnchorStyles.Right;
            lblShippingFee.AutoSize = true;
            lblShippingFee.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblShippingFee.ForeColor = Color.FromArgb(111, 68, 43);
            lblShippingFee.Location = new Point(296, 22);
            lblShippingFee.Margin = new Padding(0, 0, 0, 8);
            lblShippingFee.Name = "lblShippingFee";
            lblShippingFee.Size = new Size(29, 16);
            lblShippingFee.TabIndex = 3;
            lblShippingFee.Text = "0 đ";

            // 
            // pnlSummaryDivider
            // 
            pnlSummaryDivider.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlSummaryDivider.BackColor = Color.FromArgb(234, 229, 221);
            tblBreakdown.SetColumnSpan(pnlSummaryDivider, 2);
            pnlSummaryDivider.Location = new Point(0, 46);
            pnlSummaryDivider.Margin = new Padding(0, 0, 0, 8);
            pnlSummaryDivider.MaximumSize = new Size(0, 2);
            pnlSummaryDivider.MinimumSize = new Size(0, 1);
            pnlSummaryDivider.Name = "pnlSummaryDivider";
            pnlSummaryDivider.Size = new Size(325, 1);
            pnlSummaryDivider.TabIndex = 4;

            // 
            // lblTotalAmountTitle
            // 
            lblTotalAmountTitle.Anchor = AnchorStyles.Left;
            lblTotalAmountTitle.AutoSize = true;
            lblTotalAmountTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblTotalAmountTitle.ForeColor = Color.FromArgb(38, 22, 16);
            lblTotalAmountTitle.Location = new Point(0, 56);
            lblTotalAmountTitle.Margin = new Padding(0, 2, 0, 0);
            lblTotalAmountTitle.Name = "lblTotalAmountTitle";
            lblTotalAmountTitle.Size = new Size(92, 19);
            lblTotalAmountTitle.TabIndex = 5;
            lblTotalAmountTitle.Text = "TỔNG CỘNG";

            // 
            // lblTotalAmount
            // 
            lblTotalAmount.Anchor = AnchorStyles.Right;
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(44, 24, 16);
            lblTotalAmount.Location = new Point(282, 54);
            lblTotalAmount.Margin = new Padding(0);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(43, 25);
            lblTotalAmount.TabIndex = 6;
            lblTotalAmount.Text = "0 đ";

            // 
            // btnCloseBottom
            // 
            btnCloseBottom.BorderThickness = 0F;
            btnCloseBottom.CornerRadius = 21;
            btnCloseBottom.Cursor = Cursors.Hand;
            btnCloseBottom.Dock = DockStyle.Top;
            btnCloseBottom.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCloseBottom.ForeColor = Color.FromArgb(250, 246, 240);
            btnCloseBottom.GradientEndColor = Color.FromArgb(68, 39, 27);
            btnCloseBottom.HoverBackColor = Color.FromArgb(62, 35, 24);
            btnCloseBottom.HoverGradientEndColor = Color.FromArgb(92, 54, 38);
            btnCloseBottom.Location = new Point(0, 123);
            btnCloseBottom.Margin = new Padding(0);
            btnCloseBottom.MinimumSize = new Size(160, 42);
            btnCloseBottom.Name = "btnCloseBottom";
            btnCloseBottom.NormalBackColor = Color.FromArgb(44, 24, 16);
            btnCloseBottom.PressedBackColor = Color.FromArgb(28, 15, 10);
            btnCloseBottom.Size = new Size(325, 42);
            btnCloseBottom.TabIndex = 2;
            btnCloseBottom.Text = "ĐÓNG";
            btnCloseBottom.Click += btnClose_Click;

            // 
            // OrderDetailForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(239, 236, 230);
            ClientSize = new Size(940, 540);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeaderBorder);
            Controls.Add(pnlHeader);
            DoubleBuffered = true;
            MinimumSize = new Size(760, 460);
            Name = "OrderDetailForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chi tiết đơn hàng - Foododer";
            Load += OrderDetailForm_Load;
            Resize += OrderDetailForm_Resize;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tblHeader.ResumeLayout(false);
            tblHeader.PerformLayout();
            tblHeaderTitleStack.ResumeLayout(false);
            tblHeaderTitleStack.PerformLayout();
            pnlStatusBadge.ResumeLayout(false);
            pnlStatusBadge.PerformLayout();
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
            pnlCustomerScroll.ResumeLayout(false);
            pnlCustomerScroll.PerformLayout();
            pnlCustomerCard.ResumeLayout(false);
            pnlCustomerCard.PerformLayout();
            tblCustomerCard.ResumeLayout(false);
            tblCustomerCard.PerformLayout();
            tblCustomerHeader.ResumeLayout(false);
            tblCustomerHeader.PerformLayout();
            tblCustomerInfo.ResumeLayout(false);
            tblCustomerInfo.PerformLayout();
            pnlSummaryCard.ResumeLayout(false);
            pnlSummaryCard.PerformLayout();
            tblSummaryCard.ResumeLayout(false);
            tblSummaryCard.PerformLayout();
            tblSummaryHeader.ResumeLayout(false);
            tblSummaryHeader.PerformLayout();
            tblBreakdown.ResumeLayout(false);
            tblBreakdown.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private BufferedTableLayoutPanel tblHeader;
        private RoundedButton btnClose;
        private BufferedTableLayoutPanel tblHeaderTitleStack;
        private Label lblTitle;
        private Label lblOrderMeta;
        private RoundedPanel pnlStatusBadge;
        private Label lblStatus;
        private Panel pnlHeaderBorder;
        private Panel pnlBody;
        private BufferedTableLayoutPanel tblMainContent;
        private Panel pnlLeftScroll;
        private RoundedPanel pnlItemsCard;
        private BufferedTableLayoutPanel tblItemsCard;
        private BufferedTableLayoutPanel tblItemsHeader;
        private RoundedPanel pnlItemsAccentBar;
        private Label lblItemsTitle;
        private Panel pnlItemsDivider;
        private BufferedTableLayoutPanel tblOrderItems;
        private Panel pnlRightColumn;
        private Panel pnlCustomerScroll;
        private RoundedPanel pnlCustomerCard;
        private BufferedTableLayoutPanel tblCustomerCard;
        private BufferedTableLayoutPanel tblCustomerHeader;
        private RoundedPanel pnlCustomerAccentBar;
        private Label lblCustomerTitle;
        private Panel pnlCustomerDivider;
        private BufferedTableLayoutPanel tblCustomerInfo;
        private Label lblCustomerNameTitle;
        private Label lblCustomerName;
        private Label lblPhoneTitle;
        private Label lblPhone;
        private Label lblAddressTitle;
        private Label lblAddress;
        private Label lblNoteTitle;
        private Label lblNote;
        private Panel pnlRightSpacer;
        private RoundedPanel pnlSummaryCard;
        private BufferedTableLayoutPanel tblSummaryCard;
        private BufferedTableLayoutPanel tblSummaryHeader;
        private RoundedPanel pnlSummaryAccentBar;
        private Label lblSummaryTitle;
        private BufferedTableLayoutPanel tblBreakdown;
        private Label lblSubTotalTitle;
        private Label lblSubTotal;
        private Label lblShippingFeeTitle;
        private Label lblShippingFee;
        private Panel pnlSummaryDivider;
        private Label lblTotalAmountTitle;
        private Label lblTotalAmount;
        private RoundedButton btnCloseBottom;
    }
}
