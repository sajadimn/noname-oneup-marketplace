using System.Collections.Generic;
using UnityEngine;

public class MarketplaceData : ScriptableObject
{
    public const string FileName = "MarketplaceData";

    public List<MarketplaceStoreData> marketplaces = new List<MarketplaceStoreData>();
    public Canvas loaderPrefab;
    public float showLoaderTimeOut = 5;
    public float[] retryDelaySeconds = { 2f, 5f, 10f };
    public float internetCheckSeconds = 1f;
}
