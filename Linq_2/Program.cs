using DemoG01.Data;

namespace Linq_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //LINQ - Element Operators
            #region question_1
            //var res = ListGenerator.ProductList.First(x => x.UnitsInStock == 0);
            //Console.WriteLine(res);
            #endregion
            #region question_2
            //var res = ListGenerator.ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(res.ProductName);
            #endregion
            #region question_3
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var res = Arr.Where(n => n > 5).Skip(1).FirstOrDefault();
            //Console.WriteLine(res);
            #endregion
            //LINQ - Aggregate Operators
            #region question_1
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //int oddCount = Arr.Count(n => n % 2 != 0);
            //Console.WriteLine(oddCount);
            #endregion
            #region question_2
            //var res = ListGenerator.CustomerList.Select(x => new
            //{
            //    CustomerName=x.CustomerName,
            //    OrderCount=x.Orders.Count()
            //});
            //foreach (var item in res) Console.WriteLine($"{item.CustomerName}--{item.OrderCount}");
            #endregion
            #region question_3
            //var res = ListGenerator.ProductList.GroupBy(x => x.Category)
            //    .Select(e => new
            //    {
            //        Category = e.Key,
            //        Count = e.Count()
            //    });
            //foreach(var item in res) Console.WriteLine($"{item.Category} -- {item.Count} ");
            #endregion
            #region question_4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //int total = Arr.Sum();

            //Console.WriteLine($"Total = {total}");
            #endregion
            #region question_5
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //int totalChars = words.Sum(w => w.Length);

            //Console.WriteLine($"Total characters = {totalChars}");
            #endregion
            #region question_6
            //int shortest = words.Min(w => w.Length);
            //Console.WriteLine($"Shortest word length = {shortest}");
            #endregion
            #region question_7
            //int longest = words.Max(w => w.Length);
            //Console.WriteLine($"Longest word length = {longest}");
            #endregion
            #region question_8
            //double average = words.Average(w => w.Length);
            //Console.WriteLine($"Average word length = {average:F2}");
            #endregion
            #region question_9
            //var res = ListGenerator.ProductList.GroupBy(p => p.Category)
            //    .Select(g => new
            //    {
            //        Category = g.Key,
            //        TotalUnits = g.Sum(p => p.UnitsInStock)
            //    });
            //foreach ( var item in res ) Console.WriteLine($"{item.Category} --{item.TotalUnits} ");
            #endregion
            #region question_10
            //var res = ListGenerator.ProductList.GroupBy(p => p.Category)
            //.Select(g => new { Category = g.Key, MinPrice = g.Min(p => p.Price) });
            #endregion
            #region question_11
            //var res = from p in ListGenerator.ProductList
            //          group p by p.Category into g
            //          let minPrice = g.Min(p => p.UnitPrice)
            //          from p in g
            //          where p.UnitPrice == minPrice
            //          select new { p.Category, p.UnitPrice };
            //foreach( var item in res ) Console.WriteLine($"{item.Category}--{item.UnitPrice}");
            #endregion
            #region question_12
            //var maxPrices =ListGenerator.ProductList.GroupBy(p => p.Category)
            //.Select(g => new { Category = g.Key, MaxPrice = g.Max(p => p.UnitPrice) });
            #endregion
            #region question_13
            //var mostExpensive =from p in ListGenerator.ProductList
            //                   group p by p.Category into g
            //        let maxPrice = g.Max(p => p.UnitPrice)
            //        from p in g
            //        where p.UnitPrice == maxPrice
            //        select new { p.Category, p.UnitPrice };
            #endregion
            //LINQ - Set Operators
            #region question_1
            //var result = ListGenerator.ProductList.Select(x => x.Category).Distinct();
            //foreach (var item in result) Console.WriteLine(item); 
            #endregion
            #region question_2
            //var res02 = ListGenerator.ProductList.Select(p => p.ProductName[0]);
            //var res03 = ListGenerator.CustomerList.Select(p => p.CustomerName[0]);
            //var unique = res02.Union(res03);
            //foreach (var item in unique) Console.WriteLine(item);

            #endregion
            #region question_3
            //var common =res02.Intersect(res03);
            //foreach (var item in common) Console.WriteLine(item);
            #endregion
            #region question_4
            //var only=res02.Except(res03);
            //foreach (var item in only) Console.WriteLine(item);
            #endregion
            #region question_5
            //var product1 = ListGenerator.ProductList.Select(x => x.ProductName.Length >= 3 ? x.ProductName[^3..] : x.ProductName);
            //var product2 = ListGenerator.CustomerList.Select(c => c.CustomerName.Length >= 3 ? c.CustomerName[^3..] : c.CustomerName);
            //var all=product2.Concat(product1);
            //foreach (var item in all) Console.WriteLine(item);

            #endregion
            //LINQ - Partitioning Operators
            #region question_1
            //var res = ListGenerator.CustomerList.Where(c => c.City == "Washington")
            //    .Select(c => c.Orders).Take(3);
            //Console.WriteLine(res);
            #endregion
            #region question_2
            //var res = ListGenerator.CustomerList.Where(c => c.City == "Washington")
            //    .SelectMany(C => C.Orders).Skip(2);
            //foreach (var c in res) Console.WriteLine(c.OrderID);
            #endregion
            #region question_3
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers
            //    .TakeWhile((n, index) => n >= index);

            //foreach (var n in result)
            //    Console.WriteLine(n);
            #endregion
            #region question_4
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers
            //    .SkipWhile(n => n % 3 != 0);

            //foreach (var n in result)
            //    Console.WriteLine(n);
            #endregion
            #region question_5
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers
            //    .SkipWhile((n, index) => n >= index);

            //foreach (var n in result)
            //    Console.WriteLine(n);
            #endregion
            //LINQ - Quantifiers

            #region question_1
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //bool hasEI = words.Any(w => w.Contains("ei"));

            //Console.WriteLine(hasEI
            //    ? "There is at least one word containing 'ei'"
            //    : "No word contains 'ei'");
            #endregion
            #region question_2
            //var res = from p in ListGenerator.ProductList
            //          group p by p.Category into g
            //          where g.Any(p => p.UnitsInStock == 0)
            //          select g;
            //foreach ( var item in res )
            //{
            //    Console.WriteLine(item.Key);
            //    foreach(var n in item)
            //    {
            //        Console.WriteLine($"{n.ProductName}--{n.UnitsInStock}");
            //    }
            //}
            #endregion
            #region question_3
            var res = from p in ListGenerator.ProductList
                      group p by p.Category into g
                      where g.All(p => p.UnitsInStock > 0)
                      select g;
            foreach (var g in res)
            {
                Console.WriteLine($"Category: {g.Key}");
                foreach (var p in g)
                    Console.WriteLine($"  {p.ProductName} - Stock: {p.UnitsInStock}");
            }
            #endregion
          
   
           
        }
    }
}
