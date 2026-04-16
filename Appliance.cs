using System;
using System.Collections.Generic;
using System.Text;

namespace EskomSimulation
{
    internal class Appliance
    {
        public string Name { get; set; }
        public double ConsumptionPerMin { get; set; }
        public bool IsOn { get; set; }

        public Appliance(string name, double consumption)
        {
            Name = name;
            ConsumptionPerMin = consumption;
            IsOn = false; //This says the Appliances are OFF
        }
        //Method to toggle the appliance on and off
        public void Toggle()
        {
            IsOn = !IsOn;
        }
    }
}
