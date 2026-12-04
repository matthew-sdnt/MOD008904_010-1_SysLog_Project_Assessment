using System;
using System.Collections.Generic;
using System.Text;

namespace Syslog_Project.Classes
{
    internal class Message
    {
        //Fields
        private string original;
        private string type = "Unknown"; //UDP or TCP
        private int priority_value;
        private int severity_value;
        private int facility;
        private string ip_address_received_from;
        private string date_received;

        //Properties
        public string Original
        {
            get { return this.original; }
        }
        public string Message_Type
        {
            get { return this.type; }
        }
        public int Priority_Value
        {
            get { return this.priority_value; }
        }
        public int Severity_Value
        {
            get { return this.severity_value; }
        }
        public int Facility
        {
            get { return this.facility; }
        }
        public string Ip_Address
        {
            get { return this.ip_address_received_from; }
        }

        //Constructor
        public Message(string p_type, string p_content, List<string> p_valid_types, string p_ip_address)
        {
            this.original = p_content;
            if (p_valid_types.Contains(p_type))
            {
                this.type = p_type;
            }
            this.priority_value = Get_Priority_Value();
            this.severity_value = Get_Severity_Value();
            this.facility = Get_Facility_Value();
            this.ip_address_received_from = p_ip_address;
            date_received = DateTime.Parse(Get_Date()).ToString("yyyyMMddHHmmssfff"); //Using milliseconds here as many messages can come through during one second.
        }

        private int Get_Priority_Value()
        {
            int pri_val = 0;
            int[] brackets = new int[2] { -1, -1 };

            for (int i = 0; i < original.Length; i++)
            {
                if (brackets[0] >= 0 && brackets[1] >= 0)
                {
                    break;
                }
                else if (original[i] == '<')
                {
                    brackets[0] = i;
                }
                else if (original[i] == '>')
                {
                    brackets[1] = i;
                }
            }

            pri_val = Convert.ToInt32(this.original[(brackets[0] + 1)..(brackets[1])]);
                
            return pri_val;
        }

        private int Get_Severity_Value()
        {
            return Get_Priority_Value() % 8;
        }
        private int Get_Facility_Value()
        {
            return Get_Priority_Value() / 8;
        }

        public string Get_Formatted(string p_format, string[] p_severity_name)
        {
            return string.Format(p_format, this.ip_address_received_from, this.Original.Split(' ')[3], this.type, this.priority_value, p_severity_name[this.severity_value], this.severity_value, this.facility, this.date_received);
        }
        public string Get_Date()
        {
            return this.original.Split(' ')[1];
        }
        public void write_message()
        {
            if (!Directory.Exists("messages"))
            {
                Directory.CreateDirectory("messages");
            }
            StreamWriter stream = new StreamWriter($"messages\\{ip_address_received_from}_{date_received}.txt");
            stream.WriteLine(this.original);
            stream.Flush();
            stream.Close();
        }
        public void set_to_current_message_colour(int[] p_severity_colour)
        {
            Console.ForegroundColor = (ConsoleColor) p_severity_colour[severity_value];
        }
        public static void reset_current_message_colour()
        {
            Console.ForegroundColor = ConsoleColor.Gray;
        }
    }
}
