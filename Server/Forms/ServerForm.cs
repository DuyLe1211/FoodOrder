using Server.Network;
using Server.Network.Events;
using Shared.DTOs.Auth;
using Shared.Protocol;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace Server.Forms
{
    public partial class ServerForm : Form
    {
        private ServerListener _server;
        public ServerForm(ServerListener server)
        {
            InitializeComponent();
            _server = server;
            server.PacketReceived += OnPacketReceived;
        }

        private void OnPacketReceived(object? sender, PacketReceivedEventArgs e)
        {
            var item = new ListViewItem(e.Packet.Type.ToString());
            item.SubItems.Add(e.Packet.BodyLength.ToString());

            var json = Encoding.UTF8.GetString(e.Packet.BodyBytes);

            item.SubItems.Add(json);

            if (InvokeRequired)
            {
                BeginInvoke(() => lvReceivedPacket.Items.Add(item));
                return;
            }
            lvReceivedPacket.Items.Add(item);
        }

        private void btnOpenAdmin_Click(object sender, EventArgs e)
        {
            OrderManagementForm adminForm = new OrderManagementForm();
            adminForm.Show();
        }
    }
}
