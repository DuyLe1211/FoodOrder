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
            lblCartCount = new Label();
            picboxCart = new PictureBox();
            picboxMessage = new PictureBox();
            btnDangXuat = new Button();
            lblUserName = new Label();
            pnlOrder = new Panel();
            flpList = new FlowLayoutPanel();
            pnlOrderHeader = new Panel();
            btnX = new Button();
            lblOrderList = new Label();
            flpFoodList = new FlowLayoutPanel();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picboxCart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picboxMessage).BeginInit();
            pnlOrder.SuspendLayout();
            pnlOrderHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(lblCartCount);
            pnlHeader.Controls.Add(picboxCart);
            pnlHeader.Controls.Add(picboxMessage);
            pnlHeader.Controls.Add(btnDangXuat);
            pnlHeader.Controls.Add(lblUserName);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(902, 74);
            pnlHeader.TabIndex = 0;
            // 
            // lblCartCount
            // 
            lblCartCount.AutoSize = true;
            lblCartCount.BorderStyle = BorderStyle.FixedSingle;
            lblCartCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCartCount.ForeColor = Color.IndianRed;
            lblCartCount.Location = new Point(846, 8);
            lblCartCount.Name = "lblCartCount";
            lblCartCount.Size = new Size(20, 22);
            lblCartCount.TabIndex = 4;
            lblCartCount.Text = "0";
            // 
            // picboxCart
            // 
            picboxCart.Image = (Image)resources.GetObject("picboxCart.Image");
            picboxCart.Location = new Point(800, 18);
            picboxCart.Name = "picboxCart";
            picboxCart.Size = new Size(57, 48);
            picboxCart.SizeMode = PictureBoxSizeMode.Zoom;
            picboxCart.TabIndex = 3;
            picboxCart.TabStop = false;
            // 
            // picboxMessage
            // 
            picboxMessage.Image = (Image)resources.GetObject("picboxMessage.Image");
            picboxMessage.Location = new Point(718, 18);
            picboxMessage.Name = "picboxMessage";
            picboxMessage.Size = new Size(57, 48);
            picboxMessage.SizeMode = PictureBoxSizeMode.Zoom;
            picboxMessage.TabIndex = 2;
            picboxMessage.TabStop = false;
            // 
            // btnDangXuat
            // 
            btnDangXuat.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangXuat.Location = new Point(586, 18);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(115, 41);
            btnDangXuat.TabIndex = 1;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = true;
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserName.Location = new Point(10, 18);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(120, 31);
            lblUserName.TabIndex = 0;
            lblUserName.Text = "TÊN USER";
            // 
            // pnlOrder
            // 
            pnlOrder.BorderStyle = BorderStyle.FixedSingle;
            pnlOrder.Controls.Add(flpList);
            pnlOrder.Controls.Add(pnlOrderHeader);
            pnlOrder.Dock = DockStyle.Bottom;
            pnlOrder.Location = new Point(0, 532);
            pnlOrder.Name = "pnlOrder";
            pnlOrder.Size = new Size(902, 141);
            pnlOrder.TabIndex = 1;
            // 
            // flpList
            // 
            flpList.AutoScroll = true;
            flpList.Dock = DockStyle.Fill;
            flpList.Location = new Point(0, 42);
            flpList.Name = "flpList";
            flpList.Size = new Size(900, 97);
            flpList.TabIndex = 1;
            // 
            // pnlOrderHeader
            // 
            pnlOrderHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlOrderHeader.Controls.Add(btnX);
            pnlOrderHeader.Controls.Add(lblOrderList);
            pnlOrderHeader.Dock = DockStyle.Top;
            pnlOrderHeader.Location = new Point(0, 0);
            pnlOrderHeader.Name = "pnlOrderHeader";
            pnlOrderHeader.Size = new Size(900, 42);
            pnlOrderHeader.TabIndex = 0;
            // 
            // btnX
            // 
            btnX.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnX.ForeColor = Color.IndianRed;
            btnX.Location = new Point(852, 6);
            btnX.Name = "btnX";
            btnX.Size = new Size(36, 29);
            btnX.TabIndex = 1;
            btnX.Text = "X";
            btnX.UseVisualStyleBackColor = true;
            // 
            // lblOrderList
            // 
            lblOrderList.AutoSize = true;
            lblOrderList.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrderList.Location = new Point(-2, 10);
            lblOrderList.Name = "lblOrderList";
            lblOrderList.Size = new Size(211, 23);
            lblOrderList.TabIndex = 0;
            lblOrderList.Text = "DANH SÁCH ĐƠN HÀNG";
            // 
            // flpFoodList
            // 
            flpFoodList.AutoScroll = true;
            flpFoodList.BorderStyle = BorderStyle.FixedSingle;
            flpFoodList.Dock = DockStyle.Fill;
            flpFoodList.Location = new Point(0, 74);
            flpFoodList.Name = "flpFoodList";
            flpFoodList.Padding = new Padding(15, 10, 10, 10);
            flpFoodList.Size = new Size(902, 458);
            flpFoodList.TabIndex = 2;
            // 
            // CustomerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(902, 673);
            Controls.Add(flpFoodList);
            Controls.Add(pnlOrder);
            Controls.Add(pnlHeader);
            Name = "CustomerForm";
            Text = "Menu";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picboxCart).EndInit();
            ((System.ComponentModel.ISupportInitialize)picboxMessage).EndInit();
            pnlOrder.ResumeLayout(false);
            pnlOrderHeader.ResumeLayout(false);
            pnlOrderHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblUserName;
        private Button btnDangXuat;
        private PictureBox picboxCart;
        private PictureBox picboxMessage;
        private Label lblCartCount;
        private Panel pnlOrder;
        private Panel pnlOrderHeader;
        private Label lblOrderList;
        private FlowLayoutPanel flpList;
        private Button btnX;
        private FlowLayoutPanel flpFoodList;
    }
}