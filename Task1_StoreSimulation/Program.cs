using System;
using System.Collections.Generic;
using System.Linq;

namespace Task1_StoreSimulation
{
    public struct Product
    {
        public string Name;
        public int Price;
        public int Quantity;

        public Product(string name, int price, int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }
    }

    public class Customer
    {
        public int CardNumber { get; }
        public int Money { get; private set; }
        public int TotalSpent { get; private set; }
        public int ItemsBought { get; private set; }

        public Customer(int cardNumber, int initialMoney)
        {
            CardNumber = cardNumber;
            Money = initialMoney;
            TotalSpent = 0;
            ItemsBought = 0;
        }

        public bool CanAfford(int price) => Money >= price;

        public void Buy(int price)
        {
            Money -= price;
            TotalSpent += price;
            ItemsBought++;
        }
    }

    public class Store
    {
        private readonly List<Product> _products;
        public int Profit { get; private set; }

        public Store(IEnumerable<Product> products)
        {
            _products = new List<Product>(products);
            Profit = 0;
        }

        public bool HasAvailableProducts() => _products.Any(p => p.Quantity > 0);

        public bool TrySellRandomProduct(Customer customer, Random rnd)
        {
            var availableIndices = new List<int>();
            for (int i = 0; i < _products.Count; i++)
            {
                if (_products[i].Quantity > 0 && customer.CanAfford(_products[i].Price))
                {
                    availableIndices.Add(i);
                }
            }

            if (availableIndices.Count == 0)
                return false;

            int chosenIndex = availableIndices[rnd.Next(availableIndices.Count)];
            Product product = _products[chosenIndex];

            product.Quantity -= 1;
            _products[chosenIndex] = product;

            customer.Buy(product.Price);
            Profit += product.Price;

            return true;
        }
    }

    internal class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Random rnd = new Random();

            int customerCount = ReadCustomerCount();
            List<Customer> customers = CreateCustomers(customerCount, rnd);
            Store store = CreateStore(rnd);

            RunSimulation(store, customers, rnd);
            PrintResults(store, customers);
        }

        private static int ReadCustomerCount()
        {
            while (true)
            {
                Console.Write("Введіть кількість покупців: ");
                if (int.TryParse(Console.ReadLine(), out int count) && count > 0)
                    return count;

                Console.WriteLine("Введіть коректне додатне ціле число.");
            }
        }

        private static List<Customer> CreateCustomers(int count, Random rnd)
        {
            var list = new List<Customer>();
            var usedCards = new HashSet<int>();

            for (int i = 0; i < count; i++)
            {
                int card;
                do
                {
                    card = rnd.Next(1, 1001);
                } while (!usedCards.Add(card));

                int startMoney = rnd.Next(1000, 10_001);
                list.Add(new Customer(card, startMoney));
            }

            return list;
        }

        private static Store CreateStore(Random rnd)
        {
            var products = new List<Product>
            {
                new Product("Хліб", 35, rnd.Next(5, 25)),
                new Product("Молоко", 48, rnd.Next(5, 25)),
                new Product("Сир", 140, rnd.Next(3, 20)),
                new Product("Кава", 220, rnd.Next(3, 15)),
                new Product("Шоколад", 65, rnd.Next(5, 30)),
                new Product("Олія", 90, rnd.Next(4, 20)),
                new Product("Макарони", 55, rnd.Next(5, 25)),
                new Product("Чай", 85, rnd.Next(4, 20))
            };

            return new Store(products);
        }

        private static void RunSimulation(Store store, List<Customer> customers, Random rnd)
        {
            while (store.HasAvailableProducts())
            {
                bool anyPurchaseInRound = false;

                foreach (var customer in customers)
                {
                    if (!store.HasAvailableProducts())
                        break;

                    if (store.TrySellRandomProduct(customer, rnd))
                    {
                        anyPurchaseInRound = true;
                    }
                }

                if (!anyPurchaseInRound)
                    break;
            }
        }

        private static void PrintResults(Store store, List<Customer> customers)
        {
            Console.WriteLine("\n--- Результати симуляції ---");
            Console.WriteLine($"Прибуток магазину: {store.Profit}");

            var maxItemsCustomer = customers.OrderByDescending(c => c.ItemsBought).FirstOrDefault();
            var maxSpentCustomer = customers.OrderByDescending(c => c.TotalSpent).FirstOrDefault();

            if (maxItemsCustomer != null && maxItemsCustomer.ItemsBought > 0)
                Console.WriteLine($"Найбільше товарів ({maxItemsCustomer.ItemsBought} шт.) купив покупець з карткою №{maxItemsCustomer.CardNumber}");

            if (maxSpentCustomer != null && maxSpentCustomer.TotalSpent > 0)
                Console.WriteLine($"Найбільше грошей ({maxSpentCustomer.TotalSpent}) витратив покупець з карткою №{maxSpentCustomer.CardNumber}");
        }
    }
}