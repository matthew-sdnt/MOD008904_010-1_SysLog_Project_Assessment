using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Syslog_Project.Classes.Listeners
{
    internal abstract class Listener
    {
        //Fields
        protected List<string> valid_types = new List<string>() { "UDP", "TCP" };
        protected string listener_type = "unknown";
        protected IPAddress ip_address;
        protected int port;
        protected List<Message> messages = new List<Message>(); //A list of the messages this listener has recieved
        protected bool running;
        protected bool rerun_indicator;
        protected string listener_start_indicator = "Start";
        protected string message_write_path = $"saved_unknown_messages.txt";
        protected bool live_feed_running = false;
        protected string live_feed_start_indicator = "Start";
        protected bool live_feed_rerun_indicator;
        protected List<Message> messages_received_while_sleeping = new List<Message>();
        protected static int messages_outputted = 0; //Shared amongst all objects inheriting the Listener class.
        protected (int, int) target_position;
        protected bool ip_filtered;
        protected bool severity_filtered;
        protected IPAddress ip_filter;
        protected string ip_filter_indicator = "Add";
        protected int severity_filter;
        protected string severity_filter_indicator = "Add";

        //Properties
        public bool Running
        {
            get { return running; }
        }
        public List<Message> Messages
        {
            get { return this.messages; }
        }
        public string Listener_Type
        {
            get { return this.listener_type; }
        }
        public string Start_Indicator
        {
            get { return this.listener_start_indicator; }
        }
        public bool Rerun_Indicator
        {
            get { return this.rerun_indicator; }
            set { this.rerun_indicator = value; }
        }
        public bool Live_Feed_Running
        {
            get { return this.live_feed_running; }
        }
        public string Live_Feed_Start_Indicator
        {
            get { return this.live_feed_start_indicator; }
        }
        public bool Live_Feed_Rerun_Indicator
        {
            get { return this.live_feed_rerun_indicator; }
            set { this.live_feed_rerun_indicator = value; }
        }
        public List<Message> Messages_Received_While_Sleeping
        {
            get { return this.messages_received_while_sleeping; }
        }
        public int Messages_Outputted
        {
            get { return Listener.messages_outputted; }
        }
        public bool IP_Filtered
        {
            get { return this.ip_filtered; }
        }
        public bool Severity_Filtered
        {
            get { return this.severity_filtered; }
        }
        public string IP_Filter_Indicator
        {
            get { return this.ip_filter_indicator; }
        }
        public string Severity_Filter_Indicator
        {
            get { return this.severity_filter_indicator; }
        }
        public string Filtered_IP
        {
            get { return this.ip_filter.ToString(); }
        }
        public int Filtered_Severity
        {
            get { return this.severity_filter; }
        }
        //Constructor
        protected Listener(string p_type, string p_ip_address, int p_port)
        {
            this.ip_address = IPAddress.Parse(p_ip_address);
            this.port = p_port;
            if (valid_types.Contains(p_type))
            {
                this.listener_type = p_type;
            }
            this.message_write_path = $"saved_{this.listener_type}_messages.txt";
            if (File.Exists(this.message_write_path))
            {
                foreach (var message in this.read_messages())
                {
                    messages.Add(new Message(this.listener_type, message.Trim(), this.valid_types, this.ip_address.ToString()));
                }
            }
        }

        //Behaviours
        public abstract Task start_listener(int p_menu_length, string p_format, string[] p_severity_name, int[] p_severity_colour);
        public void stop_listener()
        {
            running = false;
            listener_start_indicator = "Start";
            stop_client();
        }
        public abstract void stop_client();
        public void recheck_config(Config p_config)
        {
            this.ip_address = IPAddress.Parse(p_config.Ip_Address);
            this.port = p_config.Port;
        }
        public void write_messages()
        {
            //Creates the file if it doesn't exist then releases it.
            StreamWriter stream = new StreamWriter(message_write_path, append: true);
            stream.Close();

            List<string> messages_from_file = read_messages();
            stream = new StreamWriter(message_write_path, append: true);

            foreach (Message message in messages)
            {
                if (!messages_from_file.Contains(message.Original))
                {
                    stream.WriteLine(message.Original);
                }
            }
            stream.Flush();
            stream.Close();

            ZipFile.CreateFromDirectory("messages", $"{DateTime.Now.ToString("yyyyMMddHHmmssfff")}_messages.zip");
        }
        public List<string> read_messages()
        {
            StreamReader stream = new StreamReader(message_write_path);
            List<string> messages_from_file = new List<string>();
            foreach (string stream_line in stream.ReadToEnd().Split("\n"))
            {
                if (!string.IsNullOrWhiteSpace(stream_line))
                {
                    messages_from_file.Add(stream_line.Trim());
                }
            }
            stream.Close();
            return messages_from_file;
        }

        public void delete_messages()
        {
            if (File.Exists(this.message_write_path))
            {
                File.Delete(this.message_write_path);
            }
            messages = new List<Message>();
        }

        public static int display_messages(string p_format, List<Message> p_messages, string[] p_severity_name, int[] p_severity_colour)
        {
            int number_of_messages = 0;
            for (int i = 0; i < p_messages.Count; i++)
            {
                p_messages[i].set_to_current_message_colour(p_severity_colour);
                Console.WriteLine(p_messages[i].Get_Formatted(p_format, p_severity_name));
                number_of_messages++;
            }
            Message.reset_current_message_colour();
            return number_of_messages;
        }
        public void display_messages_received_while_sleeping(string p_format, string[] p_severity_name, int[] p_severity_colour)
        {
            Listener.messages_outputted += display_messages(p_format, this.Messages_Received_While_Sleeping, p_severity_name, p_severity_colour);
        }
        public void start_live_feed()
        {
            live_feed_start_indicator = "Stop";
            live_feed_running = true;
            live_feed_rerun_indicator = false;
        }
        public void stop_live_feed(bool p_to_rerun)
        {
            if (p_to_rerun && live_feed_running)
            {
                this.Live_Feed_Rerun_Indicator = true;
            }
            live_feed_start_indicator = "Start";
            live_feed_running = false;
        }
        public bool fits_filter(Message p_message)
        {
            bool valid = true;
            if (!this.ip_filtered && !this.severity_filtered)
            {
                return valid;
            }

            if (this.ip_filtered && p_message.Ip_Address != this.ip_filter.ToString())
            {
                valid = false;
            }

            if (this.severity_filtered && p_message.Severity_Value != this.severity_filter)
            {
                valid = false;
            }

            return valid;
        }
        public void rerun()
        {
            if (this.Live_Feed_Rerun_Indicator)
            {
                this.start_live_feed();
            }
        }
        public void reset_messages_received_while_sleeping()
        {
            this.messages_received_while_sleeping = new List<Message>();
        }
        public void reset_outputted()
        {
            Listener.messages_outputted = 0;
        }
        public void calc_cursor_position(int p_menu_length)
        {
            target_position = (0, Listener.messages_outputted + p_menu_length);
        }
        public void set_ip_filter(string p_ip_address)
        {
            if (IPAddress.TryParse(p_ip_address, out IPAddress ip)) //Convert to IP both to make sure that the input is valid and force the input into the correct formatting for an IP Address (otherwise when "1" is inputted it would just be enterred as "1" and not "0.0.0.1" ("0.0.0.1" being the intended).
            {
                this.ip_filter = ip;
                this.ip_filtered = true;
                this.ip_filter_indicator = "Remove";
            }
            else
            {
                Console.WriteLine($"Invalid address, no filter set.");
                this.ip_filtered = false;
            }
        }
        public void delete_ip_filter()
        {
            this.ip_filtered = false;
            this.ip_filter_indicator = "Add";
        }
        public void set_severity_filter(int p_severity)
        {
            this.severity_filter = p_severity;
            this.severity_filtered = true;
            this.severity_filter_indicator = "Remove";
        }
        public void delete_severity_filter()
        {
            this.severity_filtered = false;
            this.severity_filter_indicator = "Add";
        }
    }
}
