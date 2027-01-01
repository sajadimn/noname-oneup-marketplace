using System;
using System.Collections;
using System.Collections.Generic;
#if ONEUP_REVIEW && (UNITY_ANDROID || UNITY_EDITOR)
using Google.Play.Common;
using Google.Play.Review;
#endif
using UnityEngine;

public abstract class Marketplace : MonoSingleton<Marketplace>
{
    private const string GooglePlayPackage = "com.android.vending";

    protected MarketplaceType marketplaceType;
    protected MarketUpdateResult marketUpdateResult = null;

    public Action PaymentPageOpened;
    public virtual bool CanPay => true;

    public MarketplaceType GetMarketplaceType()
    {
        return marketplaceType;
    }

    public abstract void Init(MarketplaceConfig _config);
    public abstract void LoadMarketplace();
    public abstract void Rate();
    public abstract void AppPage();
    protected abstract void SetEvents();
    protected abstract void DestroyEvents();
    public abstract void SkuDetails(string[] _SKU);
    public Action<List<SkuDetailsSucceedData>> SkuDetailsSucceed;
    public Action<string> SkuDetailsFailed;
    public abstract void PurchaseProduct(string _SKU);
    public Action<PurchaseProductSucceedData> PurchaseProductSucceed;
    public Action<string> PurchaseProductFailed;
    public abstract void ConsumeProduct(string _SKU);
    public Action<ConsumeProductSucceedData> ConsumeProductSucceed;
    public Action<string> ConsumeProductFailed;

    public abstract void QueryPurchases();
    public Action<List<QueryPurchasesSucceedData>> QueryPurchasesSucceed;
    public Action<string> QueryPurchasesFailed;
    public Action<PurchaseProductSucceedData> PendingPurchaseFound;

    public virtual void FindPendingPurchases()
    {
    }

    protected List<SkuDetailsSucceedData> skuDetailsSucceedData = new List<SkuDetailsSucceedData>();
    public abstract void CheckForUpdate(Action<MarketUpdateResult> callback);

    public static string GetSeparatedPrice(float price)
    {
        return String.Format("{0:#,##0.##}", price);
    }

    protected void RateOnGooglePlay()
    {
        if (Application.installerName != GooglePlayPackage)
        {
            OpenStoreList();
            return;
        }

#if ONEUP_REVIEW && UNITY_ANDROID && !UNITY_EDITOR
        StartCoroutine(ReviewCoroutine(OpenGooglePlayPage));
#else
        OpenGooglePlayPage();
#endif
    }

    protected void OpenGooglePlayPage()
    {
        if (!StoreLink.TryOpen(GetMarketUrl(), GooglePlayPackage))
            OpenStoreList();
    }

    private static void OpenStoreList()
    {
        StoreLink.Open(GetMarketUrl(), $"https://play.google.com/store/apps/details?id={Application.identifier}");
    }

    private static string GetMarketUrl()
    {
        return $"market://details?id={Application.identifier}";
    }

#if ONEUP_REVIEW && (UNITY_ANDROID || UNITY_EDITOR)
    private bool isReviewing;

    protected IEnumerator ReviewCoroutine(Action openStorePage)
    {
        if (isReviewing)
            yield break;

        isReviewing = true;
        ReviewManager reviewManager = null;
        PlayAsyncOperation<PlayReviewInfo, ReviewErrorCode> request = null;
        try
        {
            reviewManager = new ReviewManager();
            request = reviewManager.RequestReviewFlow();
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }

        if (request != null)
            yield return request;
        if (request == null || !request.IsSuccessful)
        {
            FailReview(request?.Error, openStorePage);
            yield break;
        }

        PlayAsyncOperation<VoidResult, ReviewErrorCode> launch = null;
        try
        {
            launch = reviewManager.LaunchReviewFlow(request.GetResult());
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }

        if (launch != null)
            yield return launch;
        if (launch == null || !launch.IsSuccessful)
        {
            FailReview(launch?.Error, openStorePage);
            yield break;
        }

        isReviewing = false;
        Debug.Log($"{marketplaceType} - Review flow finished");
    }

    private void FailReview(ReviewErrorCode? error, Action openStorePage)
    {
        isReviewing = false;
        Debug.LogWarning($"{marketplaceType} - Review flow failed: {error}, opening the store page");
        openStorePage();
    }
#endif
}
