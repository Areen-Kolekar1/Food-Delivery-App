namespace FoodOrderingApp
{
    // This is the main driver of the application. It manages the overall flow from ordering to invoice generation.
    internal class Program
    {
        static void Main(string[] args)
        {
            MenuManager menuManager = new MenuManager();
            DiscountManager discountManager = new DiscountManager();
            PaymentProcessor paymentProcessor = new PaymentProcessor();
            DeliveryPartner deliveryPartner = new DeliveryPartner();
            InvoiceGenerator invoiceGenerator = new InvoiceGenerator();

            List<OrderItem> orderList = new List<OrderItem>();
            menuManager.ShowMenu();

            // This loop allows the user to continuously enter items until they type 0 to finish the order.
            while (true)
            {
                Console.Write("\nEnter item ID to order (0 to finish): ");
                int id = int.Parse(Console.ReadLine());
                if (id == 0) break;

                var menuItem = menuManager.MenuList.Find(item => item.Id == id);
                if (menuItem == null)
                {
                    Console.WriteLine("Invalid item ID.");
                    continue;
                }

                Console.Write("Enter quantity: ");
                int qty = int.Parse(Console.ReadLine());
                orderList.Add(new OrderItem { Item = menuItem, Quantity = qty });
            }

            double total = 0; // Initializes the total cost variable before adding up individual order item totals.
            foreach (var order in orderList)
            {
                total += order.GetTotal();
            }

            double discountedTotal = discountManager.ApplyDiscount(total); // Applies the discount logic to the total amount and stores the final discounted total.
            string paymentMode = paymentProcessor.ProcessPayment();
            string assignedPartner = deliveryPartner.AssignPartner();
            invoiceGenerator.PrintInvoice(orderList, total, discountedTotal, paymentMode, assignedPartner);

            Console.WriteLine("Thank you for your order!"); // Displays a thank-you message at the end of the ordering process.
        }
    }
}