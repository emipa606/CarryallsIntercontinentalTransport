using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;

namespace SRTS.Patches;

[HarmonyPatch(typeof(TravellingTransporters), "TraveledPctStepPerTick", MethodType.Getter)]
public static class TravellingTransporters_TraveledPctStepPerTick
{
    public static bool Prefix(PlanetTile ___initialTile, PlanetTile ___destinationTile,
        List<ActiveTransporterInfo> ___transporters, ref float __result)
    {
        return StartUp.CustomTravelSpeedSRTS(___initialTile, ___destinationTile, ___transporters, ref __result);
    }
}