using LinqAssignment.Data;
using LinqAssignment.Models;
using LinqAssignment.Part1_BasicQueries;
using LinqAssignment.Part2_AdvancedQueries;
using System.Data.Common;

namespace LinqAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> products = DataSource.GetProductList();
            List<Customer> customers = DataSource.GetCustomerList();

            #region Part 1 - Basic Queries (Assignment doc 1)
            Console.WriteLine("=== Q1: Seafood products ===");
            Part1Queries.Q1_ProductsByCategory(products);

            Console.WriteLine("\n=== Q2: Product names only ===");
            Part1Queries.Q2_ProductNamesOnly(products);

            Console.WriteLine("\n=== Q3: Sorted by price ascending ===");
            Part1Queries.Q3_SortByPriceAscending(products);

            Console.WriteLine("\n=== Q4: Price between 10 and 30 ===");
            Part1Queries.Q4_PriceBetween10And30(products);

            Console.WriteLine("\n=== Q5: In-stock Condiments ===");
            Part1Queries.Q5_InStockCondiments(products);

            Console.WriteLine("\n=== Q6: Anonymous type with StockStatus ===");
            Part1Queries.Q6_AnonymousTypeWithStockStatus(products);

            Console.WriteLine("\n=== Q7: Name with position ===");
            Part1Queries.Q7_NameWithPosition(products);

            Console.WriteLine("\n=== Q8: Sorted by category then price desc ===");
            Part1Queries.Q8_SortByCategoryThenPriceDesc(products);

            Console.WriteLine("\n=== Q9: Beverages sorted by stock ===");
            Part1Queries.Q9_BeveragesSortedByStock(products);

            Console.WriteLine("\n=== Q10: Orders from 1997 or later (query syntax) ===");
            Part1Queries.Q10_OrdersFrom1997OrLater(customers);

            Console.WriteLine("\n=== Q11: Position with product name (query syntax) ===");
            Part1Queries.Q11_PositionWithProductName(products);

            Console.WriteLine("\n=== Q12: Sort words by length then alphabetically ===");
            Part1Queries.Q12_SortWordsByLengthThenAlphabetically();

            Console.WriteLine("\n=== Q13: Digits with second letter 'i', reversed ===");
            Part1Queries.Q13_DigitsWithSecondLetterIReversed();
            #endregion

            Console.WriteLine("\n\n########## PART 2 ##########\n");

            #region Part 2 - Advanced Queries (Assignment doc 2)
            Console.WriteLine("=== Q1: Top 3 most expensive ===");
            Part2Queries.Q1_Top3MostExpensive(products);

            Console.WriteLine("\n=== Q2: Page 2, page size 5 ===");
            Part2Queries.Q2_Page2PageSize5(products);

            Console.WriteLine("\n=== Q3: TakeWhile price < 25 (ordered) ===");
            Part2Queries.Q3_TakeWhilePriceLessThan25(products);

            Console.WriteLine("\n=== Q4: All Seafood products in stock? ===");
            Part2Queries.Q4_AllSeafoodInStock(products);

            Console.WriteLine("\n=== Q5: ID list contains 9? ===");
            Part2Queries.Q5_IdListContains9();

            Console.WriteLine("\n=== Q6: Group by category with count ===");
            Part2Queries.Q6_GroupByCategoryWithCount(products);

            Console.WriteLine("\n=== Q7: Group by category, names only ===");
            Part2Queries.Q7_GroupByCategoryNamesOnly(products);

            Console.WriteLine("\n=== Q8: Categories with more than 3 products ===");
            Part2Queries.Q8_CategoriesWithMoreThan3Products(products);

            Console.WriteLine("\n=== Q9: Group customers by country (query syntax) ===");
            Part2Queries.Q9_GroupCustomersByCountry(customers);

            Console.WriteLine("\n=== Q10: Total units in stock ===");
            Part2Queries.Q10_TotalUnitsInStock(products);

            Console.WriteLine("\n=== Q11: Cheapest and most expensive prices ===");
            Part2Queries.Q11_CheapestAndMostExpensive(products);

            Console.WriteLine("\n=== Q12: Distinct categories ===");
            Part2Queries.Q12_DistinctCategories(products);

            Console.WriteLine("\n=== Q13: IDs in setA but not setB ===");
            Part2Queries.Q13_IdsInSetAOnly();

            Console.WriteLine("\n=== Q14: Countries in list1 but not list2 (case-insensitive) ===");
            Part2Queries.Q14_CountriesInList1OnlyCaseInsensitive();

            Console.WriteLine("\n=== Q15: Dictionary by ProductID, get ID = 18 ===");
            Part2Queries.Q15_DictionaryByProductId(products);

            Console.WriteLine("\n=== Q16: First product with price > 50 ===");
            Part2Queries.Q16_FirstProductPriceOver50(products);

            Console.WriteLine("\n=== Q17: FirstOrDefault price > 500 ===");
            Part2Queries.Q17_FirstOrDefaultPriceOver500(products);

            Console.WriteLine("\n=== Q18: Multiplication table for 7 ===");
            Part2Queries.Q18_MultiplicationTableFor7();

            Console.WriteLine("\n=== Q19: Even numbers between 1 and 30 ===");
            Part2Queries.Q19_EvenNumbersBetween1And30();

            Console.WriteLine("\n=== Q20: Concat first 3 product names + first 3 company names ===");
            Part2Queries.Q20_ConcatProductAndCustomerNames(products, customers);

            Console.WriteLine("\n=== Q21: Zip products with customers ===");
            Part2Queries.Q21_PairProductsWithCustomers(products, customers);
            #endregion
        }
    }
}
