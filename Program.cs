using Syslog_Project.Classes;
using Syslog_Project.Classes.Listeners;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace Syslog_Project
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //MOD008904 010-1 SysLog Project Assessment
            //Variables
            int menu_choice = 0;
            int colour_choice;
            ConsoleColor[] colours = Enum.GetValues<ConsoleColor>();
            Config config = Config.get_config("config.json");
            UDPListener udp_listener = new UDPListener("UDP", config.Ip_Address, config.Port);
            TCPListener tcp_listener = new TCPListener("TCP", config.Ip_Address, config.Port);
            string menu;

            //Logic
            do
            {
                tcp_listener.rerun();
                udp_listener.rerun();

                Console.SetCursorPosition(0, 11);

                udp_listener.reset_outputted();
                tcp_listener.reset_outputted();
                udp_listener.display_messages_received_while_sleeping(config.Format, config.Severity_Name, config.Severity_Colour);
                tcp_listener.display_messages_received_while_sleeping(config.Format, config.Severity_Name, config.Severity_Colour);

                Console.SetCursorPosition(0, 0);

                menu = "Syslog Server Remote Store App" +
                    $"\nCurrent Target: {config.Ip_Address}:{config.Port}" +
                    $"\n1. {udp_listener.Start_Indicator} {udp_listener.Listener_Type} Listener" +
                    $"\n2. {tcp_listener.Start_Indicator} {tcp_listener.Listener_Type} Listener" +
                    "\n3. Display UDP Messages" +
                    "\n4. Display TCP Messages" +
                    $"\n5. Real-Time Live Feed Settings ({udp_listener.Live_Feed_Start_Indicator} UDP)" +
                    $"\n6. Real-Time Live Feed Settings ({tcp_listener.Live_Feed_Start_Indicator} TCP)" +
                    "\n7. Configure IP / Port / Colours" +
                    "\n8. Exit\nChoice: ";

                menu_choice = Inputter.input_int(menu, 1, 8);
                Console.Clear();

                tcp_listener.reset_messages_received_while_sleeping();
                udp_listener.reset_messages_received_while_sleeping();

                switch (menu_choice)
                {
                    case 1: // Start UPD Listener.
                        tcp_listener.stop_live_feed(true);
                        udp_listener.stop_live_feed(true);
                        if (!udp_listener.Running)
                        {
                            udp_listener.start_listener(menu.Split('\n').Length, config.Format, config.Severity_Name, config.Severity_Colour);
                            if (udp_listener.Running)
                            {
                                Console.WriteLine($"{udp_listener.Listener_Type} Listener started.");
                            }
                            Console.ReadLine();
                        }
                        else
                        {
                            udp_listener.stop_listener();
                            Console.WriteLine($"{udp_listener.Listener_Type} Listener stopped.");
                            Console.ReadLine();
                        }
                        break;

                    case 2: // Start TCP Listener.
                        tcp_listener.stop_live_feed(true);
                        udp_listener.stop_live_feed(true);
                        if (!tcp_listener.Running)
                        {
                            tcp_listener.start_listener(menu.Split('\n').Length, config.Format, config.Severity_Name, config.Severity_Colour);
                            if (tcp_listener.Running)
                            {
                                Console.WriteLine($"{tcp_listener.Listener_Type} Listener started.");
                            }
                            Console.ReadLine();
                        }
                        else
                        {
                            tcp_listener.stop_listener();
                            Console.WriteLine($"{tcp_listener.Listener_Type} Listener stopped.");
                            Console.ReadLine();
                        }
                        break;

                    case 3: // Display UDP Messages.
                        tcp_listener.stop_live_feed(true);
                        udp_listener.stop_live_feed(true);
                        if (udp_listener.Messages.Count > 0)
                        {
                            Listener.display_messages(config.Format, udp_listener.Messages, config.Severity_Name, config.Severity_Colour);
                            menu_choice = Inputter.input_int("What would you like to do?\n1. Write all new messages of this type to program's memory.\n2. Delete all messages.\n3. Back\nChoice: ", 1, 3);
                            switch (menu_choice)
                            {
                                case 1:
                                    udp_listener.write_messages();
                                    Console.Write("Messages written...\nPress enter to continue...");
                                    Console.ReadLine();
                                    break;
                                case 2:
                                    udp_listener.delete_messages();
                                    Console.Write("Messages deleted...\nPress enter to continue..");
                                    Console.ReadLine();
                                    break;
                                case 3:
                                    Console.Write("Going back to main menu...\nPress enter to continue...");
                                    Console.ReadLine();
                                    break;
                            }
                            menu_choice = 0;
                        }
                        else
                        {
                            Console.WriteLine("There are no messages of this type, no operations viable...\nPress enter to continue...");
                            Console.ReadLine();
                        }
                        break;

                    case 4: // Display TCP Messages.
                        tcp_listener.stop_live_feed(true);
                        udp_listener.stop_live_feed(true);
                        if (tcp_listener.Messages.Count > 0)
                        {
                            Listener.display_messages(config.Format, tcp_listener.Messages, config.Severity_Name, config.Severity_Colour);
                            menu_choice = Inputter.input_int("What would you like to do?\n1. Write all new messages of this type to program's memory.\n2. Delete all messages.\n3. Back\nChoice: ", 1, 3);
                            switch (menu_choice)
                            {
                                case 1:
                                    tcp_listener.write_messages();
                                    Console.Write("Messages written...\nPress enter to continue...");
                                    Console.ReadLine();
                                    break;
                                case 2:
                                    tcp_listener.delete_messages();
                                    Console.Write("Messages deleted...\nPress enter to continue..");
                                    Console.ReadLine();
                                    break;
                                case 3:
                                    Console.Write("Going back to main menu...\nPress enter to continue...");
                                    Console.ReadLine();
                                    break;
                            }
                            menu_choice = 0;
                        }
                        else
                        {
                            Console.WriteLine("There are no messages of this type, no operations viable...\nPress enter to continue...");
                            Console.ReadLine();
                        }
                        break;

                    case 5: // Toggle Real-Time Live Feed (UDP).
                        menu_choice = Inputter.input_int($"1. {udp_listener.Live_Feed_Start_Indicator} Live UDP Feed" +
                            $"\n2. {udp_listener.IP_Filter_Indicator} IP Address Filter" +
                            $"\n3. {udp_listener.Severity_Filter_Indicator} Severity Filter\nChoice: ", 1, 4);

                        switch (menu_choice)
                        {
                            case 1: //Toggle
                                if (udp_listener.Live_Feed_Running)
                                {
                                    udp_listener.stop_live_feed(false);
                                }
                                else
                                {
                                    udp_listener.start_live_feed();
                                }
                                break;
                            case 2: //IP Address
                                if (!udp_listener.IP_Filtered)
                                {
                                    udp_listener.set_ip_filter(Inputter.input_string("IP Address: "));
                                    if (udp_listener.IP_Filtered)
                                    {
                                        Console.WriteLine($"Filtering to IP: {udp_listener.Filtered_IP} "); //Output the new value of the IP Address to ensure the user knows it has changed.
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("There is already a filter, deleting filter.");
                                    udp_listener.delete_ip_filter();
                                }
                                Console.Write("Press enter to continue...");
                                Console.ReadLine();
                                break;
                            case 3: // Severity
                                if (!udp_listener.Severity_Filtered)
                                {
                                    for (int i = 0; i < config.Severity_Name.Length; i++)
                                    {
                                        Console.WriteLine($"{i + 1}. {config.Severity_Name[i]}");
                                    }
                                    udp_listener.set_severity_filter(Inputter.input_int("Severity Level: ", 1, config.Severity_Name.Length) - 1);
                                }
                                else
                                {
                                    Console.WriteLine("There is already a filter, deleting filter.");
                                    udp_listener.delete_severity_filter();
                                }
                                Console.Write("Press enter to continue...");
                                Console.ReadLine();
                                break;
                            default: // Catchall.
                                Console.WriteLine("Error, invalid input.");
                                break;
                        }

                        menu_choice = 0;
                        break;

                    case 6: // Toggle Real-Time Live Feed (TCP).
                        menu_choice = Inputter.input_int($"1. {tcp_listener.Live_Feed_Start_Indicator} Live TCP Feed" +
                            $"\n2. {tcp_listener.IP_Filter_Indicator} IP Address Filter" +
                            $"\n3. {tcp_listener.Severity_Filter_Indicator} Severity Filter\nChoice: ", 1, 4);

                        switch (menu_choice)
                        {
                            case 1: //Toggle
                                if (tcp_listener.Live_Feed_Running)
                                {
                                    tcp_listener.stop_live_feed(false);
                                }
                                else
                                {
                                    tcp_listener.start_live_feed();
                                }
                                break;
                            case 2: //IP Address
                                if (!tcp_listener.IP_Filtered)
                                {
                                    tcp_listener.set_ip_filter(Inputter.input_string("IP Address: "));
                                    if (tcp_listener.IP_Filtered)
                                    {
                                        Console.WriteLine($"Filtering to IP: {tcp_listener.Filtered_IP} "); //Output the new value of the IP Address to ensure the user knows it has changed.
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("There is already a filter, deleting filter.");
                                    tcp_listener.delete_ip_filter();
                                }
                                Console.Write("Press enter to continue...");
                                Console.ReadLine();
                                break;
                            case 3: // Severity
                                if (!tcp_listener.Severity_Filtered)
                                {
                                    for (int i = 0; i < config.Severity_Name.Length; i++)
                                    {
                                        Console.WriteLine($"{i + 1}. {config.Severity_Name[i]}");
                                    }
                                    tcp_listener.set_severity_filter(Inputter.input_int("Severity Level: ", 1, config.Severity_Name.Length) - 1);
                                }
                                else
                                {
                                    Console.WriteLine("There is already a filter, deleting filter.");
                                    tcp_listener.delete_severity_filter();
                                }
                                Console.Write("Press enter to continue...");
                                Console.ReadLine();
                                break;
                            default: // Catchall.
                                Console.WriteLine("Error, invalid input.");
                                break;
                        }

                        menu_choice = 0;
                        break;

                    case 7: // Configure IP / Port / Colours.
                        tcp_listener.stop_live_feed(true);
                        udp_listener.stop_live_feed(true);
                        if (tcp_listener.Running || udp_listener.Running) //If any listeners are running.
                        {
                            if (udp_listener.Running)
                            {
                                udp_listener.stop_listener(); //Stop the listener.
                                udp_listener.Rerun_Indicator = true;
                                Console.WriteLine($"{udp_listener.Listener_Type} Listener stopped.");
                            }
                            if (tcp_listener.Running)
                            {
                                tcp_listener.stop_listener(); //Stop the listener.
                                tcp_listener.Rerun_Indicator = true;
                                Console.WriteLine($"{tcp_listener.Listener_Type} Listener stopped.");
                            }
                            Console.Write("This was done to prevent any errors while changing the config, these will be restarted after configuration.\nPress enter to continue..."); //Explain why we have done this.
                            Console.ReadLine();
                            Console.Clear();
                        }

                        menu_choice = Inputter.input_int("1. Configure IP\n2. Port\n3. Colours\nChoice: ", 1, 3);
                        Console.Clear();
                        switch (menu_choice)
                        {
                            case 1: //Configure IP
                                config.Ip_Address = Inputter.input_string("IP Address: ");
                                Console.Write("Writing...");
                                config.write_config(); //Write the changes made above to the disk.
                                Console.WriteLine($"Your current IP Address is now: {config.Ip_Address} "); //Output the new value of the IP Address to ensure the user knows it has changed.

                                Console.Write("Press enter to continue...");
                                Console.ReadLine();
                                break;

                            case 2: //Port
                                config.Port = Inputter.input_int("Port Number (1 - 65535): ", 1, 65535);
                                Console.Write("Writing...");
                                config.write_config(); //Write the changes made above to the disk.
                                Console.WriteLine($"Your current port is now: {config.Port}"); //Output the new value of the Port to ensure the user knows it has changed.

                                Console.Write("Press enter to continue...");
                                Console.ReadLine();
                                break;

                            case 3: //Colours.
                                for (int i = 0; i < config.Severity_Name.Length; i++)
                                {
                                    Console.WriteLine($"{i + 1}. {config.Severity_Name[i]} - {(ConsoleColor)config.Severity_Colour[i]}");
                                }

                                menu_choice = Inputter.input_int("Which severity colour are you changing?: ", 1, config.Severity_Name.Length);
                                Console.Clear();

                                Console.WriteLine($"The {config.Severity_Name[menu_choice - 1]} severity has the colour of {(ConsoleColor)config.Severity_Colour[menu_choice - 1]}, what would you like to change it to?");
                                for (int i = 0; i < colours.Length; i++)
                                {
                                    Console.WriteLine($"{i + 1}. {colours[i]}");
                                }

                                colour_choice = Inputter.input_int("Choice: ", 1, colours.Length);
                                Console.Clear();
                                config.set_config_colour(menu_choice - 1, colour_choice - 1);

                                Console.Write("Press enter to continue...");
                                Console.ReadLine();
                                break;

                            default: //Catchall.
                                Console.WriteLine("Error, invalid input.");
                                break;
                        }
                        menu_choice = 0;
                        udp_listener.recheck_config(config);
                        tcp_listener.recheck_config(config);
                        if (udp_listener.Rerun_Indicator)
                        {
                            udp_listener.start_listener(menu.Split('\n').Length, config.Format, config.Severity_Name, config.Severity_Colour);
                        }
                        if (tcp_listener.Rerun_Indicator)
                        {
                            tcp_listener.start_listener(menu.Split('\n').Length, config.Format, config.Severity_Name, config.Severity_Colour);
                        }
                        break;

                    case 8: // Exit case.
                        tcp_listener.stop_listener();
                        udp_listener.stop_listener();
                        tcp_listener.stop_live_feed(true);
                        udp_listener.stop_live_feed(true);
                        Console.WriteLine("Writing config..."); //Save the config for redundacy. While no changes should be made that aren't yet written by this point, this is here to ensure that all changes are definitely saved.
                        config.write_config();
                        Console.WriteLine("Exiting...");
                        break;

                    default: //Catchall.
                        Console.WriteLine("Error, invalid input.");
                        break;
                }
                Console.Clear();
            } while (menu_choice != 8);
        }
    }
}
