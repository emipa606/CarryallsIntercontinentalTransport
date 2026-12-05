using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld.Planet;

namespace SRTS.Patches;

[HarmonyPatch(typeof(Settlement_TraderTracker), "GiveSoldThingToPlayer")]
public static class Settlement_TraderTracker_GiveSoldThingToPlayer
{
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator ilg)
    {
        return StartUp.GiveSoldThingsToSRTSTranspiler(instructions, ilg);
    }
}