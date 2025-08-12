using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodOrderingApp
{
    // This class represents an item that has been ordered.
    // It includes a MenuItem and the quantity ordered.
    public class OrderItem
    {
        public MenuItem Item { get; set; }
        public int Quantity { get; set; }

        // This method calculates the total price for a specific item based on its price and quantity.
        public double GetTotal()
        {
            return Item.Price * Quantity;
        }
    }
}