using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;

namespace SRTS.Patches;

[HarmonyPatch(typeof(Dialog_Trade), "MassUsage", MethodType.Getter)]
public static class Dialog_Trade_MassUsage
{
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator ilg)
    {
        return StartUp.SRTSMassUsageCaravanTranspiler(instructions, ilg);
    }
}