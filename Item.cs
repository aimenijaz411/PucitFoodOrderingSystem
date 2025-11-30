using System;

namespace DTO
{
    public class Item
    {
        private string name;
        private string quantity;

        public string Name
        {
            get {
                return name; 
            }
            set { 
                name = value ?? string.Empty; 
            }
        }

        public string Quantity
        {
            get { 
                return quantity; 
            }
            set {
                quantity = value ?? string.Empty; 
            }
        }

        public override string ToString()
        {
            return $"{name} {quantity}";
        }
    }
}
