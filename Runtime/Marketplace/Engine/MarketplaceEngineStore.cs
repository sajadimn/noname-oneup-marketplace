public static class MarketplaceEngineStore
{
    public const string ModeKey = "OneUp.Marketplace.EngineStoreMode";

    public static EngineStoreMode Mode
    {
        get
        {
#if UNITY_EDITOR
            return (EngineStoreMode)UnityEditor.EditorPrefs.GetInt(ModeKey, (int)EngineStoreMode.Off);
#else
            return EngineStoreMode.Off;
#endif
        }
    }

    public static bool IsOn => Mode != EngineStoreMode.Off;
}
