namespace Client.Controls
{
    partial class ProductCardControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            picFood = new PictureBox();
            lblName = new Label();
            lblPrice = new Label();
            nudQuantity = new NumericUpDown();
            btnAdd = new Button();
            ((System.ComponentModel.ISupportInitialize)picFood).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            SuspendLayout();
            // 
            // picFood
            // 
            picFood.Location = new Point(3, 3);
            picFood.Name = "picFood";
            picFood.Size = new Size(212, 177);
            picFood.SizeMode = PictureBoxSizeMode.Zoom;
            picFood.TabIndex = 0;
            picFood.TabStop = false;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.Location = new Point(-1, 187);
            lblName.Name = "lblName";
            lblName.Size = new Size(132, 25);
            lblName.TabIndex = 1;
            lblName.Text = "CƠM RAU MÁ";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(3, 214);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(83, 20);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "36.000VNĐ";
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(157, 185);
            nudQuantity.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(43, 27);
            nudQuantity.TabIndex = 3;
            nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(114, 214);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(98, 29);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "+  THÊM";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // ProductCardControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(btnAdd);
            Controls.Add(nudQuantity);
            Controls.Add(lblPrice);
            Controls.Add(lblName);
            Controls.Add(picFood);
            Name = "ProductCardControl";
            Size = new Size(218, 248);
            ((System.ComponentModel.ISupportInitialize)picFood).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picFood;
        private Label lblName;
        private Label lblPrice;
        private NumericUpDown nudQuantity;
        private Button btnAdd;
    }
}
