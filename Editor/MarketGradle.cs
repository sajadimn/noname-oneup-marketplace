using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

public static class MarketGradle
{
    public const string CurrentMarketFolder = "Assets/Plugins/Android/Market";

    private const string RepositoriesBlock = @"dependencyResolutionManagement\s*\{[^{}]*?repositories\s*\{[^\n]*\n";
    private const string DependenciesBlock = @"dependencies\s*\{[^\n]*\n";

    public static bool IsMarketBuild(string marketFolder, string markerFile)
    {
        return File.Exists(System.IO.Path.Combine(marketFolder, markerFile));
    }

    public static string AddRepository(string settings, string url)
    {
        if (settings.Contains(url))
            return settings;

        return InsertAfter(settings, RepositoriesBlock, "        maven { url '" + url + "' }\n");
    }

    public static string AddDependency(string launcher, string package, string version)
    {
        string dependency = $"implementation '{package}:{version}'";
        Regex existing = new Regex($@"implementation\s+['""]{Regex.Escape(package)}:[^'""]*['""]");
        if (existing.IsMatch(launcher))
            return existing.Replace(launcher, dependency);

        return InsertAfter(launcher, DependenciesBlock, "    " + dependency + "\n");
    }

    public static string AddProguardRules(string proguard, string[] rules)
    {
        string missing = string.Concat(rules.Where(rule => !proguard.Contains(rule)).Select(rule => rule + "\n"));
        if (missing.Length == 0)
            return proguard;

        string text = proguard.Length == 0 || proguard.EndsWith("\n") ? proguard : proguard + "\n";
        return text + missing;
    }

    public static string AddPackagingExcludes(string launcher, string[] paths)
    {
        string[] missing = paths.Where(path => !launcher.Contains($"excludes += ['{path}']")).ToArray();
        if (missing.Length == 0)
            return launcher;

        string excludes = string.Concat(missing.Select(path => $"            excludes += ['{path}']\n"));
        return launcher.TrimEnd('\n') + "\n\nandroid {\n    packaging {\n        resources {\n" + excludes + "        }\n    }\n}\n";
    }

    public static string InsertAfter(string text, string pattern, string insert)
    {
        Match match = Regex.Match(text, pattern);
        if (!match.Success)
            throw new InvalidDataException($"MarketGradle - Cannot find {pattern}");

        return text.Insert(match.Index + match.Length, insert);
    }

    public static void Edit(string path, System.Func<string, string> change)
    {
        string text = File.Exists(path) ? File.ReadAllText(path) : string.Empty;
        File.WriteAllText(path, change(text));
    }
}
