using System;
using UnityEngine;

public static class StoreLink
{
    public const string ViewAction = "android.intent.action.VIEW";
    public const string EditAction = "android.intent.action.EDIT";

    public static void Open(string url, string webUrl, string storePackage = null, string action = ViewAction)
    {
        if (!TryOpen(url, storePackage, action))
            Application.OpenURL(webUrl);
    }

    public static bool TryOpen(string url, string storePackage = null, string action = ViewAction)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (AndroidJavaClass uriClass = new AndroidJavaClass("android.net.Uri"))
            using (AndroidJavaObject uri = uriClass.CallStatic<AndroidJavaObject>("parse", url))
            using (AndroidJavaObject intent = new AndroidJavaObject("android.content.Intent", action))
            using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                intent.Call<AndroidJavaObject>("setData", uri)?.Dispose();
                if (!string.IsNullOrEmpty(storePackage))
                    intent.Call<AndroidJavaObject>("setPackage", storePackage)?.Dispose();
                activity.Call("startActivity", intent);
            }

            return true;
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"StoreLink - {url} did not open: {exception.Message}");
            return false;
        }
#else
        return false;
#endif
    }
}
