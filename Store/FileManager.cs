using System;
using System.Collections.Generic;
using System.IO;

namespace Store
{
    public class FileManager
    {
        public static List<Store> LoadProducts(string filePath)
        {
            List<Store> products = new List<Store>();

            try
            {
                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    try
                    {
                        string[] data = line.Split(';');

                        string type = data[0];
                        string name = data[1];
                        string color = data[2];
                        double size = double.Parse(data[3]);
                        int stock = int.Parse(data[4]);
                        int maxStock = int.Parse(data[5]);
                        int price = int.Parse(data[6]);
                        bool available = bool.Parse(data[7]);

                        Store product = new Store(type, name, color, size, stock, maxStock, price, available);
                        products.Add(product);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Hiba a sor feldolgozása során: {line}");
                        Console.WriteLine($"Hibaüzenet: {ex.Message}");
                    }
                }

                Console.WriteLine($"Sikeresen betöltve {products.Count} termék.\n");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Hiba: A fájl nem található: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hiba a fájl beolvasása során: {ex.Message}");
            }

            return products;
        }

        public static void SaveProducts(string filePath, List<Store> products)
        {
            try
            {
                List<string> lines = new List<string>();

                foreach (Store product in products)
                {
                    string line = $"{product.Type};{product.Name};{product.Color};{product.Size};{product.Stock};{product.MaxStock};{product.Price};{product.Available}";
                    lines.Add(line);
                }

                File.WriteAllLines(filePath, lines);
                Console.WriteLine("\nTermékek sikeresen mentve!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hiba a mentés során: {ex.Message}");
            }
        }
    }
}
