using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using ServerApp.Network;

namespace ServerApp.Forms
{
    public partial class FormDashBoard : Form
    {
        public FormDashBoard()
        {
            InitializeComponent();
        }

        private async void FormDashBoard_Load(object sender, EventArgs e)
        {
            await ServerListener.StartListening("127.0.0.1", 8080);
        }
    }
}
