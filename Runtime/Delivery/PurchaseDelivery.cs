using System;
using System.Collections.Generic;

public class PurchaseDelivery
{
    public event Action<PendingPurchase> Changed;
    public Action<PendingPurchase, Action, Action> CheckOnServer;
    public Action<PendingPurchase> GiveRewards;

    private readonly List<PendingPurchase> pendingPurchases = new List<PendingPurchase>();
    private readonly List<string> knownTokens = new List<string>();
    private readonly Action<string, Action, Action> consume;
    private readonly Action<PendingPurchase, float> retryLater;
    private readonly Func<float[]> retryDelays;
    private PendingPurchase current;

    public IReadOnlyList<PendingPurchase> Pending => pendingPurchases;

    public PurchaseDelivery(Action<string, Action, Action> consume, Action<PendingPurchase, float> retryLater,
        Func<float[]> retryDelays)
    {
        this.consume = consume;
        this.retryLater = retryLater;
        this.retryDelays = retryDelays;
    }

    public PendingPurchase Deliver(PurchaseProductSucceedData purchaseData, float price, Action onDelivered)
    {
        PendingPurchase pending = pendingPurchases.Find(x => x.purchaseData.purchaseToken == purchaseData.purchaseToken);
        if (pending != null)
        {
            if (onDelivered != null)
                pending.onDelivered = onDelivered;
            Retry(pending);
            return pending;
        }

        pending = new PendingPurchase
        {
            purchaseData = purchaseData,
            price = price,
            onDelivered = onDelivered
        };
        if (!PurchaseDeliveryRule.IsNewPurchase(knownTokens, purchaseData.purchaseToken))
        {
            pending.state = PurchaseDeliveryState.Delivered;
            return pending;
        }

        knownTokens.Add(purchaseData.purchaseToken);
        pendingPurchases.Add(pending);
        SendNext();
        return pending;
    }

    public void Retry(PendingPurchase pending)
    {
        if (pending == null || pending.state != PurchaseDeliveryState.WaitingForRetry)
            return;
        pending.failedAttempts = 0;
        pending.state = PurchaseDeliveryState.Processing;
        Changed?.Invoke(pending);
        SendNext();
    }

    public void RetryAll()
    {
        foreach (PendingPurchase pending in pendingPurchases.ToArray())
            Retry(pending);
    }

    public void RetryDue(PendingPurchase pending)
    {
        pending.isWaiting = false;
        SendNext();
    }

    private void SendNext()
    {
        if (current != null)
            return;
        current = pendingPurchases.Find(x => x.state == PurchaseDeliveryState.Processing && !x.isWaiting);
        if (current == null)
            return;

        if (CheckOnServer != null)
            CheckOnServer(current, Consume, Failed);
        else
            Consume();
    }

    private void Consume()
    {
        consume(current.purchaseData.productId, Delivered, Failed);
    }

    private void Delivered()
    {
        PendingPurchase pending = current;
        current = null;
        pending.state = PurchaseDeliveryState.Delivered;
        pendingPurchases.Remove(pending);
        Changed?.Invoke(pending);
        if (pending.onDelivered != null)
            pending.onDelivered();
        else
            GiveRewards?.Invoke(pending);
        SendNext();
    }

    private void Failed()
    {
        PendingPurchase pending = current;
        current = null;
        float[] delays = retryDelays();
        pending.failedAttempts++;
        pending.state = PurchaseDeliveryRule.StateAfterFailure(pending.failedAttempts, delays);
        float delay = PurchaseDeliveryRule.RetryDelay(pending.failedAttempts, delays);
        if (delay >= 0f)
        {
            pending.isWaiting = true;
            retryLater(pending, delay);
        }
        Changed?.Invoke(pending);
        SendNext();
    }
}
