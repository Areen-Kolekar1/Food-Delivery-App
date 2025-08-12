using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;

namespace FoodOrderingApp
{
    // Prints a detailed invoice on the console with item details, total, discount, payment method, and delivery agent.
    public class InvoiceGenerator
    {
        public void PrintInvoice(List<OrderItem> orderList, double total, double discountedTotal, string paymentMethod, string deliveryPartner)
        {
            Console.WriteLine("\n----- INVOICE -----");
            foreach (var order in orderList)
            {
                Console.WriteLine($"{order.Item.Name} x {order.Quantity} = ₹{order.GetTotal()}");
            }
            Console.WriteLine($"Total: ₹{total}");
            if (discountedTotal < total)
                Console.WriteLine($"Discounted Total: ₹{discountedTotal}");
            Console.WriteLine($"Payment Mode: {paymentMethod}");
            Console.WriteLine($"Delivery Partner: {deliveryPartner}");
            Console.WriteLine("-------------------\n");
        }
    }
}