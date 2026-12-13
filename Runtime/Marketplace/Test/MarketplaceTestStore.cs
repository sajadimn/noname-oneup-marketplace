public static class MarketplaceTestStore
{
    public const string ModeKey = "OneUp.Marketplace.TestStoreMode";

    private static TestStoreMode? overrideMode;

    public static TestStoreMode Mode
    {
        get
        {
            if (overrideMode.HasValue)
                return overrideMode.Value;
#if UNITY_EDITOR
            return (TestStoreMode)UnityEditor.EditorPrefs.GetInt(ModeKey, (int)TestStoreMode.Off);
#else
            return TestStoreMode.Off;
#endif
        }
    }

    public static bool IsOn => Mode != TestStoreMode.Off;

    public static void Override(TestStoreMode? mode)
    {
        overrideMode = mode;
    }
}
