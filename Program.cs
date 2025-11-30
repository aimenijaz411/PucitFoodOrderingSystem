using System;
using System.Collections.Generic;
using System.IO;
using DTO;
using DAL;

namespace PucitFoodOrderingSystem
{
    public class Program
    {
        static void Main()
        {
            FileStream fc = new FileStream("customers.txt", FileMode.Create);
            FileStream fi = new FileStream("items.txt", FileMode.Create);
            fc.Close();
            fi.Close();

            CustomerDAL customerDAL = new CustomerDAL();
            ItemDAL itemDAL = new ItemDAL();
            OrderProcessing orderProcessor = new OrderProcessing();

            while (true)
            {
                Console.WriteLine("\nEnter Customer Details (press 0 to exit):");

                Console.Write("Name: ");
                string name = Console.ReadLine();
                if (name == "0") break;

                Customer customer = new Customer { Name = name };

                Console.Write("Email: ");
                customer.Email = Console.ReadLine();

                Console.Write("Address: ");
                customer.Address = Console.ReadLine();

                List<Item> items = new List<Item>();

                while (true)
                {
                    Console.WriteLine("\nEnter Item Details:");

                    Console.Write("Item Name (press 1 to exit adding): ");
                    string itemName = Console.ReadLine();
                    if (itemName == "1") break;

                    Console.Write("Item Quantity: ");
                    string itemQuantity = Console.ReadLine();

                    Item item = new Item { Name = itemName, Quantity = itemQuantity };
                    items.Add(item);
                    itemDAL.AddItem(item);
                }

                orderProcessor.Order(customer, items);
                customerDAL.AddCustomer(customer);
                orderProcessor.PrintOrder(customer);
            }

            Console.ReadLine();
        }
    }
}
