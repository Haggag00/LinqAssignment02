using System;
using System.Linq;
using LinqAssignment.Models;

namespace LinqAssignment.Part1_BasicQueries
{
    internal static class Part1Queries
    {
        // Q1: Where -> filter by category
        public static void Q1_ProductsByCategory(List<Product> products)
        {
            var seafood = products.Where(p => p.Category == "Seafood");

            foreach (var p in seafood)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice:C}");
        }

        // Q2: Select -> project only the names
        public static void Q2_ProductNamesOnly(List<Product> products)
        {
            var names = products.Select(p => p.ProductName);

            foreach (var name in names)
                Console.WriteLine(name);
        }

        // Q3: OrderBy -> sort ascending by price
        public static void Q3_SortByPriceAscending(List<Product> products)
        {
            var sorted = products.OrderBy(p => p.UnitPrice);

            foreach (var p in sorted)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice:C}");
        }

        // Q4: Where -> range condition
        public static void Q4_PriceBetween10And30(List<Product> products)
        {
            var result = products.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

            foreach (var p in result)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice:C}");
        }

        // Q5: Where -> combined condition (AND)
        public static void Q5_InStockCondiments(List<Product> products)
        {
            var result = products.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

            foreach (var p in result)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice:C} (Stock: {p.UnitsInStock})");
        }

        // Q6: Select -> project to a new anonymous type
        public static void Q6_AnonymousTypeWithStockStatus(List<Product> products)
        {
            var result = products.Select(p => new
            {
                Name = p.ProductName,
                Price = p.UnitPrice,
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            });

            foreach (var item in result)
                Console.WriteLine($"{item.Name} - {item.Price:C} - {item.StockStatus}");
        }

        // Q7: Select with index -> print position (1-based) with the name
        public static void Q7_NameWithPosition(List<Product> products)
        {
            var result = products.Select((p, index) => $"{index + 1}. {p.ProductName}");

            foreach (var line in result)
                Console.WriteLine(line);
        }

        // Q8: OrderBy + ThenByDescending -> sort by category, then by price within category
        public static void Q8_SortByCategoryThenPriceDesc(List<Product> products)
        {
            var sorted = products.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);

            foreach (var p in sorted)
                Console.WriteLine($"[{p.Category}] {p.ProductName} - {p.UnitPrice:C}");
        }

        // Q9: Where + OrderByDescending -> filter then sort
        public static void Q9_BeveragesSortedByStock(List<Product> products)
        {
            var result = products.Where(p => p.Category == "Beverages")
                                  .OrderByDescending(p => p.UnitsInStock);

            foreach (var p in result)
                Console.WriteLine($"{p.ProductName} - Stock: {p.UnitsInStock}");
        }

        // Q10: Query syntax with a compound "from" clause (two "from" -> one per customer's orders)
        public static void Q10_OrdersFrom1997OrLater(List<Customer> customers)
        {
            var query = from c in customers
                        from o in c.Orders
                        where o.OrderDate.Year >= 1997
                        select new { c.CustomerID, o.OrderDate };

            foreach (var item in query)
                Console.WriteLine($"{item.CustomerID} - {item.OrderDate:d}");
        }

        // Q11: Same idea as Q7 (position + name) but written with query syntax, then Select for the index
        public static void Q11_PositionWithProductName(List<Product> products)
        {
            var query = (from p in products select p.ProductName)
                        .Select((name, index) => $"Position {index + 1}: {name}");

            foreach (var line in query)
                Console.WriteLine(line);
        }

        // Q12: OrderBy + ThenBy with a custom comparer -> sort by length, then case-insensitive alphabetically
        public static void Q12_SortWordsByLengthThenAlphabetically()
        {
            string[] arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var sorted = arr.OrderBy(w => w.Length)
                            .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            foreach (var word in sorted)
                Console.WriteLine(word);
        }

        // Q13: Where + Reverse -> digits whose second letter is 'i', reversed from their original order
        public static void Q13_DigitsWithSecondLetterIReversed()
        {
            // classic digit-name array (zero -> nine) used in this kind of LINQ exercise
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var result = digits.Where(d => d.Length > 1 && d[1] == 'i').Reverse();

            foreach (var digit in result)
                Console.WriteLine(digit);
        }
    }
}
