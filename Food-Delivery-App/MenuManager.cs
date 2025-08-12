using System;
using System.Collections.Generic;

namespace FoodOrderingApp
{
    // Manages the food menu. It holds the list of available food items and displays them to the customer.
    public class MenuManager
    {
        public List<MenuItem> MenuList = new List<MenuItem>
        {
            new MenuItem { Id = 1, Name = "Pizza", Price = 250 },
            new MenuItem { Id = 2, Name = "Burger", Price = 120 },
            new MenuItem { Id = 3, Name = "Fries", Price = 80 },
            new MenuItem { Id = 4, Name = "Pasta", Price = 200 },
            new MenuItem { Id = 5, Name = "Coke", Price = 60 }
        };

        public void ShowMenu()
        {
            Console.WriteLine("\nAvailable Menu:");
            foreach (var item in MenuList)
            {
                Console.WriteLine($"{item.Id}. {item.Name} - ₹{item.Price}");
            }
        }
    }
}