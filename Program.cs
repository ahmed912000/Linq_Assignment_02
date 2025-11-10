using ConsoleApp1322;
using System.Collections.Generic;

namespace Linq_Assignment_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Set Operation

            //Q1

            //var result=ListGenerator.ProductList
            //    .Select (x => x.Category).Distinct();

            //foreach (var i in result)
            //{
            //    Console.WriteLine(i);
            //}

            //-----------------------------------------------------------------------

            //Q2

            //var result = ListGenerator.CustomerList
            //    .Select(c => c.Name[0])
            //    .ToHashSet();

            //var result2 = ListGenerator.ProductList
            //    .Select(p => p.Name[0])
            //     .ToHashSet();

            //var result3 = result.Concat(result2);

            //foreach (var i in result3)
            //{
            //    Console.WriteLine(i);
            //}

            //-----------------------------------------------------------------------

            //Q3

            //var result = ListGenerator.CustomerList
            //    .Select(c => c.Name[0])
            //    .ToHashSet();

            //var result2 = ListGenerator.ProductList
            //    .Select(p => p.Name[0])
            //     .ToHashSet();

            //var result3 = result.Intersect(result2);

            //foreach (var i in result3)
            //{
            //    Console.WriteLine(i);
            //}

            //-----------------------------------------------------------------------

            //Q4

            //var result = ListGenerator.CustomerList
            //    .Select(c => c.Name[0])
            //    .ToHashSet();

            //var result2 = ListGenerator.ProductList
            //    .Select(p => p.Name[0])
            //     .ToHashSet();

            //var result3 = result.Except(result2);

            //foreach (var i in result3)
            //{
            //    Console.WriteLine(i);
            //}

            //-----------------------------------------------------------------------

            //Q5

            //var result = ListGenerator.CustomerList
            //    .Where(c=>c.Name is not null && c.Name.Length>=3)
            //    .Select(c => c.Name.Substring(c.Name.Length-3,3))
            //    .ToHashSet();

            //var result2 = ListGenerator.ProductList
            //    .Where(p => p.Name is not null && p.Name.Length >= 3)
            //    .Select(p => p.Name.Substring(p.Name.Length - 3, 3))
            //     .ToHashSet();

            //var result3 = result.Concat(result2);

            //foreach (var i in result3)
            //{
            //    Console.WriteLine(i);
            //}




            #endregion

            //-----------------------------------------------------------------------

            #region LINQ - Partitioning Operators
            //Q1

            //var result = ListGenerator.CustomerList
            //    .Where(c => c.City == "Washington")
            //    .SelectMany(c => c.Orders)
            //    .Take(3);
            //foreach (var i in result)
            //{
            //    Console.WriteLine(i);
            //}

            //-----------------------------------------------------------------------

            //Q2

            //var result = ListGenerator.CustomerList
            //    .Where(c => c.City == "Washington")
            //    .SelectMany(c => c.Orders)
            //    .Skip(2);
            //foreach (var i in result)
            //{
            //    Console.WriteLine(i);
            //}

            //-----------------------------------------------------------------------

            //Q3

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.TakeWhile((n, i) => n >= i);
            //foreach (var i in result)
            //{
            //    Console.WriteLine(i);
            //}

            //-----------------------------------------------------------------------

            //Q4

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.SkipWhile((n) => n %3== 0);
            //foreach (var i in result)
            //{
            //    Console.WriteLine(i);
            //}

            //-----------------------------------------------------------------------

            //Q5

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.SkipWhile((n, i) => n < i);
            //foreach (var i in result)
            //{
            //    Console.WriteLine(i);
            //}



            #endregion

            //-----------------------------------------------------------------------

            #region LINQ - Quantifiers
            //Q1

            //var file = File.ReadAllLines("C:\\Users\\Samir\\source\\repos\\Linq_Assignment_02\\dictionary_english.txt");
            //var result = file
            //    .Any(w => w.Contains("ei"));
            //Console.WriteLine(result);

            //-----------------------------------------------------------------------

            //Q2

            //var result = ListGenerator.ProductList
            //    .GroupBy(pl => pl.Category)
            //    .Where(g => g.Any(p => p.UnitsInStock == 0));
            //foreach (var g in result)
            //{
            //    Console.WriteLine(g.Key);
            //    foreach (var p in g)
            //    {
            //        Console.WriteLine(p);
            //    }
            //}

            //-----------------------------------------------------------------------

            //Q3

            //var result = ListGenerator.ProductList
            //    .GroupBy(pl => pl.Category)
            //    .Where(g => g.All(p => p.UnitsInStock > 0));
            //foreach (var g in result)
            //{
            //    Console.WriteLine(g.Key);
            //    foreach (var p in g)
            //    {
            //        Console.WriteLine(p);
            //    }
            //}





            #endregion

            //-----------------------------------------------------------------------

            #region LINQ – Grouping Operators

            //Q1

            //List<int> numbers = [ 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 ];

            //var result = numbers
            //    .GroupBy(n => n % 5);
            //foreach (var g in result)
            //{
            //    Console.WriteLine("the remainder: "+g.Key);
            //    foreach (var n in g)
            //    {
            //        Console.WriteLine(n);
            //    }
            //}

            //-----------------------------------------------------------------------

            //Q2

            //var result = File.ReadAllLines("C:\\Users\\Samir\\source\\repos\\Linq_Assignment_02\\dictionary_english.txt")
            //    .GroupBy(w => w[0]);
            //foreach (var g in result)
            //{
            //    Console.WriteLine("letter: "+g.Key);

            //    foreach (var item in g)
            //    {
            //        Console.WriteLine(item);   
            //    }
            //}

            //-----------------------------------------------------------------------

            //Q3

            //string[] Arr = { "from", "salt", "earn", "last", "near", "form" };

            //var groups = Arr
            //    .GroupBy( word => word,
            //    new AnagramComparer());
            //foreach (var group in groups)
            //{
                
            //    foreach (var w in group)
            //    {
            //        Console.WriteLine(w);
            //    }
            //    Console.WriteLine("....");
            //}


            #endregion
        }
    }
    class AnagramComparer : IEqualityComparer<string>
    {
        public bool Equals(string x, string y)
        {
            if (x == null || y == null)
            {
                return false;
            }

            return String.Concat(x.OrderBy(c => c)) == String.Concat(y.OrderBy(c => c));
        }

        public int GetHashCode(string obj)
        {
            if (obj == null) 
                return 0;
            
            return String.Concat(obj.OrderBy(c => c)).GetHashCode();
        }
    }
}
