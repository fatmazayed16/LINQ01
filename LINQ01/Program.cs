using LINQ01.DataSources;
namespace LINQ01;

internal class Program
{
    static void Main(string[] args)
    {
        #region Q1
        var products = Source.ProductList;
        var seafoodProducts = products.Where(p => p.Category == "Seafood");
        foreach (var product in seafoodProducts)
        {
            Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
        }
        #endregion

        #region Q2
        var productNames = products.Select(p => p.ProductName);
        Console.WriteLine("\n================================================");
        foreach (var name in productNames)
        {
            Console.WriteLine($"\n Name: {name}");
        }
        #endregion

        #region Q3
        var sortedProducts = products.OrderBy(p => p.UnitPrice);
        Console.WriteLine("\n================================================");
        foreach (var product in sortedProducts)
        {
            Console.WriteLine($"\n Name: {product.ProductName} - Price : {product.UnitPrice}");
        }
        #endregion

        #region Q4
        var productsUnitPricebetween = products.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);
        Console.WriteLine("\n=================== Products Where UnitPrice is between 10 and 30 =============================");
        foreach (var product in productsUnitPricebetween)
        {
            Console.WriteLine($"\n Name: {product.ProductName} - Price : {product.UnitPrice}");
        }
        #endregion

        #region Q5
        var productBelongToCondiments = products.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");
        Console.WriteLine("\n=================== Products That Belong to Condiments Category and Have Units in Stock =============================");
        foreach(var product in productBelongToCondiments)
        {
            Console.WriteLine($"\n Name: {product.ProductName} - Stock : {product.UnitsInStock}");
        }
        #endregion

        #region Q06
        var Products06 = products.Select(p => new 
                                        { p.ProductName, p.UnitPrice , StockStatus = p.UnitsInStock > 0 ? "In Stock" : "Out of Stock" });
        Console.WriteLine("\n======================================================");
        foreach (var product in Products06)
        {
            Console.WriteLine($"\n Name: {product.ProductName} - Price : {product.UnitPrice} - Status : {product.StockStatus}");
        }
        #endregion

        #region Q07
        var productsWithIndex = products.Select((p, index) => new { Index = index +1 , Name = p.ProductName });
        Console.WriteLine("\n======================================================");

        foreach (var product in productsWithIndex)
        {
            Console.WriteLine($"{product.Index}. {product.Name}");
        }
        #endregion

    }
}