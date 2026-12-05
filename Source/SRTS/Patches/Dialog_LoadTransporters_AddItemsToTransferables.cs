using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;

namespace SRTS.Patches;

[HarmonyPatch(typeof(Dialog_LoadTransporters), "AddItemsToTransferables")]
public static class Dialog_LoadTransporters_AddItemsToTransferables
{
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator ilg)
    {
        return StartUp.AddItemsEntireMapNonHomeTranspiler(instructions, ilg);
    }
}