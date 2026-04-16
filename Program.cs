using System;

namespace EskomSimulation
{
    class Program
    {
        static void Main(string[] args)
        {
            Eskom eskomOffice = new Eskom();
            Client user = new Client();

            // 1. Declare homeMeter out here so all 'cases' can see it
            Meter homeMeter = null;

            Console.WriteLine("--- Welcome to the Electricity System ---");
            Console.Write("Enter your Meter Number to begin: ");
            string meterNum = Console.ReadLine();

            // 2. Validate with Eskom
            if (eskomOffice.VerifyMeter(meterNum))
            {
                // Assign the actual meter object here
                homeMeter = new Meter(meterNum);

                Appliance[] myAppliances = {
                    new Appliance("Kettle", 1.5),
                    new Appliance("Heater", 3.0),
                    new Appliance("Lights", 0.2)
                };

                bool sessionActive = true;
                while (sessionActive)
                {
                    Console.WriteLine("\n========================================");
                    // Use 'homeMeter' here - it works now because it's in scope!
                    Console.WriteLine($"METER: {homeMeter.MeterNumber} | UNITS: {homeMeter.AvailableUnits:F2}");
                    Console.WriteLine("========================================");
                    Console.WriteLine("1. Load Credit (Rands)");
                    Console.WriteLine("2. Buy Electricity Token");
                    Console.WriteLine("3. Toggle Appliances (On/Off)");
                    Console.WriteLine("4. Simulate 1 Minute of Usage");
                    Console.WriteLine("5. Exit");
                    Console.Write("\nSelect: ");

                    string input = Console.ReadLine();

                    switch (input)
                    {
                        case "1":
                            user.LoadCredit();
                            break;

                        case "2":
                            // Eskom generates the code
                            string token = eskomOffice.GenerateToken(user, meterNum);

                            if (token != "FAILED")
                            {
                                homeMeter.LoadToken(token);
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
                            break;
                    }
                }
            }
            else
            {
                // This 'else' belongs to the 'if (eskomOffice.VerifyMeter...)'
                Console.WriteLine("Error: Meter number not recognized by Eskom.");
            }
        }

        static void ToggleMenu(Appliance[] apps)
        {
            Console.WriteLine("\n--- Appliance Control ---");
            for (int i = 0; i < apps.Length; i++)
            {
                Console.WriteLine($"{i}. {apps[i].Name} ({(apps[i].IsOn ? "ON" : "OFF")})");
            }
            Console.Write("Toggle which number? ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice < apps.Length)
            {
                apps[choice].IsOn = !apps[choice].IsOn;
            }
        }
    }
}
