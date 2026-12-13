using UnityEditor.Android;
using UnityEngine;

public class MyketGradleBuildStep : IPostGenerateGradleAndroidProject
{
    public int callbackOrder => 100;

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        if (MyketGradle.Apply(path, ZarinPalManifest.CurrentMarketFolder, MarketplaceSdkVersionsConfig.Load().myketBilling))
            Debug.Log("MyketGradleBuildStep - Myket billing added to the Gradle project");
    }
}
