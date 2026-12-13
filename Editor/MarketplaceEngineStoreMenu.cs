using UnityEditor;

public static class MarketplaceEngineStoreMenu
{
    private const string Folder = "OneUp/Marketplace/Engine Store/";

    [MenuItem(Folder + "Off", false, 0)]
    private static void Off() => Set(EngineStoreMode.Off);

    [MenuItem(Folder + "Off", true)]
    private static bool OffCheck() => Check(EngineStoreMode.Off);

    [MenuItem(Folder + "Purchases Succeed", false, 1)]
    private static void Succeed() => Set(EngineStoreMode.Succeed);

    [MenuItem(Folder + "Purchases Succeed", true)]
    private static bool SucceedCheck() => Check(EngineStoreMode.Succeed);

    [MenuItem(Folder + "Purchases Fail", false, 2)]
    private static void PurchaseFails() => Set(EngineStoreMode.PurchaseFails);

    [MenuItem(Folder + "Purchases Fail", true)]
    private static bool PurchaseFailsCheck() => Check(EngineStoreMode.PurchaseFails);

    [MenuItem(Folder + "Consume Fails", false, 3)]
    private static void ConsumeFails() => Set(EngineStoreMode.ConsumeFails);

    [MenuItem(Folder + "Consume Fails", true)]
    private static bool ConsumeFailsCheck() => Check(EngineStoreMode.ConsumeFails);

    [MenuItem(Folder + "Paid But Not Reported", false, 4)]
    private static void PurchaseNotReported() => Set(EngineStoreMode.PurchaseNotReported);

    [MenuItem(Folder + "Paid But Not Reported", true)]
    private static bool PurchaseNotReportedCheck() => Check(EngineStoreMode.PurchaseNotReported);

    [MenuItem(Folder + "Find Pending Purchases", false, 20)]
    private static void FindPending() => MarketplaceManager.Instance.FindPendingPurchases();

    [MenuItem(Folder + "Find Pending Purchases", true)]
    private static bool FindPendingCheck() => EditorApplication.isPlaying && MarketplaceEngineStore.IsOn;

    public static void Set(EngineStoreMode mode)
    {
        EditorPrefs.SetInt(MarketplaceEngineStore.ModeKey, (int)mode);
    }

    private static bool Check(EngineStoreMode mode)
    {
        Menu.SetChecked(Folder + MenuName(mode), MarketplaceEngineStore.Mode == mode);
        return true;
    }

    private static string MenuName(EngineStoreMode mode)
    {
        switch (mode)
        {
            case EngineStoreMode.Succeed:
                return "Purchases Succeed";
            case EngineStoreMode.PurchaseFails:
                return "Purchases Fail";
            case EngineStoreMode.ConsumeFails:
                return "Consume Fails";
            case EngineStoreMode.PurchaseNotReported:
                return "Paid But Not Reported";
            default:
                return "Off";
        }
    }
}
