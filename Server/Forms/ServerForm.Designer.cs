namespace Server.Forms
{
    partial class ServerForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lvReceivedPacket = new ListView();
            messageType = new ColumnHeader();
            bodyLength = new ColumnHeader();
            payload = new ColumnHeader();
            btnOpenAdmin = new Button();
            SuspendLayout();
            // 
            // lvReceivedPacket
            // 
            lvReceivedPacket.Columns.AddRange(new ColumnHeader[] { messageType, bodyLength, payload });
            lvReceivedPacket.GridLines = true;
            lvReceivedPacket.Location = new Point(32, 39);
            lvReceivedPacket.Name = "lvReceivedPacket";
            lvReceivedPacket.Size = new Size(730, 298);
            lvReceivedPacket.TabIndex = 0;
            lvReceivedPacket.UseCompatibleStateImageBehavior = false;
            lvReceivedPacket.View = View.Details;
            // 
            // messageType
            // 
            messageType.Text = "Message Type";
            messageType.Width = 120;
            // 
            // bodyLength
            // 
            bodyLength.Text = "Body Length";
            bodyLength.Width = 100;
            // 
            // payload
            // 
            payload.Text = "Payload";
            payload.Width = 600;
            // 
            // btnOpenAdmin
            // 
            btnOpenAdmin.Location = new Point(41, 389);
            btnOpenAdmin.Name = "btnOpenAdmin";
            btnOpenAdmin.Size = new Size(139, 29);
            btnOpenAdmin.TabIndex = 1;
            btnOpenAdmin.Text = "Quản lý Admin";
            btnOpenAdmin.UseVisualStyleBackColor = true;
            btnOpenAdmin.Click += btnOpenAdmin_Click;
            // 
            // ServerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnOpenAdmin);
            Controls.Add(lvReceivedPacket);
            Name = "ServerForm";
            Text = "ServerForm";
            ResumeLayout(false);
        }

        #endregion

        private ListView lvReceivedPacket;
        private ColumnHeader messageType;
        private ColumnHeader bodyLength;
        private ColumnHeader payload;
        private Button btnOpenAdmin;
    }
}