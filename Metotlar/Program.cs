// See https://aka.ms/new-console-template for more information
using System;

namespace Metotlar
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 0;
            Product product1 = new Product();
            product1.Name = "Elma";
            product1.Price = 15;
            product1.Explanation = "Amasya Elması";

            Product product2 = new Product();
            product2.Name = "Karpuz";
            product2.Price = 80;
            product2.Explanation = "Diyarbakır Karpuzu";

            Product[] products = new Product[] { product1, product2 };

            //Type safe -- tip güvenli
            foreach (Product product in products)
            {
                Console.WriteLine("Ürün Adı : " + product.Name);
                Console.WriteLine("Ürün Fiyatı : " + product.Price);
                Console.WriteLine("Ürün Açıklaması : " + product.Explanation);
                Console.WriteLine("---------------------");
            }
            Console.WriteLine("---------Metotlar---------");
            //instance - örnek
            //encapsulation

            SepetManager sepetManager = new SepetManager();
            sepetManager.Add(product1);
            sepetManager.Add(product2);

            sepetManager.Add2("Armut", "Yeşil Armut", 20,10);
            sepetManager.Add2("Elma", "Amaasya Elması", 15,13);
            sepetManager.Add2("Karpuz", "Diyarbakır Karpuzu", 80,5);
        }
    }
}

//Don't repeat yourself - DRY - Clean Code - Best Practice

