using LINQ.Models;
using static LINQ.DataSources.Source;
namespace LINQ
{
	internal class Part1
	{
		public static void Run()
		{
			var seafood = ProductList.Where(p => p.Category == "Seafood");
			foreach (var p in seafood)
			    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

			var names = ProductList.Select(p => p.ProductName);
			foreach (var n in names)
			    Console.WriteLine(n);

			var byPrice = ProductList.OrderBy(p => p.UnitPrice);
			foreach (var p in byPrice)
			    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

			var between = ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);
			foreach (var p in between)
			    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

			var condimentsInStock = ProductList.Where(p => p.UnitsInStock > 0 && p.Category == "Spices & Condiments");
			foreach (var p in condimentsInStock)
			    Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");

			var status = ProductList.Select(p => new
			{
			    Name = p.ProductName,
			    Price = p.UnitPrice,
			    StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
			});
			foreach (var s in status)
			    Console.WriteLine($"{s.Name} - {s.Price} - {s.StockStatus}");

			var numbered = ProductList.Select((p, i) => $"{i + 1}. {p.ProductName}");
			foreach (var n in numbered)
			    Console.WriteLine(n);

			var sorted = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
			foreach (var p in sorted)
			    Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");

			var beverages = ProductList.Where(p => p.Category == "Beverages").OrderByDescending(p => p.UnitsInStock);
			foreach (var p in beverages)
			    Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");

			var orders = from c in CustomerList
			             from o in c.Orders
			             where o.OrderDate.Year >= 1997
			             select new { c.CustomerID, o.OrderDate };
			foreach (var o in orders)
			    Console.WriteLine($"{o.CustomerID} - {o.OrderDate}");

			var withPosition = ProductList.Select((p, i) => new { Position = i + 1, p.ProductName });
			foreach (var p in withPosition)
			    Console.WriteLine($"{p.Position}. {p.ProductName}");

			string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
			var words = Arr.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
			foreach (var w in words)
			    Console.WriteLine(w);

			string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
			var secondI = digits.Where(d => d[1] == 'i').Reverse();
			foreach (var d in secondI)
			    Console.WriteLine(d);
		}
	}
}
