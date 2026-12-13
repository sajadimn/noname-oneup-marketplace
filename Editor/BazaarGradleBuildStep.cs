using UnityEditor.Android;
using UnityEngine;

public class BazaarGradleBuildStep : IPostGenerateGradleAndroidProject
{
    public int callbackOrder => 100;

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        MarketplaceSdkVersions versions = MarketplaceSdkVersionsConfig.Load();
        if (BazaarGradle.Apply(path, ZarinPalManifest.CurrentMarketFolder, versions.bazaarPoolakey, versions.bazaarKotlin))
            Debug.Log("BazaarGradleBuildStep - Bazaar billing added to the Gradle project");
    }
}
