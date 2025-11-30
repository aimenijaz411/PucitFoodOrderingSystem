using System;
using System.Collections.Generic;

namespace DTO
{
    public class Customer
    {
        private string name;
        private string email;
        private string address;
        private List<Item> items = new List<Item>();

        public string Name
        {
            get { 
                return name; 
            }
            set { 
                name = value ?? string.Empty;
            }
        }

        public string Email
        {
            get {
                return email; 
            }
            set { 
                email = value ?? string.Empty; 
            }
        }

        public string Address
        {
            get { 
                return address; 
            }
            set {
                address = value ?? string.Empty; 
            }
        }

        public List<Item> Items
        {
            get { 
                return items; 
            }
            set { 
                items = value ?? new List<Item>(); 
            }
        }

        public override string ToString()
        {
            string itemsList = items.Count > 0 ? string.Join(" ", items) : "No items ordered";
            return $"{Name} {Email} {Address} {itemsList}";
        }
    }
}
