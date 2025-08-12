using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodOrderingApp
{
    // Handles customer payment input and returns the selected payment method as a string.
    public class PaymentProcessor
    {
        public string ProcessPayment()
        {
            Console.WriteLine("Select Payment Method: 1. Cash  2. UPI");
            string input = Console.ReadLine();
            return input == "2" ? "UPI" : "Cash";
        }
    }
}