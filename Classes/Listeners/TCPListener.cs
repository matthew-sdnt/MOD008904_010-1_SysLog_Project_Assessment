using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Syslog_Project.Classes.Listeners
{
    internal class TCPListener : Listener
    {
        //Fields
        TcpListener receivingTcpClient;
        Socket client;
        //Constructor
        public TCPListener(string p_type, string p_ip_address, int p_port) : base(p_type, p_ip_address, p_port) { }

        public override async Task Start_Listener()
        {
            Message new_message;
            string message;
            running = true;
            to_rerun = false;

            try
            {
                receivingTcpClient = new TcpListener(this.ip_address, this.port);
                Console.WriteLine($"{listener_type} Listener is running at {this.ip_address}:{this.port}...");
            }
            catch
            {
                Console.WriteLine($"Could not set IP to {this.ip_address}, using default.");
                receivingTcpClient = new TcpListener(IPAddress.Any, this.port);
                Console.WriteLine($"{listener_type} Listener is running at {IPAddress.Any}:{this.port}...");
            }

            start_stop = "Stop";

            receivingTcpClient.Start();

            while (running)
            {
                client = await receivingTcpClient.AcceptSocketAsync();
                message = "";

                try
                {
                    byte[] data = new byte[200];
                    
                    int size = client.Receive(data);
                    
                    for (int i = 0; i < size; i++)
                    {
                        message += Convert.ToChar(data[i]);
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error: " + e.StackTrace);
                    Console.ReadLine();
                }

                new_message = new Message(this.listener_type, message, this.valid_types, (client.RemoteEndPoint as IPEndPoint).Address.ToString());
                messages.Add(new_message);
                new_message.write_message();
            }

            Console.WriteLine($"Stopping {listener_type} listener.");
        }
        public override void Stop_Client()
        {
            receivingTcpClient.Stop();
        }
    }
}
