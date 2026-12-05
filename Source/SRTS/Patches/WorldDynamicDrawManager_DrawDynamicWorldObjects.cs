using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld.Planet;

namespace SRTS.Patches;

[HarmonyPatch(typeof(WorldDynamicDrawManager), nameof(WorldDynamicDrawManager.DrawDynamicWorldObjects))]
public static class WorldDynamicDrawManager_DrawDynamicWorldObjects
{
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator ilg)
    {
        return StartUp.DrawDynamicSRTSObjectsTranspiler(instructions, ilg);
    }
}