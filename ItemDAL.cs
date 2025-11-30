using System.Collections.Generic;
using System.IO;
using DTO;

namespace DAL
{
    public class ItemDAL
    {
        public void AddItem(Item item)
        {
            using (StreamWriter writer = new StreamWriter("items.txt", true))
            {
                writer.WriteLine($"{item.Name},{item.Quantity}");
            }
        }

        public List<Item> GetItems()
        {
            List<Item> list = new List<Item>();

            using (StreamReader reader = new StreamReader("items.txt"))
            {
                string data;
                while ((data = reader.ReadLine()) != null)
                {
                    string[] itemData = data.Split(',');

                    if (itemData.Length == 2)
                    {
                        list.Add(new Item
                        {
                            Name = itemData[0],
                            Quantity = itemData[1]
                        });
                    }
                }
            }
            return list;
        }
    }
}
