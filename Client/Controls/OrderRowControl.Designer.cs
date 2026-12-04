namespace Client.Controls
{
    partial class OrderRowControl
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
            lblOrderId = new Label();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // lblOrderId
            // 
            lblOrderId.AutoSize = true;
            lblOrderId.Location = new Point(14, 8);
            lblOrderId.Name = "lblOrderId";
            lblOrderId.Size = new Size(82, 20);
            lblOrderId.TabIndex = 0;
            lblOrderId.Text = "Mã đơn: .....";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(676, 8);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(170, 20);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Trạng thái: Chờ xác nhận";
            // 
            // OrderRowControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblStatus);
            Controls.Add(lblOrderId);
            Cursor = Cursors.Hand;
            Name = "OrderRowControl";
            Size = new Size(860, 35);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblOrderId;
        private Label lblStatus;
    }
}
