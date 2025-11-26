using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MulticastClient
{
    public partial class Form1 : Form
    {
        delegate void AppendText(string text);
        Thread listen;
        public Form1()
        {
            InitializeComponent();
            listen = new Thread(new ThreadStart(Listener));
            listen.IsBackground = true;
            listen.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        void AppendTextProc(string text)
        {
            if (outputData.InvokeRequired)
            {
                outputData.Invoke(new AppendText(AppendTextProc), text);
            }
            else
            {
                outputData.Text = text;
            }
        }

        void Listener()
        {
            while (true)
            {
                try
                {
                    Socket soc = new Socket(
                        AddressFamily.InterNetwork,
                        SocketType.Dgram,
                        ProtocolType.Udp);

                    IPEndPoint ipep = new IPEndPoint(IPAddress.Any, 4567);
                    soc.Bind(ipep);

                    IPAddress ip = IPAddress.Parse("224.5.5.5");
                    soc.SetSocketOption(
                        SocketOptionLevel.IP,
                        SocketOptionName.AddMembership,
                        new MulticastOption(ip, IPAddress.Any));

                    byte[] buff = new byte[1024];
                    int received = soc.Receive(buff);

                    string receivedMessage = Encoding.UTF8.GetString(buff, 0, received);
                    this.Invoke(new AppendText(AppendTextProc), receivedMessage);

                    soc.Close();
                }
                catch (Exception ex)
                {
                    // Обработка ошибок
                    Console.WriteLine($"Error: {ex.Message}");
                    break;
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            listen?.Abort();
        }
        private void CheckNetwork()
        {
            try
            {
                IPAddress[] localIPs = Dns.GetHostAddresses(Dns.GetHostName());
                foreach (IPAddress ip in localIPs)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        Console.WriteLine($"Local IP: {ip}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Network check error: {ex.Message}");
            }
        }
    }
}
