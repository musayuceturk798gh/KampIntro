using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Metotlar
{
    class SepetManager
    {
        //naming convention
        //syntax
        public void Add(Product product)
        {
            Console.WriteLine("Tebrikler. " + product.Name + " ürünü sepete eklendi.");
        }

        public void Add2(string productName, string description, double price, int stockAmount)
        {
            Console.WriteLine("Tebrikler. " + productName + " ürünü sepete eklendi.");
        }
    }
}
