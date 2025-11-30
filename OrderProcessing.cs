using System;
using System.Collections.Generic;
using DTO;
namespace PucitFoodOrderingSystem
{
    public class OrderProcessing
    {
        public void Order(Customer customer, List<Item> items)
        {
            customer.Items = items;
            Console.WriteLine($"\nOrder placed successfully for {customer.Name}.");
        }

        public void PrintOrder(Customer customer)
        {
            Console.WriteLine($"\nOrder Details for {customer.Name}:");

            if (customer.Items.Count > 0)
            {
                for (int i = 0; i < customer.Items.Count; i++)
                {
                    Console.WriteLine($"{customer.Items[i].Name}: {customer.Items[i].Quantity}");
                }
            }
            else
            {
                Console.WriteLine("No items ordered.");
            }
        }
    }
}
