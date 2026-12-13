using System.IO;

public static class BazaarGradle
{
    public const string PoolakeyVersion = "2.2.0";
    public const string KotlinVersion = "1.9.10";
    public const string MarkerFile = "BazaarBilling.txt";
    public const string JitpackUrl = "https://jitpack.io";

    private const string PoolakeyPackage = "com.github.cafebazaar.Poolakey:poolakey";
    private const string KotlinPackage = "org.jetbrains.kotlin:kotlin-stdlib-jdk7";

    private static readonly string[] ProguardRules =
    {
        "-keep class com.farsitel.bazaar.** { *; }",
        "-keep interface com.farsitel.bazaar.** { *; }",
        "-keep class ir.cafebazaar.poolakey.** { *; }",
        "-keep interface ir.cafebazaar.poolakey.** { *; }",
    };

    public static bool IsBazaarBuild(string marketFolder)
    {
        return MarketGradle.IsMarketBuild(marketFolder, MarkerFile);
    }

    public static bool Apply(string unityLibraryPath, string marketFolder, string poolakeyVersion, string kotlinVersion)
    {
        if (!IsBazaarBuild(marketFolder))
            return false;

        string root = Directory.GetParent(unityLibraryPath).FullName;
        MarketGradle.Edit(System.IO.Path.Combine(root, "settings.gradle"), AddRepository);
        MarketGradle.Edit(System.IO.Path.Combine(root, "launcher", "build.gradle"), text => AddDependencies(text, poolakeyVersion, kotlinVersion));
        MarketGradle.Edit(System.IO.Path.Combine(unityLibraryPath, "proguard-unity.txt"), AddProguardRules);
        return true;
    }

    public static string AddRepository(string settings)
    {
        return MarketGradle.AddRepository(settings, JitpackUrl);
    }

    public static string AddDependencies(string launcher, string poolakeyVersion, string kotlinVersion)
    {
        return MarketGradle.AddDependency(MarketGradle.AddDependency(launcher, PoolakeyPackage, poolakeyVersion), KotlinPackage, kotlinVersion);
    }

    public static string AddProguardRules(string proguard)
    {
        return MarketGradle.AddProguardRules(proguard, ProguardRules);
    }
}
