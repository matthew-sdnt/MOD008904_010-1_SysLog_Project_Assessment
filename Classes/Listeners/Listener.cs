using System;
using System.Collections.Generic;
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
        protected bool to_rerun;
        protected string start_stop = "Start";
        protected string message_write_path = $"saved_unknown_messages.txt";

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
        public string Start_Stop
        {
            get { return this.start_stop; }
        }
        public bool To_Rerun
        {
            get { return this.to_rerun; }
            set { this.to_rerun = value; }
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
                    messages.Add(new Message(this.listener_type, message.Trim(), this.valid_types, this.ip_address.Address.ToString()));
                }
            }
        }

        //Behaviours
        public abstract Task Start_Listener();
        public void Stop_Listener()
        {
            running = false;
            start_stop = "Start";
            Stop_Client();
        }
        public abstract void Stop_Client();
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

        public void display_messages(string p_format, string[] p_severity_name, int[] p_severity_colour)
        {
            for (int i = 0; i < this.Messages.Count; i++)
            {
                this.Messages[i].set_to_current_message_colour(p_severity_colour);
                Console.WriteLine(this.Messages[i].Get_Formatted(p_format, p_severity_name));
            }
            Message.reset_current_message_colour();
        }
    }
}
