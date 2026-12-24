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

    }
}