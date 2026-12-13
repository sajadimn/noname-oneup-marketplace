using System.IO;
using System.Linq;

public static class MyketGradle
{
    public const string BillingVersion = "2.2";
    public const string MarkerFile = "MyketBilling.txt";
    public const string MavenUrl = "https://maven.myket.ir";

    private const string BillingPackage = "ir.myket:billing-unity";
    private const string DefaultConfigBlock = @"defaultConfig\s*\{[^\n]*\n";

    private static readonly string[][] MarketValues =
    {
        new[] { "marketApplicationId", "ir.mservices.market" },
        new[] { "marketBindAddress", "ir.mservices.market.InAppBillingService.BIND" },
        new[] { "marketPermission", "ir.mservices.market.BILLING" },
    };

    private static readonly string[] DuplicateResources =
    {
        "META-INF/versions/9/OSGI-INF/MANIFEST.MF",
    };

    private static readonly string[] ProguardRules =
    {
        "-keep class ir.myket.billingclient.** { *; }",
        "-keep interface ir.myket.billingclient.** { *; }",
        "-keep class com.android.vending.billing.** { *; }",
        "-keep interface com.android.vending.billing.** { *; }",
    };

    public static bool IsMyketBuild(string marketFolder)
    {
        return MarketGradle.IsMarketBuild(marketFolder, MarkerFile);
    }

    public static bool Apply(string unityLibraryPath, string marketFolder, string version)
    {
        if (!IsMyketBuild(marketFolder))
            return false;

        string root = Directory.GetParent(unityLibraryPath).FullName;
        MarketGradle.Edit(System.IO.Path.Combine(root, "settings.gradle"), AddRepository);
        MarketGradle.Edit(System.IO.Path.Combine(root, "launcher", "build.gradle"), text => AddPackagingExcludes(AddMarketValues(AddDependency(text, version))));
        MarketGradle.Edit(System.IO.Path.Combine(unityLibraryPath, "proguard-unity.txt"), AddProguardRules);
        return true;
    }

    public static string AddRepository(string settings)
    {
        return MarketGradle.AddRepository(settings, MavenUrl);
    }

    public static string AddDependency(string launcher, string version)
    {
        return MarketGradle.AddDependency(launcher, BillingPackage, version);
    }

    public static string AddMarketValues(string launcher)
    {
        string values = string.Concat(MarketValues
            .Where(value => !launcher.Contains($"\"{value[0]}\""))
            .Select(value => $"        manifestPlaceholders.put(\"{value[0]}\", \"{value[1]}\")\n"));
        if (values.Length == 0)
            return launcher;

        return MarketGradle.InsertAfter(launcher, DefaultConfigBlock, values);
    }

    public static string AddPackagingExcludes(string launcher)
    {
        return MarketGradle.AddPackagingExcludes(launcher, DuplicateResources);
    }

    public static string AddProguardRules(string proguard)
    {
        return MarketGradle.AddProguardRules(proguard, ProguardRules);
    }
}
