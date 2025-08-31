using System;
using System.Collections.Generic;
using System.Linq;
using static Linq02.ListGenerators;

namespace Linq02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var outOfStockProduct = ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            Console.WriteLine(outOfStockProduct);

            var expensiveProduct = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine(expensiveProduct);

            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var secondNumber = numbers.Where(n => n > 5).Skip(1).FirstOrDefault();
            Console.WriteLine(secondNumber);

            var oddCount = numbers.Count(n => n % 2 != 0);
            Console.WriteLine(oddCount);

            var customerOrders = CustomerList.Select(c => new { c.CustomerName, OrderCount = c.Orders.Count() });
            foreach (var item in customerOrders)
                Console.WriteLine(item);

            var categoryProducts = ProductList.GroupBy(p => p.Category)
                                              .Select(g => new { Category = g.Key, ProductCount = g.Count() });
            foreach (var item in categoryProducts)
                Console.WriteLine(item);

            var total = numbers.Sum();
            Console.WriteLine(total);

            var words = System.IO.File.ReadAllLines("dictionary_english.txt");
            var totalChars = words.Sum(w => w.Length);
            Console.WriteLine(totalChars);

            var shortest = words.Min(w => w.Length);
            Console.WriteLine(shortest);

            var longest = words.Max(w => w.Length);
            Console.WriteLine(longest);

            var avgLength = words.Average(w => w.Length);
            Console.WriteLine(avgLength);

            var stockByCategory = ProductList.GroupBy(p => p.Category)
                                             .Select(g => new { g.Key, TotalStock = g.Sum(p => p.UnitsInStock) });
            foreach (var item in stockByCategory)
                Console.WriteLine(item);

            var minPriceByCategory = ProductList.GroupBy(p => p.Category)
                                                .Select(g => new { g.Key, MinPrice = g.Min(p => p.UnitPrice) });
            foreach (var item in minPriceByCategory)
                Console.WriteLine(item);

            var cheapestProducts = ProductList.GroupBy(p => p.Category)
                                              .SelectMany(g =>
                                              {
                                                  var minPrice = g.Min(p => p.UnitPrice);
                                                  return g.Where(p => p.UnitPrice == minPrice)
                                                          .Select(p => new { g.Key, Product = p });
                                              });
            foreach (var p in cheapestProducts)
                Console.WriteLine(p);

            var maxPriceByCategory = ProductList.GroupBy(p => p.Category)
                                                .Select(g => new { g.Key, MaxPrice = g.Max(p => p.UnitPrice) });
            foreach (var item in maxPriceByCategory)
                Console.WriteLine(item);

            var expensiveProducts = ProductList.GroupBy(p => p.Category)
                                               .SelectMany(g =>
                                               {
                                                   var maxPrice = g.Max(p => p.UnitPrice);
                                                   return g.Where(p => p.UnitPrice == maxPrice)
                                                           .Select(p => new { g.Key, Product = p });
                                               });
            foreach (var p in expensiveProducts)
                Console.WriteLine(p);

            var avgPriceByCategory = ProductList.GroupBy(p => p.Category)
                                                .Select(g => new { g.Key, AvgPrice = g.Average(p => p.UnitPrice) });
            foreach (var item in avgPriceByCategory)
                Console.WriteLine(item);

            var uniqueCategories = ProductList.Select(p => p.Category).Distinct();
            foreach (var cat in uniqueCategories)
                Console.WriteLine(cat);

            var firstLetters = ProductList.Select(p => p.ProductName[0])
                                          .Union(CustomerList.Select(c => c.CustomerName[0]));
            foreach (var ch in firstLetters)
                Console.WriteLine(ch);

            var commonLetters = ProductList.Select(p => p.ProductName[0])
                                           .Intersect(CustomerList.Select(c => c.CustomerName[0]));
            foreach (var ch in commonLetters)
                Console.WriteLine(ch);

            var productOnlyLetters = ProductList.Select(p => p.ProductName[0])
                                                .Except(CustomerList.Select(c => c.CustomerName[0]));
            foreach (var ch in productOnlyLetters)
                Console.WriteLine(ch);

            var lastThree = ProductList.Select(p => p.ProductName[^3..])
                                       .Concat(CustomerList.Select(c => c.CustomerName[^3..]));
            foreach (var s in lastThree)
                Console.WriteLine(s);
        }
    }
}
