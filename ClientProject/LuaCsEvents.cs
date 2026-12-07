using Barotrauma;
using Barotrauma.LuaCs.Events;
using System.Reflection;
using UsableTreatment.Patches;

namespace UsableTreatment;

internal class LuaCsEvents : IEventPluginPreInitialize, IEventAssemblyUnloading, IDisposable
{
    // todo
    // switch IEventPluginPreInitialize to IEventAssemblyLoaded when event will be implemented
    // https://github.com/Luatrauma/LuaCsForBarotraumaPlugin/issues/11

    private bool m_Installed;

    public void Install()
    {
        var harmony = UsableTreatmentPlugin.Instance.HarmonyProvider.GetHarmony();
        harmony.PatchAll(typeof(Patch_EventService));

        Subscribe();
        m_Installed = true;
    }

    private void Subscribe()
    {
        var eventService = LuaCsSetup.Instance.EventService;
        eventService.Subscribe<IEventPluginPreInitialize>(this);
        eventService.Subscribe<IEventAssemblyUnloading>(this);
    }

    internal void SubscribeAfterReset()
    {
        UsableTreatmentPlugin.Instance.DebugConsole.NewMessage("Lua reset, resubscribe events");
        if (m_Installed)
        {
            Subscribe();
        }
    }

    public void PreInitPatching()
    {
        
    }

    public void OnAssemblyUnloading(Assembly assembly)
    {
        
    }

    public void Dispose()
    {
        if (!m_Installed)
        {
            return;
        }

        m_Installed = false;

        var eventService = LuaCsSetup.Instance.EventService;
        eventService.Unsubscribe<IEventPluginPreInitialize>(this);
        eventService.Unsubscribe<IEventAssemblyUnloading>(this);
    }
}
