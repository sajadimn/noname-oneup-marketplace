using UnityEditor;

public static class MarketplaceTestStoreMenu
{
    private const string Folder = "OneUp/Marketplace/Test Store/";

    [MenuItem(Folder + "Off", false, 0)]
    private static void Off() => Set(TestStoreMode.Off);

    [MenuItem(Folder + "Off", true)]
    private static bool OffCheck() => Check(TestStoreMode.Off);

    [MenuItem(Folder + "Purchases Succeed", false, 1)]
    private static void Succeed() => Set(TestStoreMode.Succeed);

    [MenuItem(Folder + "Purchases Succeed", true)]
    private static bool SucceedCheck() => Check(TestStoreMode.Succeed);

    [MenuItem(Folder + "Purchases Fail", false, 2)]
    private static void PurchaseFails() => Set(TestStoreMode.PurchaseFails);

    [MenuItem(Folder + "Purchases Fail", true)]
    private static bool PurchaseFailsCheck() => Check(TestStoreMode.PurchaseFails);

    [MenuItem(Folder + "Consume Fails", false, 3)]
    private static void ConsumeFails() => Set(TestStoreMode.ConsumeFails);

    [MenuItem(Folder + "Consume Fails", true)]
    private static bool ConsumeFailsCheck() => Check(TestStoreMode.ConsumeFails);

    [MenuItem(Folder + "Paid But Not Reported", false, 4)]
    private static void PurchaseNotReported() => Set(TestStoreMode.PurchaseNotReported);

    [MenuItem(Folder + "Paid But Not Reported", true)]
    private static bool PurchaseNotReportedCheck() => Check(TestStoreMode.PurchaseNotReported);

    [MenuItem(Folder + "Find Pending Purchases", false, 20)]
    private static void FindPending() => MarketplaceManager.Instance.FindPendingPurchases();

    [MenuItem(Folder + "Find Pending Purchases", true)]
    private static bool FindPendingCheck() => EditorApplication.isPlaying && MarketplaceTestStore.IsOn;

    public static void Set(TestStoreMode mode)
    {
        EditorPrefs.SetInt(MarketplaceTestStore.ModeKey, (int)mode);
    }

    private static bool Check(TestStoreMode mode)
    {
        Menu.SetChecked(Folder + MenuName(mode), MarketplaceTestStore.Mode == mode);
        return true;
    }

    private static string MenuName(TestStoreMode mode)
    {
        switch (mode)
        {
            case TestStoreMode.Succeed:
                return "Purchases Succeed";
            case TestStoreMode.PurchaseFails:
                return "Purchases Fail";
            case TestStoreMode.ConsumeFails:
                return "Consume Fails";
            case TestStoreMode.PurchaseNotReported:
                return "Paid But Not Reported";
            default:
                return "Off";
        }
    }
}
