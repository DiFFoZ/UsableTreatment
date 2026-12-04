using Barotrauma;
using Barotrauma.Plugins;
using System.Reflection;

namespace UsableTreatment;

internal static class BetterHealthUiLocator
{
    public static ContentPackage? FindBHUIPackage()
    {
        var dependency = Plugin.Instance.ContentPackageRetrieval.ContentPackage.DependenciesPresent
            .FirstOrDefault(d => d.DependencyIdentifier == "BetterHealthUI");
        if (dependency == null)
        {
            return null;
        }

        if (dependency.TryResolve(ContentPackageManager.EnabledPackages.Regular, out var package))
        {
            return package;
        }

        return null;
    }

    public static Assembly? FindCompiledAssembly(ContentPackage package)
    {
        foreach (PluginLoader.LoadedPlugin plugin in PluginLoader.LoadedPlugins)
        {
            if (plugin.Data.ContentPackage == package)
            {
                return plugin.Assembly;
            }
        }

        return null;
    }

    public static MethodInfo? FindTreatmentPredicate(Assembly assembly)
    {
        var menuStyle = assembly.GetType("BetterHealthUI.BetterHealthUIMod+ExperimentalMenuStyle");
        if (menuStyle == null)
        {
            return null;
        }

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        foreach (var nested in menuStyle.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
        {
            foreach (var method in nested.GetMethods(flags))
            {
                if (method.Name.Contains("FindTreatmentItem"))
                {
                    return method;
                }
            }
        }

        return null;
    }
}
