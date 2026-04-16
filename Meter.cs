using System;
using System.Collections.Generic;
using System.Text;

namespace EskomSimulation
{
    internal class Meter
    {
        public string MeterNumber { get; private set; }
        public double AvailableUnits { get; private set; }

        private double maxCapacity = 100.0;

        public Meter(string number)
        {
            MeterNumber = number;
            AvailableUnits = 0.0;
        }
        //Accept token data from Eskom and add the units to the meter
        public void LoadToken(string tokenData)
        {
            string[] parts = tokenData.Split('|');

            if (parts.Length == 2)
            {
                double unitsToAdd = double.Parse(parts[1]);
                AvailableUnits += unitsToAdd;

                Console.WriteLine("\n[METER] Accessing Eskom Server...");
                Console.WriteLine($"[METER] Success! {unitsToAdd:F2} units added to your meter.");
            }
        }
        //Use units from the meter based on the appliances that are currently on. 
        public void DepleteUnits(Appliance[] appliances)
        {
            double totalMinuteUsage = 0;

            // Calculate how much energy all "ON" appliances use
            foreach (Appliance app in appliances)
            {
                if (app.IsOn)
                {
                    totalMinuteUsage += app.ConsumptionPerMin;
                }
            }

            if (totalMinuteUsage > 0)
            {
                if (AvailableUnits >= totalMinuteUsage)
                {
                    AvailableUnits -= totalMinuteUsage;
                    Console.WriteLine($"\n[METER] 1 minute passed. Used {totalMinuteUsage:F2} units.");
                }
                else
                {
                    // If not enough units, turn everything off
                    AvailableUnits = 0;
                    Console.WriteLine("\n[!!!] POWER CUT: 0 UNITS REMAINING. ALL APPLIANCES TURNED OFF.");
                    foreach (Appliance app in appliances)
                    {
                        app.IsOn = false;
                    }
                }
            }
            else
            {
                Console.WriteLine("\n[METER] No appliances are currently ON. 0 units used.");
            }
            //10% warning
            CheckLowUnits();
        }
        
        private void CheckLowUnits()
        {
            // If units are less than 10% of capacity (10 units in this case)
            if (AvailableUnits > 0 && AvailableUnits <= (maxCapacity * 0.10))
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"\n*** WARNING: LOW UNITS! ({AvailableUnits:F2} remaining) ***");
                Console.ResetColor();
            }
        }
    }
    }
