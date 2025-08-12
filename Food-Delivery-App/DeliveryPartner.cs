using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodOrderingApp
{
    // Randomly assigns a delivery partner from a predefined list (e.g., Zomato, Swiggy).
    public class DeliveryPartner
    {
        private static readonly List<string> Partners = new List<string> { "Zomato Rider", "Swiggy Agent" };
        public string AssignPartner()
        {
            Random rand = new Random();
            int index = rand.Next(Partners.Count);
            return Partners[index];
        }
    }
}
