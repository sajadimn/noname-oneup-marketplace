using System.Collections.Generic;

public class MarketplacePendingProducts<T>
{
    private readonly Dictionary<string, T> products = new Dictionary<string, T>();

    public void Add(string sku, T product)
    {
        products[sku] = product;
    }

    public bool TryTake(string sku, out T product)
    {
        if (!products.TryGetValue(sku, out product))
            return false;
        products.Remove(sku);
        return true;
    }
}
