using System;
using System.Collections.Generic;

namespace Store
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== BARKÁCS BOLT RENDSZER ===\n");

            string filePath = "products.csv";
            List<Store> products = FileManager.LoadProducts(filePath);

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n╔════════════════════════════════╗");
                Console.WriteLine("║       FŐMENÜ - VÁLASZTÁS       ║");
                Console.WriteLine("╚════════════════════════════════╝");
                Console.WriteLine("1 - Termékek listázása");
                Console.WriteLine("2 - Vásárlás");
                Console.WriteLine("3 - Visszárú");
                Console.WriteLine("4 - Akciós árak (random)");
                Console.WriteLine("5 - Készlet újratöltés");
                Console.WriteLine("6 - Mentés fájlba");
                Console.WriteLine("0 - Kilépés");
                Console.Write("\nVálasztás: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ListProducts(products);
                        break;

                    case "2":
                        BuyProduct(products);
                        break;

                    case "3":
                        ReturnProduct(products);
                        break;

                    case "4":
                        ShowDiscounts(products);
                        break;

                    case "5":
                        RestockProduct(products);
                        break;

                    case "6":
                        FileManager.SaveProducts(filePath, products);
                        break;

                    case "0":
                        Console.WriteLine("\nViszlát!");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("\nÉrvénytelen választás!");
                        break;
                }
            }
        }

        static void ListProducts(List<Store> products)
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    TERMÉKEK LISTÁJA                        ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

            for (int i = 0; i < products.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {products[i].ToString()}");
            }
        }

        static void BuyProduct(List<Store> products)
        {
            ListProducts(products);
            Console.Write("\nMelyik terméket szeretnéd megvenni? (sorszám): ");
            
            try
            {
                int index = int.Parse(Console.ReadLine()) - 1;

                if (index >= 0 && index < products.Count)
                {
                    Console.Write("Mennyiség: ");
                    int quantity = int.Parse(Console.ReadLine());

                    if (quantity > 0)
                    {
                        products[index].Buy(quantity);
                    }
                    else
                    {
                        Console.WriteLine("A mennyiségnek pozitívnak kell lennie!");
                    }
                }
                else
                {
                    Console.WriteLine("Érvénytelen termék sorszám!");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Kérlek számot adj meg!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hiba történt: {ex.Message}");
            }
        }

        static void ReturnProduct(List<Store> products)
        {
            ListProducts(products);
            Console.Write("\nMelyik terméket szeretnéd visszahozni? (sorszám): ");
            
            try
            {
                int index = int.Parse(Console.ReadLine()) - 1;

                if (index >= 0 && index < products.Count)
                {
                    Console.Write("Mennyiség: ");
                    int quantity = int.Parse(Console.ReadLine());

                    if (quantity > 0)
                    {
                        products[index].Return(quantity);
                    }
                    else
                    {
                        Console.WriteLine("A mennyiségnek pozitívnak kell lennie!");
                    }
                }
                else
                {
                    Console.WriteLine("Érvénytelen termék sorszám!");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Kérlek számot adj meg!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hiba történt: {ex.Message}");
            }
        }

        static void ShowDiscounts(List<Store> products)
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                      AKCIÓS ÁRAK                           ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝");

            foreach (Store product in products)
            {
                product.Discount();
            }
        }

        static void RestockProduct(List<Store> products)
        {
            ListProducts(products);
            Console.Write("\nMelyik terméket szeretnéd újratölteni? (sorszám vagy 'all' mindhez): ");
            
            string input = Console.ReadLine();
            
            if (input.ToLower() == "all")
            {
                int count = 0;
                foreach (Store product in products)
                {
                    product.Restock();
                    count++;
                }
                Console.WriteLine($"\n Összesen {count} termék újratöltve!");
            }
            else
            {
                try
                {
                    int index = int.Parse(input) - 1;

                    if (index >= 0 && index < products.Count)
                    {
                        products[index].Restock();
                    }
                    else
                    {
                        Console.WriteLine("Érvénytelen termék sorszám!");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Érvénytelen bemenet!");
                }
            }
        }
    }
}
