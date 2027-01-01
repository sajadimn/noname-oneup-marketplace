#if ONEUP_BALE
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaleStore : Marketplace
{
    private const string NoServer = "Bale Has No Server";
    private const string NotConfirmed = "Payment Not Confirmed";
    private const string NotOwned = "Purchase Not Found";

    private readonly List<BalePurchase> owned = new List<BalePurchase>();
    private BaleStoreConfig config;

    public override bool CanPay => Server != null;

    private static BaleServer Server => BaleManager.IsInBale ? BaleManager.Instance.Server : null;

    public override void Init(MarketplaceConfig _config)
    {
        config = _config as BaleStoreConfig;
        if (config == null)
            config = ScriptableObject.CreateInstance<BaleStoreConfig>();
        marketplaceType = MarketplaceType.Bale;
    }

    public override void LoadMarketplace()
    {
        FindPendingPurchases();
    }

    public override void Rate()
    {
        BaleManager.Instance.AskReview();
    }

    public override void AppPage()
    {
        BaleManager.Instance.OpenLink(BaleRules.GetLink(BaleManager.Instance.Config.botUsername, ""));
    }

    protected override void SetEvents()
    {
    }

    protected override void DestroyEvents()
    {
    }

    public override void SkuDetails(string[] _SKU)
    {
        if (!CanPay)
        {
            SkuDetailsFailed?.Invoke(NoServer);
            return;
        }

        Server.GetProducts(SetProducts, error => SkuDetailsFailed?.Invoke(error));
    }

    private void SetProducts(List<BaleProduct> products)
    {
        skuDetailsSucceedData.Clear();
        foreach (BaleProduct product in products)
        {
            skuDetailsSucceedData.Add(new SkuDetailsSucceedData
            {
                productId = product.sku,
                priceType = config.priceType,
                price = product.price / config.priceDivisor
            });
        }

        SkuDetailsSucceed?.Invoke(skuDetailsSucceedData);
    }

    public override void PurchaseProduct(string _SKU)
    {
        if (!CanPay)
        {
            PurchaseProductFailed?.Invoke(NoServer);
            return;
        }

        Server.CreateInvoice(_SKU, invoice => OpenInvoice(_SKU, invoice), error => PurchaseProductFailed?.Invoke(error));
    }

    private void OpenInvoice(string sku, BaleInvoice invoice)
    {
        PaymentPageOpened?.Invoke();
        BaleManager.Instance.OpenInvoice(invoice.invoice, status =>
        {
            if (status == BaleInvoiceStatus.Paid || status == BaleInvoiceStatus.Pending)
                StartCoroutine(ConfirmPurchase(sku, invoice.orderId));
            else
                PurchaseProductFailed?.Invoke(status.ToString());
        });
    }

    private IEnumerator ConfirmPurchase(string sku, string orderId)
    {
        for (int attempt = 0; attempt < config.confirmAttempts; attempt++)
        {
            bool answered = false;
            LoadOwned(() => answered = true, _ => answered = true);
            yield return new WaitUntil(() => answered);

            if (owned.Exists(purchase => purchase.orderId == orderId))
            {
                PurchaseProductSucceed?.Invoke(new PurchaseProductSucceedData { productId = sku, purchaseToken = orderId });
                yield break;
            }

            yield return new WaitForSecondsRealtime(config.confirmDelaySeconds);
        }

        PurchaseProductFailed?.Invoke(NotConfirmed);
    }

    public override void ConsumeProduct(string _SKU)
    {
        if (!CanPay)
        {
            ConsumeProductFailed?.Invoke(NoServer);
            return;
        }

        if (owned.Exists(purchase => purchase.sku == _SKU))
            ConsumeOwned(_SKU);
        else
            LoadOwned(() => ConsumeOwned(_SKU), error => ConsumeProductFailed?.Invoke(error));
    }

    private void ConsumeOwned(string sku)
    {
        BalePurchase purchase = owned.Find(item => item.sku == sku);
        if (purchase == null)
        {
            ConsumeProductFailed?.Invoke(NotOwned);
            return;
        }

        Server.Consume(purchase.orderId, _ =>
        {
            owned.Remove(purchase);
            ConsumeProductSucceed?.Invoke(new ConsumeProductSucceedData { productId = sku, purchaseToken = purchase.orderId });
        }, error => ConsumeProductFailed?.Invoke(error));
    }

    public override void QueryPurchases()
    {
        if (!CanPay)
        {
            QueryPurchasesSucceed?.Invoke(new List<QueryPurchasesSucceedData>());
            return;
        }

        LoadOwned(() => QueryPurchasesSucceed?.Invoke(owned.ConvertAll(purchase =>
                new QueryPurchasesSucceedData { productId = purchase.sku, purchaseToken = purchase.orderId })),
            error => QueryPurchasesFailed?.Invoke(error));
    }

    public override void FindPendingPurchases()
    {
        if (!CanPay)
            return;

        LoadOwned(() =>
        {
            foreach (BalePurchase purchase in owned.ToArray())
                PendingPurchaseFound?.Invoke(new PurchaseProductSucceedData { productId = purchase.sku, purchaseToken = purchase.orderId });
        }, error => Debug.LogWarning($"BaleStore - FindPendingPurchases - {error}"));
    }

    private void LoadOwned(Action onDone, Action<string> onError)
    {
        Server.GetPurchases(purchases =>
        {
            owned.Clear();
            owned.AddRange(purchases);
            onDone();
        }, onError);
    }

    public override void CheckForUpdate(Action<MarketUpdateResult> callback)
    {
        callback?.Invoke(null);
    }
}
#endif
