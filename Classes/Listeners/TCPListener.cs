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
        TcpListener receiving_tcp_client = new TcpListener(IPAddress.Any, 514);
        Socket client;
        //Constructor
        public TCPListener(string p_type, string p_ip_address, int p_port) : base(p_type, p_ip_address, p_port) { }
        //Behaviours
        public override async Task start_listener(int p_menu_length, string p_format, string[] p_severity_name, int[] p_severity_colour)
        {
            Message new_message;
            string message;
            (int, int) cursor_pos;

            try
            {
                receiving_tcp_client = new TcpListener(this.ip_address, this.port);
                Console.WriteLine($"{listener_type} Listener is running at {this.ip_address}:{this.port}...");
            }
            catch
            {
                Console.WriteLine($"Could not set IP to {this.ip_address}:{this.port}, cannot run the listener as a result, please set the port and IP address to valid options (usually ports under 1024 are reserved for system use).");
                return;
            }

            running = true;
            rerun_indicator = false;

            listener_start_indicator = "Stop";

            receiving_tcp_client.Start();

            while (running)
            {
                client = await receiving_tcp_client.AcceptSocketAsync();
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

                new_message = new Message(this.listener_type, message.Trim(), this.valid_types, (client.RemoteEndPoint as IPEndPoint).Address.ToString());
                messages.Add(new_message);
                new_message.write_message();
                if (this.live_feed_running && fits_filter(new_message))
                {
                    cursor_pos = Console.GetCursorPosition();
                    calc_cursor_position(p_menu_length);
                    Console.SetCursorPosition(target_position.Item1, target_position.Item2);
                    new_message.set_to_current_message_colour(p_severity_colour);
                    Console.WriteLine(new_message.Get_Formatted(p_format, p_severity_name));
                    Message.reset_current_message_colour();
                    Listener.messages_outputted++;
                    Console.SetCursorPosition(cursor_pos.Item1, cursor_pos.Item2);
                }
                if (!this.live_feed_running && this.rerun_indicator)
                {
                    messages_received_while_sleeping.Add(new_message);
                }
            }

            Console.WriteLine($"Stopping {listener_type} listener.");
        }
        public override void stop_client()
        {
            receiving_tcp_client.Stop();
        }
    }
}
