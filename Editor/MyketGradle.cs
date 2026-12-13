using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

public static class MyketGradle
{
    public const string BillingVersion = "2.2";
    public const string MarkerFile = "MyketBilling.txt";
    public const string MavenUrl = "https://maven.myket.ir";

    private const string BillingPackage = "ir.myket:billing-unity";
    private const string Repository = "        maven { url '" + MavenUrl + "' }";
    private const string RepositoriesBlock = @"dependencyResolutionManagement\s*\{[^{}]*?repositories\s*\{[^\n]*\n";
    private const string DependenciesBlock = @"dependencies\s*\{[^\n]*\n";
    private const string DefaultConfigBlock = @"defaultConfig\s*\{[^\n]*\n";

    private static readonly string[][] MarketValues =
    {
        new[] { "marketApplicationId", "ir.mservices.market" },
        new[] { "marketBindAddress", "ir.mservices.market.InAppBillingService.BIND" },
        new[] { "marketPermission", "ir.mservices.market.BILLING" },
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
        return File.Exists(System.IO.Path.Combine(marketFolder, MarkerFile));
    }

    public static bool Apply(string unityLibraryPath, string marketFolder, string version)
    {
        if (!IsMyketBuild(marketFolder))
            return false;

        string root = Directory.GetParent(unityLibraryPath).FullName;
        Edit(System.IO.Path.Combine(root, "settings.gradle"), AddRepository);
        Edit(System.IO.Path.Combine(root, "launcher", "build.gradle"), text => AddMarketValues(AddDependency(text, version)));
        Edit(System.IO.Path.Combine(unityLibraryPath, "proguard-unity.txt"), AddProguardRules);
        return true;
    }

    public static string AddRepository(string settings)
    {
        if (settings.Contains(MavenUrl))
            return settings;

        return InsertAfter(settings, RepositoriesBlock, Repository + "\n");
    }

    public static string AddDependency(string launcher, string version)
    {
        string dependency = $"implementation '{BillingPackage}:{version}'";
        Regex existing = new Regex($@"implementation\s+['""]{Regex.Escape(BillingPackage)}:[^'""]*['""]");
        if (existing.IsMatch(launcher))
            return existing.Replace(launcher, dependency);

        return InsertAfter(launcher, DependenciesBlock, "    " + dependency + "\n");
    }

    public static string AddMarketValues(string launcher)
    {
        string values = string.Concat(MarketValues
            .Where(value => !launcher.Contains($"\"{value[0]}\""))
            .Select(value => $"        manifestPlaceholders.put(\"{value[0]}\", \"{value[1]}\")\n"));
        if (values.Length == 0)
            return launcher;

        return InsertAfter(launcher, DefaultConfigBlock, values);
    }

    public static string AddProguardRules(string proguard)
    {
        string missing = string.Concat(ProguardRules.Where(rule => !proguard.Contains(rule)).Select(rule => rule + "\n"));
        if (missing.Length == 0)
            return proguard;

        string text = proguard.Length == 0 || proguard.EndsWith("\n") ? proguard : proguard + "\n";
        return text + missing;
    }

    private static string InsertAfter(string text, string pattern, string insert)
    {
        Match match = Regex.Match(text, pattern);
        if (!match.Success)
            throw new InvalidDataException($"MyketGradle - Cannot find {pattern}");

        return text.Insert(match.Index + match.Length, insert);
    }

    private static void Edit(string path, System.Func<string, string> change)
    {
        string text = File.Exists(path) ? File.ReadAllText(path) : string.Empty;
        File.WriteAllText(path, change(text));
    }
}
