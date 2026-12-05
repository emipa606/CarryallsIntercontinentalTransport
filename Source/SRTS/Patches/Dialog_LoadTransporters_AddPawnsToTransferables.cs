using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SRTS.Patches;

[HarmonyPatch(typeof(Dialog_LoadTransporters), "AddPawnsToTransferables")]
public static class Dialog_LoadTransporters_AddPawnsToTransferables
{
    public static bool Prefix(List<CompTransporter> ___transporters, Map ___map, Dialog_LoadTransporters __instance)
    {
        return !ModLister.HasActiveModWithName("Save Our Ship 2") ||
               StartUp.CustomOptionsPawnsToTransportOverride(___transporters, ___map, __instance);
    }

    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator ilg)
    {
        return ModLister.HasActiveModWithName("Save Our Ship 2")
            ? instructions
            : StartUp.CustomOptionsPawnsToTransportTranspiler(instructions, ilg);
    }
}