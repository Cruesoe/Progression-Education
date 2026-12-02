using System;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace ProgressionEducation;

// Targets Progression: Ammunition; skipped when that mod isn't loaded.
[HarmonyPatch]
public static class OutOfAmmoUtility_IsUsableWeaponForPawn_Patch
{
    private static Type targetType;

    public static bool Prepare()
    {
        targetType = AccessTools.TypeByName("ProgressionAmmunition.OutOfAmmoUtility");
        return targetType != null;
    }

    public static MethodBase TargetMethod()
    {
        return AccessTools.Method(targetType, "IsUsableWeaponForPawn");
    }

    public static bool Prefix(Thing thing, Pawn pawn, ref bool __result)
    {
        if (thing == null || pawn == null || pawn.CanEquipItem(thing))
        {
            return true;
        }

        __result = false;
        return false;
    }
}
