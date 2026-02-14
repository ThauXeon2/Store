using System;

namespace Store
{
    public class Store
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }
        public double Size { get; set; }
        public int Stock { get; set; }
        public int MaxStock { get; set; }
        public int Price { get; set; }
        public bool Available { get; set; }

        public Store(string type, string name, string color, double size, int stock, int maxStock, int price, bool available)
        {
            Type = type;
            Name = name;
            Color = color;
            Size = size;
            Stock = stock;
            MaxStock = maxStock;
            Price = price;
            Available = available;
        }

        public void Buy(int quantity)
        {
            if (!Available)
            {
                Console.WriteLine($"A termék ({Name}) jelenleg nem elérhető!");
                return;
            }

            if (Stock >= quantity)
            {
                Stock -= quantity;
                double netto = Price * quantity;
                double afa = netto * 0.27;
                double brutto = netto + afa;

                Console.WriteLine($"\n--- Vásárlás sikeres ---");
                Console.WriteLine($"Termék: {Name}");
                Console.WriteLine($"Mennyiség: {quantity} db");
                Console.WriteLine($"Nettó ár: {netto} Ft");
                Console.WriteLine($"ÁFA (27%): {afa} Ft");
                Console.WriteLine($"Bruttó ár: {brutto} Ft");
                Console.WriteLine($"Készlet maradt: {Stock} db");

                if (Stock == 0)
                {
                    Available = false;
                    Console.WriteLine("Figyelem: A készlet elfogyott!");
                }
            }
            else
            {
                Console.WriteLine($"Nincs elég készlet! Csak {Stock} db van raktáron.");
            }
        }

        public void Return(int quantity)
        {
            if (Stock + quantity <= MaxStock)
            {
                Stock += quantity;
                Available = true;
                Console.WriteLine($"\n--- Visszárú sikeres ---");
                Console.WriteLine($"Termék: {Name}");
                Console.WriteLine($"Visszavett mennyiség: {quantity} db");
                Console.WriteLine($"Új készlet: {Stock} db");
            }
            else
            {
                Console.WriteLine($"Nem lehet visszavenni! Max készlet: {MaxStock}, jelenlegi: {Stock}");
            }
        }

        public void Discount()
        {
            Random rnd = new Random();
            int discountPercent = rnd.Next(10, 21);
            double discountAmount = Price * (discountPercent / 100.0);
            double newPrice = Price - discountAmount;

            Console.WriteLine($"\n--- Akciós ár ---");
            Console.WriteLine($"Termék: {Name}");
            Console.WriteLine($"Eredeti ár: {Price} Ft");
            Console.WriteLine($"Kedvezmény: {discountPercent}%");
            Console.WriteLine($"Akciós ár: {newPrice} Ft");
        }

        public void Restock()
        {
            int added = MaxStock - Stock;
            Stock = MaxStock;
            Available = true;
            Console.WriteLine($"\n--- Újratöltés ---");
            Console.WriteLine($"Termék: {Name}");
            Console.WriteLine($"Hozzáadott mennyiség: {added} db");
            Console.WriteLine($"Új készlet: {Stock} db");
        }

        public override string ToString()
        {
            string status = Available ? "Elérhető" : "Nem elérhető";
            return $"{Type} | {Name} | {Color} | {Size} cm | Készlet: {Stock}/{MaxStock} | {Price} Ft | {status}";
        }
    }
}
