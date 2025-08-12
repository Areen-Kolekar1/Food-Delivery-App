using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodOrderingApp
{
    // This class defines a menu item with properties like ID, Name, and Price.
    // It's used to store individual food items.
    public class MenuItem
    {
        public int Id { get; set; }          // Unique identifier for the menu item
        public string Name { get; set; }      // Name of the menu item (e.g., Pizza)
        public double Price { get; set; }     // Price of the item in INR
    }
}