using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodOrderingApp
{
    // Applies a simple discount logic: if the order total is over ₹500, apply a flat ₹50 discount.
    public class DiscountManager
    {
        public double ApplyDiscount(double total)
        {
            if (total > 500)
            {
                Console.WriteLine("Flat discount of ₹50 applied.");
                return total - 50;
            }
            return total;
        }
    }
}
