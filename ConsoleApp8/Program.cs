using System;

namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Neçə kitab əlavə etmək istəyirsiniz? ");
            int n = int.Parse(Console.ReadLine());

            Book[] books = new Book[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n{i + 1}. kitab üçün məlumatları daxil edin:");

                Console.Write("Ad: ");
                string name = Console.ReadLine();

                Console.Write("Qiymət: ");
                int price = int.Parse(Console.ReadLine());

                Console.Write("Say: ");
                int count = int.Parse(Console.ReadLine());

                Console.Write("Janr: ");
                string genre = Console.ReadLine();

              
                books[i] = new Book(name, price, count, genre);

            }

            while (true)
            {
                Console.WriteLine("    MENU:   ");
                Console.WriteLine("1. Kitabları qiymətə görə filterlə");
                Console.WriteLine("2. Bütün kitabları göstər");
                Console.WriteLine("0. Proqramı bağla");
                Console.Write("Seçiminiz: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Minimum qiymət daxil edin: ");
                        int minPrice = int.Parse(Console.ReadLine());
                        Console.Write("Maksimum qiymət daxil edin: ");
                        int maxPrice = int.Parse(Console.ReadLine());

                        Console.WriteLine("\nFilter nəticəsi:");
                        foreach (var book in books)
                        {
                            if (book.Price >= minPrice && book.Price <= maxPrice)
                            {
                                Console.WriteLine(book.Detail());
                              
                            }
                        }
                        break;

                    case "2":
                        Console.WriteLine("\nBütün kitablar:");
                        foreach (var book in books)
                        {
                            Console.WriteLine(book.Detail());
                            
                        }
                        break;

                    case "0":
                        Console.WriteLine("Proqram bağlanır...");
                        return; 
                                

                    default:
                        Console.WriteLine("Yanlış seçim etdiniz!");
                        break;
                }
            }









            //Product product = new Product("Laptop", 1500, 3);

            //Console.WriteLine(product.Detail()); 

            //Console.WriteLine("Endirimli qiymət: " + product.GetDiscount(10));

        }
    }

    class Product
    {
        public string Name;
        public int Price;
        public int Count;

       
        public Product(string name, int price, int count)
        {
            Name = name;
            Price = price;
            Count = count;
        }

        public string Detail()
        {
            return $"Məhsul: {Name}\nQiymət: {Price} AZN\nSay: {Count}";
        }

        
        public double GetDiscount(int percentage)
        {
            double discountedPrice = Price - (Price * percentage / 100.0);
            return discountedPrice;
        }
    }


    class Book : Product
    {
        public string Genre;

        public Book(string name, int price, int count, string genre) : base(name, price, count)
        {
            if (string.IsNullOrWhiteSpace(genre)) Console.WriteLine("Bosh qala bilmez"); 
            Genre = genre;
        }

        public string Detail()
        {
            return $"Kitab: {Name}\nQiymət: {Price} AZN\nSay: {Count}\nJanr: {Genre}";
        }
    }
}

