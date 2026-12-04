using Barotrauma.LuaCs.Events;
using HarmonyLib;
using System.Reflection;
using UsableTreatment.Patches;

namespace UsableTreatment;

internal sealed class LuaCsEventListener : IEventPluginPreInitialize, IEventAssemblyUnloading
{
    private Harmony? m_Harmony;
    private Assembly? m_PatchedAssembly;

    public void PreInitPatching()
    {

    }

    public void OnAssemblyUnloading(Assembly assembly)
    {
    }

    public void Unpatch()
    {
    }
}
