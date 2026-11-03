using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using System.Linq;
using static ConsoleApp5.Source;
namespace ConsoleApp5
{
    public class Program
    {
        public class Product
        {
            public int ProductID { get; set; }
            public string ProductName { get; set; }
            public string Category { get; set; }
            public decimal UnitPrice { get; set; }
            public int UnitsInStock { get; set; }
            public override string ToString() => $"ProductID={ProductID}, ProductName={ProductName}, Category={Category}, UnitPrice={UnitPrice:C2}, UnitsInStock={UnitsInStock}";
        }
        public class Order
        {
            public int OrderID { get; set; }
            public DateTime OrderDate { get; set; }
            public decimal Total { get; set; }
            public override string ToString() => $"{OrderID}: {OrderDate:d} for {Total:C2}";
        }
        public class Customer
        {
            public string CustomerID { get; set; }
            public string CustomerName { get; set; }
            public string Address { get; set; }
            public string City { get; set; }
            public string Region { get; set; }
            public string PostalCode { get; set; }
            public string Country { get; set; }
            public string Phone { get; set; }
            public Order[] Orders { get; set; }
            public override string ToString() => $"{CustomerID} {Address}\n{City}, {Region} {PostalCode} {Country}\n{Phone}";
        }
        public class Student
        {
            public string Name { get; set; }
            public int Grade { get; set; }
            public string Major { get; set; }
        }


        static void Main(string[] args)
            {

            #region Q1
            var mostexpensive = (from p in ProductList
                                 orderby p.UnitPrice descending
                                 select p).Take(3);
            foreach (var item in mostexpensive)
            {
                Console.WriteLine(item);
            }
            #endregion
            #region Q2
            var goubschuck = ProductList.Chunk(5).Skip(1).Take(1);
            foreach (var item in goubschuck)
            {
                foreach (var itemm in item)
                {
                    Console.WriteLine(itemm);
                }
            }
            #endregion
            #region Q3
            var lessuniprice = (from a in ProductList
                                orderby a.UnitPrice descending
                                where a.UnitPrice < 25
                                select a);
            foreach (var item in lessuniprice)
            {
                Console.WriteLine(item);
            }

            #endregion
            #region Q4
            var checkstock = (from c in ProductList
                              where c.Category == "Seafood"
                              select c).Any(r => r.UnitsInStock > 0);
            Console.WriteLine(checkstock);
            #endregion
            #region Q5
            int[] ids = { 3, 9, 13, 18 };
            var research = ids.Contains(9);
            Console.WriteLine(research);
            #endregion
            #region Q6
            var Groupcategoryr = from g in ProductList
                                group g by g.Category into gb
                                select new { catorgyname = gb.Key, product = gb };

            foreach (var item in Groupcategoryr)
            {
                Console.WriteLine(item.catorgyname);

                foreach (var itemm in item.product)
                {
                    Console.WriteLine(itemm);
                }
            }
            Console.WriteLine(Groupcategoryr.Count());



            #endregion
            #region Q7
            var Groupcategoryv = from g in ProductList
                                group g by g.Category into gb
                                select new { catorgyname = gb.Key, product = gb };

            foreach (var item in Groupcategoryv)
            {
                Console.WriteLine(item.catorgyname);

            }
            #endregion
            #region Q8
            var Groupcategoryy = from g in ProductList
                                group g by g.Category into gb
                                where gb.Count() > 3
                                select new { catorgyname = gb.Key, product = gb };

            foreach (var item in Groupcategoryy)
            {
                Console.WriteLine(item.catorgyname);

                foreach (var itemm in item.product)
                {
                    Console.WriteLine(itemm);
                }
            }
            #endregion
            #region Q9
            var Groupcategory = from q in CustomerList
                                group q by q.Country into gbb
                                select new { catorgyname = gbb.Key, countt = gbb.Count(), Totalorders = gbb.SelectMany(c => c.Orders).Sum(o => o.Total) };

            foreach (var item in Groupcategory)
            {
                Console.WriteLine($"catorgyname : {item.catorgyname} , count:{item.countt} , Totalorders: {item.Totalorders}");
            }
            #endregion
            #region Q10
            var countstock = (from j in ProductList
                              select j.UnitsInStock).Sum();
            Console.WriteLine(countstock);
            #endregion
            #region Q11
            var minprice = (from m in ProductList
                            select m.UnitPrice).Min();
            Console.WriteLine($"mimumprice: {minprice}");
            var mmaxprice = (from m in ProductList
                             select m.UnitPrice).Max();
            Console.WriteLine($"mamumprice: {mmaxprice}");
            #endregion
            #region Q12
            var distinct = (from n in ProductList
                            select n.Category).Distinct();
            foreach (var item in distinct)
            {
                Console.WriteLine(item);
            }
            #endregion
            #region Q13
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };
            var Exceptt = setA.Except(setB);
            foreach (var item in Exceptt)
            {
                Console.WriteLine(item);
            }
            #endregion
            #region Q14
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "italy" };
            var filterlists = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
            foreach (var item in filterlists)
            {
                Console.WriteLine(item);
            }
            #endregion
            #region Q15
            Dictionary<int, Product> keyValues = ProductList.ToDictionary(p => p.ProductID);
            var returnproduct = keyValues[18];
            Console.WriteLine(returnproduct);

            #endregion
            #region Q16
            var fristprice = (from l in ProductList
                              where l.UnitPrice > 50
                              select l).First();
            Console.WriteLine(fristprice);

            #endregion
            #region Q17
            var fristpricee = (from l in ProductList
                               where l.UnitPrice > 500
                               select l).FirstOrDefault();
            Console.WriteLine(fristpricee);
            #endregion
            #region Q18
            var multiply = Enumerable.Range(1, 10).Select(n => 7 * n);
            foreach (var item in multiply)
            {
                Console.WriteLine(item);
            }
            #endregion
            #region Q19
            var multiplyy = Enumerable.Range(1, 30).Where(n => n % 2 == 0);
            foreach (var item in multiplyy)
            {
                Console.WriteLine(item);
            }
            #endregion
            #region Q20
            var exconact = ProductList.Select(p => p.ProductName).Take(3).Concat(CustomerList.Select(s => s.CustomerName).Take(3));
            foreach (var item in exconact)
            {
                Console.WriteLine(item);
            }
            #endregion
            #region Q21
            var exzip = ProductList.Zip(CustomerList,(p,c)=>$"{p.ProductName} , sold to=> {c.CustomerName}");
            foreach (var item in exzip)
            {
                Console.WriteLine(item);
            }

            #endregion







        }



    }
        
}
