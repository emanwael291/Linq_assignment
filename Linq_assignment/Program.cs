namespace Linq_assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region q1
            //var seefoodcat = source.ProductList.Where(s => s.Category == "Seafood").Select(s => new { s.ProductName, s.UnitPrice });

            //foreach (var item in seefoodcat)
            //{
            //    Console.WriteLine(item);

            //}
            #endregion

            #region q2

            //var productname = source.ProductList.Select(s =>  s.ProductName );

            //foreach (var item in productname)
            //{
            //    Console.WriteLine(item);

            //}


            #endregion

            #region q3



            //var UnitPrice_ascending = source.ProductList.OrderBy(s => s.UnitPrice).Select(s => new { s.ProductName, s.UnitPrice });

            //foreach (var item in UnitPrice_ascending)
            //{
            //    Console.WriteLine(item);

            //}

            #endregion

            #region q4

            //var UnitPrice = source.ProductList.Where(s => s.UnitPrice>10&&s.UnitPrice<30).Select(s =>  s.UnitPrice);

            //foreach (var item in UnitPrice)
            //{
            //    Console.WriteLine(item);

            //}


            #endregion

            #region q5


            //var products = source.ProductList.Where(s => s.Category == "Condiments" &&  s.UnitsInStock>0).Select(s => new { s.ProductName, s.UnitPrice });

            //foreach (var item in products)
            //{
            //    Console.WriteLine(item);

            //}


            #endregion

            #region q6


            //var products = source.ProductList.Select(s => new { the_product_name =  s.ProductName ,
            //    the_unit_price = s.UnitPrice   ,
            //    StockStatus =  s.UnitsInStock>0 ? "Available" : "Out of Stock" }) ;

            //foreach (var item in products)
            //{
            //    Console.WriteLine(item);

            //}



            #endregion

            #region q7

            //var products = source.ProductList.Select((s,i) => new { Index=i+1, the_product_name = s.ProductName});

            //foreach (var item in products)
            //{
            //    Console.WriteLine(item);

            //}

            #endregion

            #region q8

            //var Category_ascending_descending = source.ProductList.OrderBy(s => s.Category).ThenByDescending(s=>s.UnitPrice).Select(s => new { s.ProductName, s.UnitPrice });

            //foreach (var item in Category_ascending_descending)
            //{
            //    Console.WriteLine(item);

            //}


            #endregion

            #region q9

            //var products = source.ProductList.Where(s => s.Category == "Beverages").OrderByDescending(s=>s.UnitsInStock) .Select(s => new { s.ProductName, s.UnitsInStock});

            //foreach (var item in products)
            //{
            //    Console.WriteLine(item);

            //}

            #endregion


            #region q10

            //var orders = from c in source.CustomerList
            //             from o in c.Orders
            //             where o.OrderDate.Year >= 1997
            //             select (new { c.CustomerID, o.OrderDate });

            //foreach (var item in orders)
            //{
            //    Console.WriteLine(item);

            //}

            #endregion

            #region q11

            //var products = source.ProductList.Select((s, i) => new { Index = i , the_product_name = s.ProductName });

            //foreach (var item in products)
            //{
            //    Console.WriteLine(item);

            //}

            #endregion


            #region q12

            String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var length = Arr.OrderBy(s => s.Length).ThenBy(s => s, StringComparer.OrdinalIgnoreCase);

            foreach (var item in length)
            {
                Console.WriteLine(item);
            }


            #endregion





        }
    }
}
