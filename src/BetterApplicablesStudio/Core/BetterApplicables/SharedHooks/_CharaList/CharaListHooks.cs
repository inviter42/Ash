using System;
using HarmonyLib;
using Studio;

namespace BetterApplicablesStudio.Core.BetterApplicables.SharedHooks._CharaList;

[HarmonyPatch]
internal class CharaListHooks
{
    internal static event Action CharaStartedBeingReplaced;
    internal static event Action CharaFinishedBeingReplaced;

    [HarmonyPrefix]
    [HarmonyPatch(typeof(CharaList), nameof(CharaList.ChangeCharaFemale))]
    internal static void ChangeCharaFemalePrefix() {
        CharaStartedBeingReplaced?.Invoke();
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(CharaList), nameof(CharaList.ChangeCharaFemale))]
    internal static void ChangeCharaFemalePostfix() {
        CharaFinishedBeingReplaced?.Invoke();
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(CharaList), nameof(CharaList.ChangeCharaMale))]
    internal static void ChangeCharaMalePrefix() {
        CharaStartedBeingReplaced?.Invoke();
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(CharaList), nameof(CharaList.ChangeCharaMale))]
    internal static void ChangeCharaMalePostfix() {
        CharaFinishedBeingReplaced?.Invoke();
    }
}
