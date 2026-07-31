using System;
using System.Linq;
using LinqAssignment.Models;

namespace LinqAssignment.Part2_AdvancedQueries
{
    internal static class Part2Queries
    {
        // Q1: OrderByDescending + Take -> top N
        public static void Q1_Top3MostExpensive(List<Product> products)
        {
            var result = products.OrderByDescending(p => p.UnitPrice).Take(3);

            foreach (var p in result)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice:C}");
        }

        // Q2: Skip + Take -> pagination (page 2, page size 5 -> skip the first 5)
        public static void Q2_Page2PageSize5(List<Product> products)
        {
            int pageSize = 5;
            int pageNumber = 2;

            var result = products.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            foreach (var p in result)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice:C}");
        }

        // Q3: TakeWhile -> take items while the condition is true (list must be ordered first)
        public static void Q3_TakeWhilePriceLessThan25(List<Product> products)
        {
            var result = products.OrderBy(p => p.UnitPrice)
                                  .TakeWhile(p => p.UnitPrice < 25);

            foreach (var p in result)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice:C}");
        }

        // Q4: All -> quantifier check
        public static void Q4_AllSeafoodInStock(List<Product> products)
        {
            bool allInStock = products.Where(p => p.Category == "Seafood")
                                       .All(p => p.UnitsInStock > 0);

            Console.WriteLine($"All Seafood products in stock: {allInStock}");
        }

        // Q5: Contains -> quantifier check
        public static void Q5_IdListContains9()
        {
            int[] ids = { 3, 9, 13, 18 };

            bool contains9 = ids.Contains(9);

            Console.WriteLine($"IDs contain 9: {contains9}");
        }

        // Q6: GroupBy -> group by category, print each group with its count
        public static void Q6_GroupByCategoryWithCount(List<Product> products)
        {
            var groups = products.GroupBy(p => p.Category);

            foreach (var group in groups)
                Console.WriteLine($"{group.Key}: {group.Count()} products");
        }

        // Q7: GroupBy + Select -> project only names per group
        public static void Q7_GroupByCategoryNamesOnly(List<Product> products)
        {
            var groups = products.GroupBy(p => p.Category);

            foreach (var group in groups)
            {
                Console.WriteLine($"{group.Key}:");
                foreach (var name in group.Select(p => p.ProductName))
                    Console.WriteLine($"   - {name}");
            }
        }

        // Q8: GroupBy + Where -> categories with more than 3 products
        public static void Q8_CategoriesWithMoreThan3Products(List<Product> products)
        {
            var result = products.GroupBy(p => p.Category)
                                  .Where(g => g.Count() > 3);

            foreach (var group in result)
                Console.WriteLine($"{group.Key}: {group.Count()} products");
        }

        // Q9: Query syntax -> group customers by country, project { Country, Count, TotalOrderValue }
        public static void Q9_GroupCustomersByCountry(List<Customer> customers)
        {
            var query = from c in customers
                        group c by c.Country into g
                        select new
                        {
                            Country = g.Key,
                            Count = g.Count(),
                            TotalOrderValue = g.SelectMany(c => c.Orders).Sum(o => o.Total)
                        };

            foreach (var item in query)
                Console.WriteLine($"{item.Country} - Customers: {item.Count} - Total: {item.TotalOrderValue:C}");
        }

        // Q10: Sum -> aggregate
        public static void Q10_TotalUnitsInStock(List<Product> products)
        {
            int total = products.Sum(p => p.UnitsInStock);
            Console.WriteLine($"Total units in stock: {total}");
        }

        // Q11: Min / Max -> aggregate
        public static void Q11_CheapestAndMostExpensive(List<Product> products)
        {
            decimal cheapest = products.Min(p => p.UnitPrice);
            decimal mostExpensive = products.Max(p => p.UnitPrice);

            Console.WriteLine($"Cheapest: {cheapest:C} - Most expensive: {mostExpensive:C}");
        }

        // Q12: Distinct -> unique categories
        public static void Q12_DistinctCategories(List<Product> products)
        {
            var categories = products.Select(p => p.Category).Distinct();

            foreach (var category in categories)
                Console.WriteLine(category);
        }

        // Q13: Except -> set difference
        public static void Q13_IdsInSetAOnly()
        {
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };

            var result = setA.Except(setB);

            foreach (var id in result)
                Console.WriteLine(id);
        }

        // Q14: Except with a case-insensitive comparer
        public static void Q14_CountriesInList1OnlyCaseInsensitive()
        {
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };

            var result = list1.Except(list2, StringComparer.OrdinalIgnoreCase);

            foreach (var country in result)
                Console.WriteLine(country);
        }

        // Q15: ToDictionary -> quick lookup by key
        public static void Q15_DictionaryByProductId(List<Product> products)
        {
            Dictionary<int, Product> productById = products.ToDictionary(p => p.ProductID);

            Product product = productById[18];
            Console.WriteLine($"{product.ProductID} - {product.ProductName} - {product.UnitPrice:C}");
        }

        // Q16: First -> element operator (throws if nothing matches)
        public static void Q16_FirstProductPriceOver50(List<Product> products)
        {
            Product product = products.First(p => p.UnitPrice > 50);
            Console.WriteLine($"{product.ProductName} - {product.UnitPrice:C}");
        }

        // Q17: FirstOrDefault -> element operator (returns null instead of throwing)
        public static void Q17_FirstOrDefaultPriceOver500(List<Product> products)
        {
            Product? product = products.FirstOrDefault(p => p.UnitPrice > 500);

            Console.WriteLine(product is null
                ? "No product found with price > $500"
                : $"{product.ProductName} - {product.UnitPrice:C}");
        }

        // Q18: Enumerable.Range + Select -> generate a sequence
        public static void Q18_MultiplicationTableFor7()
        {
            var table = Enumerable.Range(1, 10).Select(i => $"7 x {i} = {7 * i}");

            foreach (var line in table)
                Console.WriteLine(line);
        }

        // Q19: Enumerable.Range + Where -> generate even numbers in a range
        public static void Q19_EvenNumbersBetween1And30()
        {
            var evens = Enumerable.Range(1, 30).Where(n => n % 2 == 0);

            foreach (var n in evens)
                Console.WriteLine(n);
        }

        // Q20: Concat -> combine two sequences into one
        public static void Q20_ConcatProductAndCustomerNames(List<Product> products, List<Customer> customers)
        {
            var productNames = products.Take(3).Select(p => p.ProductName);
            var companyNames = customers.Take(3).Select(c => c.CompanyName);

            var combined = productNames.Concat(companyNames);

            foreach (var name in combined)
                Console.WriteLine(name);
        }

        // Q21: Zip -> pair two sequences by position
        public static void Q21_PairProductsWithCustomers(List<Product> products, List<Customer> customers)
        {
            var pairs = products.Zip(customers, (p, c) => $"{p.ProductName} sold to {c.CompanyName}");

            foreach (var line in pairs)
                Console.WriteLine(line);
        }
    }
}
