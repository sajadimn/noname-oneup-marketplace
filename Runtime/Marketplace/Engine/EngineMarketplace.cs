using System;
using System.Collections.Generic;

public class EngineMarketplace : Marketplace
{
    public const float Price = 1000f;
    public const string PurchaseFailedMessage = "Engine Store Purchase Failed";
    public const string ConsumeFailedMessage = "Engine Store Consume Failed";
    public const string NotOwnedMessage = "Engine Store Product Not Owned";

    private MarketplaceConfig config;
    private readonly List<PurchaseProductSucceedData> owned = new List<PurchaseProductSucceedData>();

    public IReadOnlyList<PurchaseProductSucceedData> Owned => owned;

    public override void Init(MarketplaceConfig _config)
    {
        config = _config;
        marketplaceType = _config != null ? _config.marketplaceType : MarketplaceType.InGame;
        skuDetailsSucceedData.Clear();
    }

    public override void LoadMarketplace()
    {
    }

    public override void Rate()
    {
    }

    public override void AppPage()
    {
    }

    protected override void SetEvents()
    {
    }

    protected override void DestroyEvents()
    {
    }

    public override void SkuDetails(string[] _SKU)
    {
        foreach (string sku in _SKU)
        {
            if (skuDetailsSucceedData.Exists(x => x.productId == sku))
                continue;
            skuDetailsSucceedData.Add(new SkuDetailsSucceedData
            {
                productId = sku,
                price = Price,
                priceType = config != null ? config.priceType : string.Empty
            });
        }

        SkuDetailsSucceed?.Invoke(skuDetailsSucceedData);
    }

    public override void PurchaseProduct(string _SKU)
    {
        EngineStoreMode mode = MarketplaceEngineStore.Mode;
        if (mode == EngineStoreMode.PurchaseFails)
        {
            PurchaseProductFailed?.Invoke(PurchaseFailedMessage);
            return;
        }

        PurchaseProductSucceedData purchase = new PurchaseProductSucceedData
        {
            productId = _SKU,
            purchaseToken = "test-" + Guid.NewGuid().ToString("N")
        };
        owned.Add(purchase);
        if (mode == EngineStoreMode.PurchaseNotReported)
        {
            PurchaseProductFailed?.Invoke(PurchaseFailedMessage);
            return;
        }

        PurchaseProductSucceed?.Invoke(purchase);
    }

    public override void ConsumeProduct(string _SKU)
    {
        PurchaseProductSucceedData purchase = owned.Find(x => x.productId == _SKU);
        if (purchase == null)
        {
            ConsumeProductFailed?.Invoke(NotOwnedMessage);
            return;
        }

        if (MarketplaceEngineStore.Mode == EngineStoreMode.ConsumeFails)
        {
            ConsumeProductFailed?.Invoke(ConsumeFailedMessage);
            return;
        }

        owned.Remove(purchase);
        ConsumeProductSucceed?.Invoke(new ConsumeProductSucceedData
        {
            productId = purchase.productId,
            purchaseToken = purchase.purchaseToken
        });
    }

    public override void QueryPurchases()
    {
        List<QueryPurchasesSucceedData> purchases = new List<QueryPurchasesSucceedData>();
        foreach (PurchaseProductSucceedData purchase in owned)
            purchases.Add(new QueryPurchasesSucceedData { productId = purchase.productId, purchaseToken = purchase.purchaseToken });
        QueryPurchasesSucceed?.Invoke(purchases);
    }

    public override void FindPendingPurchases()
    {
        foreach (PurchaseProductSucceedData purchase in owned.ToArray())
            PendingPurchaseFound?.Invoke(purchase);
    }

    public override void CheckForUpdate(Action<MarketUpdateResult> callback)
    {
        callback?.Invoke(null);
    }
}
