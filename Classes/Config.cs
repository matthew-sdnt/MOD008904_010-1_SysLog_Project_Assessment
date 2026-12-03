using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO.Enumeration;
using System.Net;
using System.Text;
using System.Text.Json;

namespace Syslog_Project.Classes
{
    internal class Config //This class exists to store information about the app config.
    {
        //Fields
        private string file_name = "config.json";
        private string ip_address = "127.0.0.1";
        private int port = 514;
        private string[] severity_name = new string[8] { "Emergency", "Alert", "Critical", "Error", "Warning", "Notice", "Information", "Debug" };
        private int[] severity_colour = new int[8] { 12, 12, 12, 6, 14, 9, 10, 7 };
        private string format = "Type: {2}, IP Address: {0}, App Name: {1}, Priority: {3}, Severity: {4}, Facility: {5}";

        //Properties
        public string Ip_Address
        {
            get { return this.ip_address; }
            set
            {
                if (IPAddress.TryParse(value, out IPAddress ip)) //Convert to IP both to make sure that the input is valid and force the input into the correct formatting for an IP Address (otherwise when "1" is inputted it would just be enterred as "1" and not "0.0.0.1" ("0.0.0.1" being the intended).
                {
                    this.ip_address = ip.ToString();
                }
                else
                {
                    Console.WriteLine($"Invalid address, using current address ({this.ip_address}).");
                }
            }
        }
        public int Port
        {
            get { return this.port; }
            set
            {
                if (value < 1 || value > 65535 )
                {
                    Console.WriteLine($"Invalid port, using current port ({this.port}).");
                }
                else
                {
                    this.port = value;
                }
            }
        }
        public string[] Severity_Name
        {
            get { return this.severity_name; }
        }
        public int[] Severity_Colour
        {
            get { return this.severity_colour; }
            set { this.severity_colour = value; }
        }
        public string Format
        {
            get { return this.format; }
            set { this.format = value; }
        }

        //Constructor
        public Config()
        {

        } //This constructor exists to be used when deserializing the json as JsonSerializer requires a clean constructor available for deserialization.
        private Config(string p_file_name)
        {
            this.file_name = p_file_name;
        }

        //Behaviours
        public static Config get_config(string p_file_name)
        {
            string file_name = p_file_name;

            if (!File.Exists(file_name))
            {
                Console.WriteLine("No config exists, making the config...\nPress enter to continue...");
                Console.ReadLine();
                Config default_config = new Config(file_name);
                try
                {

                    default_config.write_config();
                }
                catch
                {
                    Console.WriteLine("Could not write config, returning a default config.\nPress enter to continue...");
                    Console.ReadLine();
                    return default_config;
                }
                Console.Clear();
            }

            string jsonString = File.ReadAllText(file_name);
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true, ReadCommentHandling = JsonCommentHandling.Skip };

            return JsonSerializer.Deserialize<Config>(jsonString, options);
        }

        public void write_config()
        {
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true, ReadCommentHandling = JsonCommentHandling.Skip };
            string json_string = JsonSerializer.Serialize(this, options);
            File.WriteAllText(this.file_name, json_string);
        }

        public void set_config_colour(int p_index, int p_colour)
        {
            this.severity_colour[p_index] = p_colour;
            Console.WriteLine($"The {this.severity_name[p_index]} severity now has the colour of {(ConsoleColor) p_colour}.");
        }
    }
}
