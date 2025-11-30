using System.Collections.Generic;
using System.IO;
using DTO;

namespace DAL
{
    public class CustomerDAL
    {
        public void AddCustomer(Customer customer)
        {
            FileStream fin = new FileStream("customers.txt", FileMode.Append);
            StreamWriter finwriter = new StreamWriter(fin);
            string data = $"{customer.Name},{customer.Email},{customer.Address},";

            if (customer.Items.Count > 0)
            {
                for (int i = 0; i < customer.Items.Count; i++)
                {
                    data += $"{customer.Items[i].Name}{customer.Items[i].Quantity}-";
                }
            }
            else
            {
                data += "No items ordered";
            }

            finwriter.WriteLine(data);
            finwriter.Close();
            fin.Close();
        }

        public List<Customer> GetCustomers()
        {
            List<Customer> list = new List<Customer>();
            FileStream fout = new FileStream("customers.txt", FileMode.Open);
            StreamReader streamreader = new StreamReader(fout);
            string data;

            while ((data = streamreader.ReadLine()) != null)
            {
                string[] customer = data.Split(',');

                Customer custobj = new Customer
                {
                    Name = customer[0],
                    Email = customer[1],
                    Address = customer[2],
                    Items = new List<Item>()
                };

                for (int i = 3; i < customer.Length; i++)
                {
                    string[] itemDetails = customer[i].Split('-');

                    custobj.Items.Add(new Item
                    {
                        Name = itemDetails[0],
                        Quantity = itemDetails[1]
                    });
                }

                list.Add(custobj);
            }

            return list;
        }
    }
}
