using HarmonyLib;
using RimWorld;

namespace SRTS.Patches;

[HarmonyPatch(typeof(Targeter), nameof(Targeter.TargeterUpdate))]
public static class Targeter_TargeterUpdate
{
    public static void Postfix()
    {
        StartUp.BombTargeterUpdate();
    }
}