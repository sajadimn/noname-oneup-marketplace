using System;
using System.Collections.Generic;

public class MarketplaceOwnedPurchases<T>
{
    private readonly Func<T, string> getSku;
    private readonly Func<T, string> getToken;
    private readonly MarketplacePurchaseQuery query = new MarketplacePurchaseQuery();
    private readonly MarketplacePendingProducts<T> purchases = new MarketplacePendingProducts<T>();

    public MarketplaceOwnedPurchases(Func<T, string> getSku, Func<T, string> getToken)
    {
        this.getSku = getSku;
        this.getToken = getToken;
    }

    public void Keep(T purchase)
    {
        purchases.Add(getSku(purchase), purchase);
    }

    public bool TryTake(string sku, out T purchase)
    {
        return purchases.TryTake(sku, out purchase);
    }

    public bool AskConsume(string sku)
    {
        return query.AskConsume(sku);
    }

    public bool AskRestore()
    {
        return query.AskRestore();
    }

    public bool AskPending()
    {
        return query.AskPending();
    }

    public MarketplaceQueryResult<T> QuerySucceeded(List<T> owned)
    {
        foreach (T purchase in owned)
            Keep(purchase);

        MarketplaceQueryAnswer answer = query.Finish();
        MarketplaceQueryResult<T> result = new MarketplaceQueryResult<T>();
        foreach (string sku in answer.consumes)
        {
            if (purchases.TryTake(sku, out T purchase))
                result.consumes.Add(purchase);
            else
                result.failedConsumes.Add(sku);
        }

        foreach (T purchase in owned)
        {
            if (!answer.ReportsPending(getSku(purchase)))
                continue;
            result.pending.Add(new PurchaseProductSucceedData { productId = getSku(purchase), purchaseToken = getToken(purchase) });
        }

        if (!answer.restore)
            return result;

        result.restore = new List<QueryPurchasesSucceedData>();
        foreach (T purchase in owned)
            result.restore.Add(new QueryPurchasesSucceedData { productId = getSku(purchase), purchaseToken = getToken(purchase) });
        return result;
    }

    public MarketplaceQueryResult<T> QueryFailed()
    {
        MarketplaceQueryAnswer answer = query.Finish();
        MarketplaceQueryResult<T> result = new MarketplaceQueryResult<T> { restoreFailed = answer.restore };
        result.failedConsumes.AddRange(answer.consumes);
        return result;
    }
}
