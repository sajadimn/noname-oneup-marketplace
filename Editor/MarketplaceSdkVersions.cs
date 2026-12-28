using System;

[Serializable]
public class MarketplaceSdkVersions
{
    public string purchasing = MarketplaceManifestEditor.PurchasingVersion;
    public string appUpdate = MarketplaceManifestEditor.AppUpdateVersion;
    public string review = MarketplaceManifestEditor.ReviewVersion;
    public string myketBilling = MyketGradle.BillingVersion;
    public string bazaarPoolakey = BazaarGradle.PoolakeyVersion;
    public string bazaarKotlin = BazaarGradle.KotlinVersion;
}
