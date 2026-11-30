using System;
using HarmonyLib;

namespace BetterApplicablesStudio.Core.BetterApplicables.SharedHooks._Female;

[HarmonyPatch]
internal class FemaleHooks
{
    internal static event Action<Female> FemaleIsAwaken;
    internal static event Action<Female> FemaleStartedBeingApplied;

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Female), nameof(Female.Awake))]
    // ReSharper disable once InconsistentNaming
    internal static void FemaleAwakePostfix(Female __instance) {
        FemaleIsAwaken?.Invoke(__instance);
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Female), nameof(Female.Apply))]
    // ReSharper disable once InconsistentNaming
    internal static void FemaleApplyPrefix(Female __instance) {
        FemaleStartedBeingApplied?.Invoke(__instance);
    }
}
