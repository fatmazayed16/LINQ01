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

    }
}