using System;
using HarmonyLib;

namespace BetterApplicablesStudio.Core.BetterApplicables.SharedHooks._Male;

[HarmonyPatch]
internal class MaleHooks
{
    internal static event Action<Male> MaleIsAwaken;
    internal static event Action<Male> MaleStartedBeingApplied;

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Male), nameof(Male.Awake))]
    // ReSharper disable once InconsistentNaming
    internal static void MaleAwakePostfix(Male __instance) {
        MaleIsAwaken?.Invoke(__instance);
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Male), nameof(Male.Apply))]
    // ReSharper disable once InconsistentNaming
    internal static void MaleApplyPrefix(Male __instance) {
        MaleStartedBeingApplied?.Invoke(__instance);
    }
}
