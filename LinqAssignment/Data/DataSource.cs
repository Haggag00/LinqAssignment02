using System;
using System.Collections.Generic;
using LinqAssignment.Models;

namespace LinqAssignment.Data
{
    // Shared sample data used by all queries in Part1 and Part2 (Northwind-style data,
    // the same classic sample used in most LINQ courses).
    internal static class DataSource
    {
        public static List<Product> GetProductList()
        {
            return new List<Product>
            {
                new Product { ProductID = 1,  ProductName = "Chai",                             Category = "Beverages",     UnitPrice = 18.00m, UnitsInStock = 39  },
                new Product { ProductID = 2,  ProductName = "Chang",                             Category = "Beverages",     UnitPrice = 19.00m, UnitsInStock = 17  },
                new Product { ProductID = 3,  ProductName = "Aniseed Syrup",                     Category = "Condiments",    UnitPrice = 10.00m, UnitsInStock = 13  },
                new Product { ProductID = 4,  ProductName = "Chef Anton's Cajun Seasoning",      Category = "Condiments",    UnitPrice = 22.00m, UnitsInStock = 53  },
                new Product { ProductID = 5,  ProductName = "Chef Anton's Gumbo Mix",            Category = "Condiments",    UnitPrice = 21.35m, UnitsInStock = 0   },
                new Product { ProductID = 6,  ProductName = "Grandma's Boysenberry Spread",      Category = "Condiments",    UnitPrice = 25.00m, UnitsInStock = 120 },
                new Product { ProductID = 7,  ProductName = "Uncle Bob's Organic Dried Pears",   Category = "Produce",       UnitPrice = 30.00m, UnitsInStock = 15  },
                new Product { ProductID = 8,  ProductName = "Northwoods Cranberry Sauce",        Category = "Condiments",    UnitPrice = 40.00m, UnitsInStock = 6   },
                new Product { ProductID = 9,  ProductName = "Mishi Kobe Niku",                   Category = "Meat/Poultry",  UnitPrice = 97.00m, UnitsInStock = 29  },
                new Product { ProductID = 10, ProductName = "Ikura",                             Category = "Seafood",       UnitPrice = 31.00m, UnitsInStock = 31  },
                new Product { ProductID = 11, ProductName = "Queso Cabrales",                    Category = "Dairy Products",UnitPrice = 21.00m, UnitsInStock = 22  },
                new Product { ProductID = 12, ProductName = "Queso Manchego La Pastora",         Category = "Dairy Products",UnitPrice = 38.00m, UnitsInStock = 86  },
                new Product { ProductID = 13, ProductName = "Konbu",                             Category = "Seafood",       UnitPrice = 6.00m,  UnitsInStock = 24  },
                new Product { ProductID = 14, ProductName = "Tofu",                              Category = "Produce",       UnitPrice = 23.25m, UnitsInStock = 35  },
                new Product { ProductID = 15, ProductName = "Genen Shouyu",                      Category = "Condiments",    UnitPrice = 15.50m, UnitsInStock = 39  },
                new Product { ProductID = 16, ProductName = "Pavlova",                           Category = "Confections",   UnitPrice = 17.45m, UnitsInStock = 29  },
                new Product { ProductID = 17, ProductName = "Alice Mutton",                      Category = "Meat/Poultry",  UnitPrice = 39.00m, UnitsInStock = 0   },
                new Product { ProductID = 18, ProductName = "Carnarvon Tigers",                  Category = "Seafood",       UnitPrice = 62.50m, UnitsInStock = 42  },
                new Product { ProductID = 19, ProductName = "Teatime Chocolate Biscuits",        Category = "Confections",   UnitPrice = 9.20m,  UnitsInStock = 25  },
                new Product { ProductID = 20, ProductName = "Sir Rodney's Marmalade",            Category = "Confections",   UnitPrice = 81.00m, UnitsInStock = 40  },
                new Product { ProductID = 21, ProductName = "Boston Crab Meat",                  Category = "Seafood",       UnitPrice = 18.40m, UnitsInStock = 123 },
                new Product { ProductID = 22, ProductName = "Jack's New England Clam Chowder",   Category = "Seafood",       UnitPrice = 9.65m,  UnitsInStock = 0   },
                new Product { ProductID = 23, ProductName = "Gustaf's Knackebrod",               Category = "Grains/Cereals",UnitPrice = 21.00m, UnitsInStock = 104 },
                new Product { ProductID = 24, ProductName = "Longlife Tofu",                     Category = "Produce",       UnitPrice = 10.00m, UnitsInStock = 4   },
            };
        }

        public static List<Customer> GetCustomerList()
        {
            return new List<Customer>
            {
                new Customer
                {
                    CustomerID = "ALFKI", CompanyName = "Alfreds Futterkiste", Country = "Germany",
                    Orders = new List<Order>
                    {
                        new Order { OrderID = 1, OrderDate = new DateTime(1997, 1, 15), Total = 610.50m },
                        new Order { OrderID = 2, OrderDate = new DateTime(1998, 3, 10), Total = 200.00m },
                    }
                },
                new Customer
                {
                    CustomerID = "ANATR", CompanyName = "Ana Trujillo Emparedados", Country = "Mexico",
                    Orders = new List<Order>
                    {
                        new Order { OrderID = 3, OrderDate = new DateTime(1996, 7, 20), Total = 150.00m },
                        new Order { OrderID = 4, OrderDate = new DateTime(1997, 8, 5),  Total = 320.75m },
                    }
                },
                new Customer
                {
                    CustomerID = "ANTON", CompanyName = "Antonio Moreno Taqueria", Country = "Mexico",
                    Orders = new List<Order>
                    {
                        new Order { OrderID = 5, OrderDate = new DateTime(1997, 11, 11), Total = 480.00m },
                    }
                },
                new Customer
                {
                    CustomerID = "AROUT", CompanyName = "Around the Horn", Country = "UK",
                    Orders = new List<Order>
                    {
                        new Order { OrderID = 6, OrderDate = new DateTime(1996, 5, 1),  Total = 275.25m },
                        new Order { OrderID = 7, OrderDate = new DateTime(1997, 2, 14), Total = 610.00m },
                        new Order { OrderID = 8, OrderDate = new DateTime(1998, 1, 1),  Total = 90.00m  },
                    }
                },
                new Customer
                {
                    CustomerID = "BERGS", CompanyName = "Berglunds snabbkop", Country = "Sweden",
                    Orders = new List<Order>
                    {
                        new Order { OrderID = 9, OrderDate = new DateTime(1997, 9, 9), Total = 725.40m },
                    }
                },
                new Customer
                {
                    CustomerID = "BLAUS", CompanyName = "Blauer See Delikatessen", Country = "Germany",
                    Orders = new List<Order>
                    {
                        new Order { OrderID = 10, OrderDate = new DateTime(1996, 12, 24), Total = 60.00m  },
                        new Order { OrderID = 11, OrderDate = new DateTime(1998, 6, 18),  Total = 430.00m },
                    }
                },
                new Customer
                {
                    CustomerID = "BLONP", CompanyName = "Blondesddsl pere et fils", Country = "France",
                    Orders = new List<Order>
                    {
                        new Order { OrderID = 12, OrderDate = new DateTime(1997, 4, 4), Total = 210.00m },
                    }
                },
                new Customer
                {
                    CustomerID = "BOLID", CompanyName = "Bolido Comidas preparadas", Country = "Spain",
                    Orders = new List<Order>
                    {
                        new Order { OrderID = 13, OrderDate = new DateTime(1996, 3, 3), Total = 95.00m },
                    }
                },
                new Customer
                {
                    CustomerID = "BONAP", CompanyName = "Bon app'", Country = "France",
                    Orders = new List<Order>
                    {
                        new Order { OrderID = 14, OrderDate = new DateTime(1997, 7, 7), Total = 640.00m },
                        new Order { OrderID = 15, OrderDate = new DateTime(1998, 2, 2), Total = 150.00m },
                    }
                },
                new Customer
                {
                    CustomerID = "BOTTM", CompanyName = "Bottom-Dollar Markets", Country = "Canada",
                    Orders = new List<Order>
                    {
                        new Order { OrderID = 16, OrderDate = new DateTime(1997, 10, 10), Total = 500.00m },
                    }
                },
            };
        }
    }
}
