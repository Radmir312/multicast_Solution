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

namespace multicast_Solution
{
    public partial class Form1 : Form
    {
        static string message = "Hello network!!!";
        static int Interval = 1000;
        Thread Sender;
        public Form1()
        {
            InitializeComponent();
            Sender = new Thread(new ThreadStart(multicastSend));
            Sender.IsBackground = true;
            Sender.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Sender?.Abort();
        }

        static void multicastSend()
        {
            while (true)
            {
                Thread.Sleep(Interval);

                Socket soc = new Socket(
                    AddressFamily.InterNetwork,
                    SocketType.Dgram,
                    ProtocolType.Udp);

                // Устанавливаем TTL для multicast
                soc.SetSocketOption(
                    SocketOptionLevel.IP,
                    SocketOptionName.MulticastTimeToLive, 2);

                IPAddress dest = IPAddress.Parse("224.5.5.5");

                // Присоединяемся к multicast группе
                soc.SetSocketOption(SocketOptionLevel.IP,
                    SocketOptionName.AddMembership,
                    new MulticastOption(dest));

                IPEndPoint ipep = new IPEndPoint(dest, 4567);
                soc.Connect(ipep);

                // Отправляем сообщение
                soc.Send(Encoding.UTF8.GetBytes(message));
                soc.Close();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            message = textBox1.Text;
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
