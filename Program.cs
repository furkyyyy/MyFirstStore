using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;

namespace My_First_Store
{
    internal class TechEssentials
    {
        static string storeName = "Tech Essentials";
        static string[] itemNames = { "Wireless Earbuds", "Portable Power Bank", "Bluetooth Speaker", "Smartphone Stand", "USB-C Charging Cable (2m)" };
        static int[] itemStocks = { 30, 15, 10, 20, 30 };
        static double[] itemPrices = { 85.95, 29.99, 129.99, 19.99, 35.00 };
        static string[] itemDescriptions = { "High-quality wireless earbuds with noise cancellation.", "Compact power bank with fast charging capability.",
                "Water-resistant Bluetooth speaker with great sound quality.", "Adjustable smartphone stand for desks and tables.", "Durable, fast-charging USB-C cable 240W." };
        static string[] itemExtraInfos = { "Manufacturer: Beats", "Manufacturer: PowerPlus", "Manufacturer: Marshall", "Manufacturer: StandCo", "Manufacturer: Apple" };
        static string userName = "";
        static string[] reviews = {
            "\"The best tech store I’ve ever visited!\" – John Smith",
            "\"Excellent quality and fast delivery!\" – Sarah Johnson",
            "\"The website is so easy to use, I found what I needed instantly!\" – Emma Brown",
            "\"Fantastic customer service, they solved my issue right away!\" – Michael Lee",
            "\"Great selection of products at unbeatable prices!\" – Olivia White",
            "\"I’ve never been this satisfied with an online store before!\" – David Wilson",
            "\"Superb gadgets and top-notch quality, highly recommended!\" – Sophia Martinez",
            "\"My go-to store for the latest tech trends!\" – William Davis",
            "\"Shipping was fast, and the products are amazing!\" – Mia Garcia",
            "\"I’ll definitely come back for more tech goodies!\" – James Anderson"
        };
        static bool admin = false;
        static string password = "Csharp";
        public static void Main(string[] args)
        {
            Welcome();
            bool online = true;
            while(online)
            {
                switch (ShowMenu())
                {
                    case 1:
                        HandleShowItem();
                        break;
                    case 2:
                        HandleBuyItem();
                        break;
                    case 3:
                        HandleAdminLogin();
                        break;
                    case 4:
                        online = GoodBye();
                        break;
                    case 5:
                        if (admin) Restock();
                        break;
                    default:
                        Invalid();
                        break;
                }
            }
            
        }
        static void PrintLogo()
        {
            string[,] logo = {
                {"//", "*", "*", "*", "*", "*", "*", "*", "\\\\"},
                {"||", " ", "T", "E", "C", "H", " ", " ", "||"},
                {"||", " ", "E", "S", "S", "E", "N", " ", "||"},
                {"||", " ", "T", "I", "A", "L", "S", " ", "||"},
                {"\\\\", "*", "*", "*", "*", "*", "*", "*", "//"}
            };
            for (int i = 0; i < logo.GetLength(0); i++)
            {
                for (int j = 0; j < logo.GetLength(1); j++)
                {
                    Console.Write(logo[i, j]);
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
        static void Welcome()
        {
            PrintLogo();
            Console.WriteLine("Hi! Enter your name pls:");
            userName = Console.ReadLine();
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Welcome to {storeName}, {userName}!\nAt {storeName}, we offer a curated selection of the latest gadgets.");
            Console.ResetColor();
        }
        static void Invalid()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nInvalid option!");
            Console.ResetColor();
            ToMenu();
        }
        static void ToMenu()
        {
            Console.WriteLine("Press ENTER to return to the menu.");
            Console.ReadLine();
            Console.Clear();
        }

        static int ShowMenu()
        {
            for (int i = 0; i < itemNames.Length; i++)
            {
                Console.WriteLine($"{itemNames[i]}, Stock: {itemStocks[i]}");
            }
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nWhat would you like to do?");
            Console.WriteLine("1. View item details");
            Console.WriteLine("2. Buy an item");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("3. Admin login");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("4. Stop!");
            Console.ResetColor();
            if (admin)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("5. Restock");
                Console.ResetColor();
            }
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("\n" + RandomReview());
            Console.ResetColor();
            int choice = Convert.ToInt32(Console.ReadLine());
            Console.Clear();
            return choice;
        }
        static string RandomReview()
        {
            Random review = new Random();
            int i = review.Next(reviews.Length);
            return reviews[i];
        }

        static void HandleShowItem()
        {
            ShowAllItems(false);
            Console.WriteLine("\nChoose an item to view (1-5):");
            int itemToView = Convert.ToInt32(Console.ReadLine()) - 1;
            Console.Clear();
            ShowItem(itemToView);
        }
        static void ShowAllItems(bool showPrices)
        {
            for (int i = 0; i < itemNames.Length; i++)
            {
                if (showPrices)
                {
                    Console.WriteLine($"{i + 1}. {itemNames[i]} - Price: {itemPrices[i]:F2}EU");
                }
                else
                {
                    Console.WriteLine($"{i + 1}. {itemNames[i]}");
                }
            }
        }
        static void ShowItem(int itemToView)
        {
            if (itemToView >= 0 && itemToView < itemNames.Length)
            {
                Console.WriteLine($"Name: {itemNames[itemToView]}");
                if (itemStocks[itemToView] > 0)
                {
                    Console.WriteLine($"Stock: {itemStocks[itemToView]}");
                }
                else
                {
                    Console.Write("Stock: ");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("SOLD OUT!");
                    Console.ResetColor();
                }
                Console.WriteLine($"Description: {itemDescriptions[itemToView]}");
                Console.WriteLine(itemExtraInfos[itemToView]);
                ToMenu();
            }
            else
            {
                Invalid();
            }
        }

        static void HandleBuyItem()
        {
            ShowAllItems(true);
            Console.WriteLine("\nChoose the item you want to buy (1-5)");
            int itemToBuy = Convert.ToInt32(Console.ReadLine()) - 1;
            if (itemToBuy >= 0 && itemToBuy < itemNames.Length && itemStocks[itemToBuy] >= 0)
            {
                if (itemStocks[itemToBuy] > 0)
                {
                    Console.WriteLine($"How many {itemNames[itemToBuy]} do you want to buy? Stock available: {itemStocks[itemToBuy]}");
                    int quantityToBuy = Convert.ToInt32(Console.ReadLine());
                    BuyItem(itemToBuy, quantityToBuy);
                }
                else
                {
                    Console.Write($"I'm sorry to inform you that the {itemNames[itemToBuy]} are ");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("SOLD OUT! ");
                    Console.ResetColor();
                    Console.WriteLine("Please wait for restocking...");
                }
                ToMenu();
            }
            else
            {
                Invalid();
            }
        }
        static void BuyItem(int itemToBuy, int quantityToBuy)
        {
            if (quantityToBuy > itemStocks[itemToBuy])
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nError: You can't buy more than the available stock of {itemStocks[itemToBuy]}");
                Console.ResetColor();
            }
            else
            {
                double totalPrice = quantityToBuy * itemPrices[itemToBuy];
                double totalPriceWithTax = totalPrice * 1.21;
                itemStocks[itemToBuy] -= quantityToBuy;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"You have successfully bought {quantityToBuy} {itemNames[itemToBuy]}.");
                Console.WriteLine($"Total price (without tax): {totalPrice:F2}EU");
                Console.WriteLine($"Total price (with 21% tax): {totalPriceWithTax:F2}EU");
                Console.ResetColor();
            }
        }

        static void HandleAdminLogin()
        {
            if (admin)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("You are already logged in as an admin.");
                Console.ResetColor();
                ToMenu();
            }
            else
            {
                Console.WriteLine("Please enter the admin password:");
                string attempt = Console.ReadLine();
                AdminLogin(userName, attempt);
                Console.ResetColor();
                ToMenu();
            }
        }
        static void AdminLogin(string userName, string attempt) 
        {
            if (attempt.Trim() == password)
            {
                admin = true;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{userName} logged in successfully! You are now an admin.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nIncorrect password. Access denied!");
            }
        }

        static bool GoodBye()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"Hey {userName}, you disconnected!\nWe'll see you later!");
            Console.ResetColor();
            return false;
        }

        static void Restock()
        {
            Console.WriteLine("Select an item to restock");
            for (int i = 0; i < itemNames.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {itemNames[i]} - Current Stock: {itemStocks[i]}");
            }
            int itemToRestock = Convert.ToInt32(Console.ReadLine()) - 1;
            if (itemToRestock >= 0 && itemToRestock < itemNames.Length)
            {
                Console.WriteLine($"Enter the quantity to add to {itemNames[itemToRestock]}:");
                int quantityToAdd = Convert.ToInt32(Console.ReadLine());
                itemStocks[itemToRestock] += quantityToAdd;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Stock updated! {itemNames[itemToRestock]} now has {itemStocks[itemToRestock]} units.");
                Console.ResetColor();
                ToMenu();
            }
            else
            {
                Invalid();
            }
        }
    }
}
