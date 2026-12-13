using System.Collections.Generic;

public static class PurchaseDeliveryRule
{
    public static float RetryDelay(int failedAttempts, float[] delays)
    {
        if (delays == null || failedAttempts < 1 || failedAttempts > delays.Length)
            return -1f;
        return delays[failedAttempts - 1];
    }

    public static PurchaseDeliveryState StateAfterFailure(int failedAttempts, float[] delays)
    {
        return RetryDelay(failedAttempts, delays) < 0f
            ? PurchaseDeliveryState.WaitingForRetry
            : PurchaseDeliveryState.Processing;
    }

    public static bool IsRecovery(string activeSku, string productId)
    {
        return string.IsNullOrEmpty(activeSku) || activeSku != productId;
    }

    public static bool IsNewPurchase(IList<string> knownTokens, string token)
    {
        if (string.IsNullOrEmpty(token))
            return false;
        return knownTokens == null || !knownTokens.Contains(token);
    }
}
