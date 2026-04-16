using System;
using System.Diagnostics.Metrics;
using System.Reflection.Metadata;

namespace EskomSimulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //These are the actors
            Eskom eskomOffice = new Eskom();
            Client user = new Client();

            //Identify the client meter
            Console.WriteLine("--- Welcome to the Electricity System ---");
            Console.Write("Enter your Meter Number to begin: ");
            string meterNum = Console.ReadLine();

            //Ask if meter number exists in Eskoms system
            if (eskomOffice.VerifyMeter(meterNum))
            {
                Meter homeMeter = new Meter(meterNum);
            }
            //Initialize appliances
            Appliance[] myAppliances = {
                    new Appliance("Kettle", 1.5),
                    new Appliance("Heater", 3.0),
                    new Appliance("Lights", 0.2)
                };

            bool sessionActive = true;

            while (sessionActive)
            { 
                Console.WriteLine("\n========================================");
                Console.WriteLine($"METER: {homeMeter.MeterNumber} | UNITS: {homeMeter.AvailableUnits:F2}");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Load Credit (Rands)");
                Console.WriteLine("2. Buy Electricity Token");
                Console.WriteLine("3. Toggle Appliances (On/Off)");
                Console.WriteLine("4. Simulate 1 Minute of Usage");
                Console.WriteLine("5. Exit");
                Console.Write("\nSelect an option: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        user.LoadCredit();
                        break;

                    case "2":
                        string token = eskomOffice.GenerateToken(user, meterNum);

                        if (token != "FAILED")
                        {
                            homeMeter.LoadToken(token);
                        }
                }
                break;

                     case "3":
                        ToggleMenu(myAppliances);
                        break;

                     case "4":
                        homeMeter.DepleteUnits(myAppliances);
                        break;

                     case "5":
                        sessionActive = false;
                        Console.WriteLine("System shutting down...");
                        break;
                default:
                    Console.WriteLine("Invalid selection.");
                    break;
                }
            }
        }
        else
            {
                Console.WriteLine("Error: Meter number not recognized by Eskom.");
            }
        static void ToggleMenu(Appliance[] apps)
        {
            Console.WriteLine("\n--- Appliance Control ---");
            for (int i = 0; i < apps.Length; i++)
            {
                string status = apps[i].IsOn ? "ON" : "OFF";
                Console.WriteLine($"{i}. {apps[i].Name} is currently {status}");
            }
            Console.Write("Enter number to toggle: ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice < apps.Length)
            {
                apps[choice].IsOn = !apps[choice].IsOn;
                Console.WriteLine($"{apps[choice].Name} is now {(apps[choice].IsOn ? "ON" : "OFF")}");
            }
        }
    }
}
