using System;
using System.Collections.Generic;
using System.Text;

namespace EskomSimulation
{
    internal class Client
    {
        //Store money in Rands
        public double Wallet { get; set; }

        public Client()
        {
            Wallet = 0.0; // Start with 0 Rands
        }

        //Add money to wallet
        public void LoadCredit()
        {
            Console.WriteLine("\n--- BANKING INTERFACE ---");
            Console.WriteLine($"Current Credit Available: R{Wallet:F2}");

            Console.Write("Enter amount to deposit (R): ");
            if (double.TryParse(Console.ReadLine(), out double deposit))
            {
                Wallet += deposit;
                Console.WriteLine($"Success! New Balance: R{Wallet:F2}");
            }
            else
            {
                Console.WriteLine("Invalid amount entered.");
            }
        }
    }
}
