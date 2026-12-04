using Barotrauma;
using Barotrauma.LuaCs.Events;
using Barotrauma.Plugins;
using System.Reflection;
using UsableTreatment.Patches;

namespace UsableTreatment;

internal static class LuaCsEvents
{
    private static readonly LuaCsEventListener s_Listener = new();
    private static bool m_Installed;

    public static void Install()
    {
        if (FindLoadedLuaCsAssembly() == null)
        {
            return;
        }

        var harmony = Plugin.Instance.HarmonyProvider.GetHarmony();
        harmony.PatchAll(typeof(Patch_EventService));

        Subscribe();
        m_Installed = true;
    }

    public static void Uninstall()
    {
        if (!m_Installed)
        {
            return;
        }

        m_Installed = false;
        s_Listener.Unpatch();

        var eventService = LuaCsSetup.Instance.EventService;
        eventService.Unsubscribe<IEventPluginPreInitialize>(s_Listener);
        eventService.Unsubscribe<IEventAssemblyUnloading>(s_Listener);
    }

    public static void Subscribe()
    {
        var eventService = LuaCsSetup.Instance.EventService;
        eventService.Subscribe<IEventPluginPreInitialize>(s_Listener);
        eventService.Subscribe<IEventAssemblyUnloading>(s_Listener);
    }

    internal static void SubscribeAfterReset()
    {
        if (m_Installed)
        {
            Subscribe();
        }
    }

    private static Assembly? FindLoadedLuaCsAssembly()
    {
        var luaCsPackage = LuaCsSetup.GetLuaCsPackage();
        foreach (PluginLoader.LoadedPlugin plugin in PluginLoader.LoadedPlugins)
        {
            if (plugin.Data.ContentPackage == luaCsPackage)
            {
                return plugin.Assembly;
            }
        }

        return null;
    }
}
