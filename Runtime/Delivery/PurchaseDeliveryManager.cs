using System;
using System.Collections;
using UnityEngine;

public class PurchaseDeliveryManager : MonoSingleton<PurchaseDeliveryManager>
{
    public const string SaveKey = "OneUp.Marketplace.PurchaseDelivery";

    private PurchaseDelivery delivery;
    private MarketplaceData config;
    private NetworkReachability reachability;
    private bool isInitialized;

    public event Action<PendingPurchase> Changed
    {
        add => Delivery.Changed += value;
        remove => Delivery.Changed -= value;
    }

    public Action<PendingPurchase, Action, Action> CheckOnServer
    {
        get => Delivery.CheckOnServer;
        set => Delivery.CheckOnServer = value;
    }

    public Action<PendingPurchase> GiveRewards
    {
        get => Delivery.GiveRewards;
        set => Delivery.GiveRewards = value;
    }

    public Func<string> LoadQueue
    {
        get => Delivery.LoadQueue;
        set => Delivery.LoadQueue = value;
    }

    public Action<string> SaveQueue
    {
        get => Delivery.SaveQueue;
        set => Delivery.SaveQueue = value;
    }

    private PurchaseDelivery Delivery
    {
        get
        {
            if (delivery == null)
            {
                delivery = new PurchaseDelivery(Consume, RetryLater, () => Config.retryDelaySeconds);
                delivery.LoadQueue = () => PlayerPrefs.GetString(SaveKey, string.Empty);
                delivery.SaveQueue = json =>
                {
                    PlayerPrefs.SetString(SaveKey, json);
                    PlayerPrefs.Save();
                };
            }
            return delivery;
        }
    }

    private MarketplaceData Config
    {
        get
        {
            if (config == null)
                config = Resources.Load<MarketplaceData>(MarketplaceData.FileName);
            if (config == null)
                config = ScriptableObject.CreateInstance<MarketplaceData>();
            return config;
        }
    }

    public void Init()
    {
        if (isInitialized)
            return;
        isInitialized = true;
        MarketplaceManager.Instance.PurchaseRecovered += RecoverPurchase;
        reachability = Application.internetReachability;
        StartCoroutine(CheckReachability());
        Delivery.Restore();
        MarketplaceManager.Instance.FindPendingPurchases();
    }

    protected override void OnDestroySingleton()
    {
        if (MarketplaceManager.Instance != null)
            MarketplaceManager.Instance.PurchaseRecovered -= RecoverPurchase;
    }

    public PendingPurchase Deliver(PurchaseProductSucceedData purchaseData, float price, Action onDelivered)
    {
        return Delivery.Deliver(purchaseData, price, onDelivered);
    }

    public void Retry(PendingPurchase pending)
    {
        Delivery.Retry(pending);
    }

    private void RecoverPurchase(PurchaseProductSucceedData purchaseData)
    {
        MarketplaceManager.Instance.GetSKUDetail(purchaseData.productId,
            skuDetail => Deliver(purchaseData, skuDetail != null ? skuDetail.price : 0, null), true);
    }

    private void Consume(string sku, Action onDone, Action onFailed)
    {
        MarketplaceManager.Instance.SendConsume(sku, false,
            data => onDone(),
            exception => onFailed(),
            error => onFailed());
    }

    private void RetryLater(PendingPurchase pending, float delay)
    {
        StartCoroutine(RetryAfter(pending, delay));
    }

    private IEnumerator RetryAfter(PendingPurchase pending, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        Delivery.RetryDue(pending);
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
            return;
        if (delivery != null)
            delivery.RetryAll();
        if (isInitialized)
            MarketplaceManager.Instance.FindPendingPurchases();
    }

    private IEnumerator CheckReachability()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(Config.internetCheckSeconds);
            NetworkReachability now = Application.internetReachability;
            if (reachability == NetworkReachability.NotReachable && now != NetworkReachability.NotReachable)
            {
                Delivery.RetryAll();
                MarketplaceManager.Instance.FindPendingPurchases();
            }
            reachability = now;
        }
    }
}
