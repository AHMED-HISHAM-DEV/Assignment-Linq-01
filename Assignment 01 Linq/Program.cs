namespace Assignment_01_Linq
{
    class Program
    {

        static void Main(string[] args)
        {
            List<Product> products = SeedProducts();
            List<Customer> customers = SeedCustomers();

            string dictPath = "dictionary_english.txt";
            string[] dictWords = File.Exists(dictPath) ? File.ReadAllLines(dictPath) : Array.Empty<string>();

            #region LINQ - Element Operators

            #region Q1: Get first Product out of Stock
            var firstOutOfStock = products.FirstOrDefault(p => p.UnitsInStock == 0);
            Console.WriteLine($"[Element Q1] First out of stock: {firstOutOfStock?.ProductName ?? "None"}");
            #endregion

            #region Q2: First product Price > 1000 or null
            var firstPriceGT1000 = products.FirstOrDefault(p => p.UnitPrice > 1000m);
            Console.WriteLine($"[Element Q2] First price > 1000: {firstPriceGT1000?.ProductName ?? "None"}");
            #endregion

            #region Q3: Retrieve the second number greater than 5
            int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var secondGT5 = arr.Where(n => n > 5).Skip(1).FirstOrDefault();
            Console.WriteLine($"[Element Q3] Second number > 5: {secondGT5}");
            #endregion

            #endregion

            #region LINQ - Aggregate Operators

            #region Q1: Count odd numbers
            var oddCount = arr.Count(n => n % 2 != 0);
            Console.WriteLine($"[Aggregate Q1] Odd count: {oddCount}");
            #endregion

            #region Q2: Customers and how many orders each has
            var customerOrderCounts = customers
                .Select(c => new { c.CompanyName, OrderCount = c.Orders.Count });
            Console.WriteLine("[Aggregate Q2] Customer → Orders count");
            foreach (var item in customerOrderCounts)
                Console.WriteLine($"  {item.CompanyName}: {item.OrderCount}");
            #endregion

            #region Q3: Categories and how many products each has
            var categoryCounts = products
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, Count = g.Count() });
            Console.WriteLine("[Aggregate Q3] Category → Product count");
            foreach (var item in categoryCounts)
                Console.WriteLine($"  {item.Category}: {item.Count}");
            #endregion

            #region Q4: Sum of array numbers
            Console.WriteLine($"[Aggregate Q4] Sum of array: {arr.Sum()}");
            #endregion

            #region Q5: Total chars in dictionary
            if (dictWords.Length == 0)
                Console.WriteLine("[Aggregate Q5] dictionary_english.txt not found.");
            else
                Console.WriteLine($"[Aggregate Q5] Total chars in dict: {dictWords.Sum(w => w.Length)}");
            #endregion

            #region Q6: Shortest word length
            if (dictWords.Length == 0)
                Console.WriteLine("[Aggregate Q6] dictionary_english.txt not found.");
            else
                Console.WriteLine($"[Aggregate Q6] Shortest word length: {dictWords.Min(w => w.Length)}");
            #endregion

            #region Q7: Longest word length
            if (dictWords.Length == 0)
                Console.WriteLine("[Aggregate Q7] dictionary_english.txt not found.");
            else
                Console.WriteLine($"[Aggregate Q7] Longest word length: {dictWords.Max(w => w.Length)}");
            #endregion

            #region Q8: Average word length
            if (dictWords.Length == 0)
                Console.WriteLine("[Aggregate Q8] dictionary_english.txt not found.");
            else
                Console.WriteLine($"[Aggregate Q8] Average word length: {dictWords.Average(w => w.Length):0.00}");
            #endregion

            #region Q9: Total units in stock for each category
            var stockPerCategory = products
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, TotalUnits = g.Sum(p => p.UnitsInStock) });
            Console.WriteLine("[Aggregate Q9] Category → Total UnitsInStock");
            foreach (var item in stockPerCategory)
                Console.WriteLine($"  {item.Category}: {item.TotalUnits}");
            #endregion

            #region Q10: Cheapest price in each category
            var cheapestPerCategory = products
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, MinPrice = g.Min(p => p.UnitPrice) });
            Console.WriteLine("[Aggregate Q10] Category → Min Price");
            foreach (var item in cheapestPerCategory)
                Console.WriteLine($"  {item.Category}: {item.MinPrice:C}");
            #endregion

            #region Q11: Products with the cheapest price in each category (let)
            var cheapestProductsPerCategory =
                from p in products
                group p by p.Category into g
                let minPrice = g.Min(x => x.UnitPrice)
                select new { Category = g.Key, Products = g.Where(x => x.UnitPrice == minPrice) };

            Console.WriteLine("[Aggregate Q11] Cheapest products per category");
            foreach (var entry in cheapestProductsPerCategory)
            {
                Console.WriteLine($"  {entry.Category}:");
                foreach (var prod in entry.Products)
                    Console.WriteLine($"    {prod.ProductName} ({prod.UnitPrice:C})");
            }
            #endregion

            #region Q12: Most expensive price in each category
            var mostExpensivePerCategory = products
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, MaxPrice = g.Max(p => p.UnitPrice) });
            Console.WriteLine("[Aggregate Q12] Category → Max Price");
            foreach (var item in mostExpensivePerCategory)
                Console.WriteLine($"  {item.Category}: {item.MaxPrice:C}");
            #endregion

            #region Q13: Products with the most expensive price in each category
            var mostExpensiveProductsPerCategory =
                from p in products
                group p by p.Category into g
                let maxPrice = g.Max(x => x.UnitPrice)
                select new { Category = g.Key, Products = g.Where(x => x.UnitPrice == maxPrice) };

            Console.WriteLine("[Aggregate Q13] Most expensive products per category");
            foreach (var entry in mostExpensiveProductsPerCategory)
            {
                Console.WriteLine($"  {entry.Category}:");
                foreach (var prod in entry.Products)
                    Console.WriteLine($"    {prod.ProductName} ({prod.UnitPrice:C})");
            }
            #endregion

            #region Q14: Average price per category
            var avgPricePerCategory = products
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, AvgPrice = g.Average(p => p.UnitPrice) });
            Console.WriteLine("[Aggregate Q14] Category → Avg Price");
            foreach (var item in avgPricePerCategory)
                Console.WriteLine($"  {item.Category}: {item.AvgPrice:C}");
            #endregion

            #endregion

            #region LINQ - Ordering Operators

            #region Q1: Sort products by name
            var byName = products.OrderBy(p => p.ProductName);
            Console.WriteLine("[Ordering Q1] Products sorted by name (top 10)");
            foreach (var p in byName.Take(10))
                Console.WriteLine($"  {p.ProductName}");
            #endregion

            #region Q2: Case-insensitive sort of words (custom comparer)
            string[] wordsCase = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var caseInsensitive = wordsCase.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine("[Ordering Q2] Case-insensitive sort");
            Console.WriteLine("  " + string.Join(", ", caseInsensitive));
            #endregion

            #region Q3: Sort products by units in stock (DESC)
            var byStockDesc = products.OrderByDescending(p => p.UnitsInStock);
            Console.WriteLine("[Ordering Q3] Products by UnitsInStock DESC (top 10)");
            foreach (var p in byStockDesc.Take(10))
                Console.WriteLine($"  {p.ProductName} ({p.UnitsInStock})");
            #endregion

            #region Q4: Digits—first by length then alphabetically
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var byLenThenAlpha = digits.OrderBy(d => d.Length).ThenBy(d => d, StringComparer.Ordinal);
            Console.WriteLine("[Ordering Q4] Digits by length then name");
            Console.WriteLine("  " + string.Join(", ", byLenThenAlpha));
            #endregion

            #region Q5: Words—by length then case-insensitive
            var byLenThenCI = wordsCase.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine("[Ordering Q5] Words by length then CI");
            Console.WriteLine("  " + string.Join(", ", byLenThenCI));
            #endregion

            #region Q6: Products—by category then unit price DESC
            var byCatThenPriceDesc = products.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            Console.WriteLine("[Ordering Q6] Products by Category then Price DESC (top 10)");
            foreach (var p in byCatThenPriceDesc.Take(10))
                Console.WriteLine($"  {p.Category} - {p.ProductName} ({p.UnitPrice:C})");
            #endregion

            #region Q7: Words—by length then CI DESC
            var byLenThenCIDesc = wordsCase.OrderBy(w => w.Length).ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine("[Ordering Q7] Words by length then CI DESC");
            Console.WriteLine("  " + string.Join(", ", byLenThenCIDesc));
            #endregion

            #region Q8: Digits whose 2nd letter is 'i' (reversed original order)
            var secondIsIReversed = digits.Where(d => d.Length >= 2 && d[1] == 'i').Reverse();
            Console.WriteLine("[Ordering Q8] Digits with 2nd letter 'i' (reversed)");
            Console.WriteLine("  " + string.Join(", ", secondIsIReversed));
            #endregion

            #endregion

            #region LINQ - Transformation Operators

            #region Q1: Sequence of just product names
            var productNames = products.Select(p => p.ProductName);
            Console.WriteLine("[Transform Q1] Product names (top 10)");
            Console.WriteLine("  " + string.Join(", ", productNames.Take(10)));
            #endregion

            #region Q2: Upper & lower (anonymous types)
            string[] words2 = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            var upperLower = words2.Select(w => new { Upper = w.ToUpperInvariant(), Lower = w.ToLowerInvariant() });
            Console.WriteLine("[Transform Q2] Upper/Lower");
            foreach (var x in upperLower)
                Console.WriteLine($"  U={x.Upper}, L={x.Lower}");
            #endregion

            #region Q3: Project products, rename UnitPrice -> Price
            var projectedProducts = products.Select(p => new { p.ProductName, p.Category, Price = p.UnitPrice });
            Console.WriteLine("[Transform Q3] Projected products (top 10)");
            foreach (var x in projectedProducts.Take(10))
                Console.WriteLine($"  {x.ProductName} | {x.Category} | {x.Price:C}");
            #endregion

            #region Q4: Check if value == index
            var matchIndex = arr.Select((value, index) => new { value, index, IsMatch = value == index });
            Console.WriteLine("[Transform Q4] value == index ?");
            foreach (var m in matchIndex)
                Console.WriteLine($"  value={m.value}, index={m.index}, match={m.IsMatch}");
            #endregion

            #region Q5: All pairs where a < b
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };
            var pairs = from a in numbersA
                        from b in numbersB
                        where a < b
                        select new { a, b };
            Console.WriteLine("[Transform Q5] Pairs a<b");
            foreach (var p in pairs)
                Console.WriteLine($"  ({p.a}, {p.b})");
            #endregion

            #region Q6: Orders with total < 500
            var smallOrders = customers
                .SelectMany(c => c.Orders, (c, o) => new { c.CompanyName, o.Total, o.OrderDate })
                .Where(x => x.Total < 500m);
            Console.WriteLine("[Transform Q6] Orders with total < 500");
            foreach (var o in smallOrders.Take(10))
                Console.WriteLine($"  {o.CompanyName} | {o.OrderDate:d} | {o.Total:C}");
            #endregion

            #region Q7: Orders in 1998 or later
            var orders1998OrLater = customers
                .SelectMany(c => c.Orders, (c, o) => new { c.CompanyName, o.OrderDate, o.Total })
                .Where(x => x.OrderDate.Year >= 1998);
            Console.WriteLine("[Transform Q7] Orders in 1998 or later");
            foreach (var o in orders1998OrLater.Take(10))
                Console.WriteLine($"  {o.CompanyName} | {o.OrderDate:d} | {o.Total:C}");
            #endregion

            #endregion
        }

        static List<Product> SeedProducts() => new()
        {
            new Product { ProductName="Chai", Category="Beverages", UnitPrice=18m, UnitsInStock=39 },
            new Product { ProductName="Chang", Category="Beverages", UnitPrice=19m, UnitsInStock=17 },
            new Product { ProductName="Guaraná Fantástica", Category="Beverages", UnitPrice=4.5m, UnitsInStock=20 },
            new Product { ProductName="Ipoh Coffee", Category="Beverages", UnitPrice=46m, UnitsInStock=0 }, // Out of stock
            new Product { ProductName="Chef Anton's Gumbo Mix", Category="Condiments", UnitPrice=21.35m, UnitsInStock=0 }, // Out of stock
            new Product { ProductName="Grandma's Boysenberry Spread", Category="Condiments", UnitPrice=25m, UnitsInStock=120 },
            new Product { ProductName="Mishi Kobe Niku", Category="Meat/Poultry", UnitPrice=970m, UnitsInStock=29 },
            new Product { ProductName="Côte de Blaye", Category="Beverages", UnitPrice=2637.5m, UnitsInStock=15 }, // > 1000
            new Product { ProductName="Thüringer Rostbratwurst", Category="Meat/Poultry", UnitPrice=123.79m, UnitsInStock=0 },
            new Product { ProductName="Rössle Sauerkraut", Category="Produce", UnitPrice=45.6m, UnitsInStock=26 },
        };

        static List<Customer> SeedCustomers() => new()
        {
            new Customer
            {
                CompanyName = "Alfreds Futterkiste",
                Orders = new List<Order>
                {
                    new Order { OrderDate = new DateTime(1997, 5, 6), Total = 440m },
                    new Order { OrderDate = new DateTime(1998, 1, 15), Total = 1280m },
                    new Order { OrderDate = new DateTime(1999, 3, 9), Total = 320m },
                }
            },
            new Customer
            {
                CompanyName = "Around the Horn",
                Orders = new List<Order>
                {
                    new Order { OrderDate = new DateTime(1998, 7, 10), Total = 250m },
                    new Order { OrderDate = new DateTime(2000, 2, 2), Total = 760m },
                }
            },
            new Customer
            {
                CompanyName = "Bon app",
                Orders = new List<Order>
                {
                    new Order { OrderDate = new DateTime(1996, 11, 23), Total = 120m },
                }
            }

        };
    }
}
