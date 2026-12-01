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

        //Constructor
        public Message(string p_type, string p_content, List<string> p_valid_types)
        {
            this.original = p_content;
            if (p_valid_types.Contains(p_type))
            {
                this.type = p_type;
            }
            this.priority_value = Get_Priority_Value();
            this.severity_value = Get_Severity_Value();
            this.facility = Get_Facility_Value();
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
            return string.Format(p_format, this.type, this.priority_value, p_severity_name[this.severity_value], this.severity_value, this.facility);
        }
        public void set_to_current_message_colour(int[] p_severity_colour)
        {
            Console.ForegroundColor = (ConsoleColor) p_severity_colour[severity_value];
        }
        public static void reset_current_message_colour()
        {
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}
