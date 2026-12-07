#if DEBUG && IAmDiFFoZ
using Barotrauma.LuaCs;
using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;

namespace UsableTreatment.Patches;

[HarmonyPatch(typeof(AssemblyLoader))]
internal static class Patch_AssemblyLoader
{
    [HarmonyPatch(nameof(AssemblyLoader.CompileScriptAssembly))]
    [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> DumpCompiledAssemblyToFile(IEnumerable<CodeInstruction> instructions)
    {
        var matcher = new CodeMatcher(instructions);

        matcher.SearchForward(ci => ci.opcode == OpCodes.Callvirt && ci.operand is MethodInfo m && m.Name == nameof(Stream.Seek))
            .Advance(2) // pop
            .Insert([
                new(OpCodes.Ldarg_1),
                new(OpCodes.Ldloc_1),
                CodeInstruction.Call(() => DumpToFile)
                ]);

        return matcher.InstructionEnumeration();
    }

    public static void DumpToFile(string assemblyName, MemoryStream stream)
    {
        if (Directory.CreateDirectory("Dump") == null)
        {
            return;
        }

        File.WriteAllBytes(Path.Combine("Dump", assemblyName + ".dll"), stream.ToArray());
    }
}
#endif