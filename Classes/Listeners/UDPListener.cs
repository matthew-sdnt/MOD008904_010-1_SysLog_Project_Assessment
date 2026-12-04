using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Syslog_Project.Classes.Listeners
{
    internal class UDPListener : Listener
    {
        //Fields
        UdpClient receiving_udp_client = new UdpClient(new IPEndPoint(IPAddress.Any, 514));

        //Constructor
        public UDPListener(string p_type, string p_ip_address, int p_port) : base(p_type, p_ip_address, p_port) { }

        //Behaviours
        public override async Task start_listener(int p_menu_length, string p_format, string[] p_severity_name, int[] p_severity_colour)
        {
            IPEndPoint remote_ip_endpoint = new IPEndPoint(IPAddress.Any, 0);
            Message new_message;
            (int, int) cursor_pos;

            try
            {
                receiving_udp_client = new UdpClient(new IPEndPoint(this.ip_address, this.port));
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

            while (running)
            {
                var received = await receiving_udp_client.ReceiveAsync();
                remote_ip_endpoint = received.RemoteEndPoint;
                byte[] receive_bytes = received.Buffer; //Have this task wait for next message.
                string return_data = Encoding.ASCII.GetString(receive_bytes); //Decode the bytes to a string.
                new_message = new Message(this.listener_type, return_data, this.valid_types, remote_ip_endpoint.Address.ToString());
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
                if (!this.live_feed_running && this.live_feed_rerun_indicator)
                {
                    messages_received_while_sleeping.Add(new_message);
                }
            }

            Console.WriteLine($"Stopping {listener_type} listener.");
        }

        public override void stop_client()
        {
            receiving_udp_client.Close();
        }
    }
}
