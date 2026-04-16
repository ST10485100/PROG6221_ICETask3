using System;
using System.Collections.Generic;
using System.Text;

namespace EskomSimulation
{
    internal class Eskom
    {
        //Storing registered meters
        private string[] meterDatabase = { "12345", "67890", "11223", "99999" };

        //Check if meter exists
        public bool VerifyMeter(string meterNo)
        {
            // loop to check if the input exists in our array
            foreach (string m in meterDatabase)
            {
                if (m == meterNo) return true;
            }
            return false;
        }
        //Generate token based on amount to spend and check if client has enough money in wallet
        public string GenerateToken(Client client, string meterNo)
        {
            Console.Write("Enter amount to spend on units: R");
            double amountToSpend = double.Parse(Console.ReadLine());

            if (amountToSpend > client.Wallet)
            {
                Console.WriteLine("\n[ESKOM ERROR] Transaction Declined: Insufficient Credit.");
                Console.WriteLine($"You need R{amountToSpend - client.Wallet} more.");
                return "FAILED";
            }
            client.Wallet -= amountToSpend;

            //Calculate how many units the amount can buy (assuming R1.50 per unit)
            double unitsPurchased = amountToSpend / 1.50;

            //Generate a token
            Random rand = new Random();
            string token = $"{rand.Next(1000, 9999)}-{rand.Next(1000, 9999)}-{rand.Next(1000, 9999)}-{rand.Next(1000, 9999)}";

            Console.WriteLine("\n--- ESKOM RECEIPT ---");
            Console.WriteLine($"Meter Number: {meterNo}");
            Console.WriteLine($"Tokens: {token}");
            Console.WriteLine($"Units: {unitsPurchased:F2}");
            Console.WriteLine("---------------------");

            return $"{token}|{unitsPurchased}";

        }
        
    }   
}
