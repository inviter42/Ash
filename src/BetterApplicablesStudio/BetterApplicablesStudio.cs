using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using BetterApplicablesStudio.Core.BetterApplicables.BetterCheekShadows.Managers;
using BetterApplicablesStudio.Core.BetterApplicables.BetterEyeShadows.Managers;
using BetterApplicablesStudio.Core.BetterApplicables.BetterMoles.Managers;
using BetterApplicablesStudio.Core.BetterApplicables.BetterTattoos.Managers;
using BetterApplicablesStudio.Core.BetterApplicables.SharedHooks._CharaList;
using BetterApplicablesStudio.Core.BetterApplicables.SharedHooks._Studio;
using HarmonyLib;
using KKAPI;
using UnityEngine;

namespace BetterApplicablesStudio;

[BepInPlugin(GUID, PluginName, Version)]
[BepInDependency(KoikatuAPI.GUID, KoikatuAPI.VersionConst)]
public class BetterApplicablesStudio : BaseUnityPlugin
{
    public const string PluginName = "BetterApplicablesStudio";

    // ReSharper disable once InconsistentNaming
    // ReSharper disable once MemberCanBePrivate.Global
    public const string GUID = "inviter42.betterapplicablesstudio";
    public const string AshGuid = "inviter42.anotherscenehelper";
    public const string Version = "1.1.3.1";

    internal new static ManualLogSource Logger;

    internal static BetterTattooDataManager BetterTattooDataManager;
    internal static BetterEyeShadowDataManager BetterEyeShadowDataManager;
    internal static BetterCheekShadowDataManager BetterCheekShadowDataManager;
    internal static BetterMoleDataManager BetterMoleDataManager;

    internal static bool StudioSceneIsBeingLoaded { get; private set; }
    internal static bool StudioSceneIsBeingImported { get; private set; }
    internal static bool StudioNodeIsBeingDuplicated { get; private set; }
    internal static bool CharaIsBeingReplaced { get; private set; }

    private static GameObject BetterApplicablesStudioGameObj;

    private static Harmony Harmony;



    private void Awake() {
        if (Application.productName != "PlayHomeStudio") {
            base.Logger.LogWarning("BetterApplicablesStudio plugin is studio only, loading has been interrupted.");
            return;
        }

        InitializePlugin();

        StudioHooks.StudioSceneStartedLoading += OnStudioSceneStartedLoading;
        StudioHooks.StudioSceneFinishedLoading += OnStudioSceneFinishedLoading;
        StudioHooks.StudioSceneStartedImporting += OnStudioSceneStartedImporting;
        StudioHooks.StudioSceneFinishedImporting += OnStudioSceneFinishedImporting;
        StudioHooks.StudioNodeStartedDuplicating += OnStudioNodeStartedDuplicating;
        StudioHooks.StudioNodeFinishedDuplicating += OnStudioNodeFinishedDuplicating;

        CharaListHooks.CharaStartedBeingReplaced += OnCharaStartedBeingReplaced;
        CharaListHooks.CharaFinishedBeingReplaced += OnCharaFinishedBeingReplaced;
    }

    private void OnDestroy() {

        StudioHooks.StudioSceneStartedLoading -= OnStudioSceneStartedLoading;
        StudioHooks.StudioSceneFinishedLoading -= OnStudioSceneFinishedLoading;
        StudioHooks.StudioSceneStartedImporting -= OnStudioSceneStartedImporting;
        StudioHooks.StudioSceneFinishedImporting -= OnStudioSceneFinishedImporting;
        StudioHooks.StudioNodeStartedDuplicating -= OnStudioNodeStartedDuplicating;
        StudioHooks.StudioNodeFinishedDuplicating -= OnStudioNodeFinishedDuplicating;

        CharaListHooks.CharaStartedBeingReplaced -= OnCharaStartedBeingReplaced;
        CharaListHooks.CharaFinishedBeingReplaced -= OnCharaFinishedBeingReplaced;
    }

    private void InitializePlugin() {
        Logger = base.Logger;
        Harmony = new Harmony($"{GUID}.harmony");

        // Register hooks
        Harmony.PatchAll(Assembly.GetExecutingAssembly());

        CreateRootGameObject();
    }

    // ReSharper disable once MemberCanBeMadeStatic.Local
    private void CreateRootGameObject() {
        BetterApplicablesStudioGameObj = new GameObject(
            "BetterApplicablesStudio",
            typeof(BetterTattooDataManager),
            typeof(BetterEyeShadowDataManager),
            typeof(BetterCheekShadowDataManager),
            typeof(BetterMoleDataManager)
        );

        BetterTattooDataManager = BetterApplicablesStudioGameObj.GetComponent<BetterTattooDataManager>();
        BetterEyeShadowDataManager = BetterApplicablesStudioGameObj.GetComponent<BetterEyeShadowDataManager>();
        BetterCheekShadowDataManager = BetterApplicablesStudioGameObj.GetComponent<BetterCheekShadowDataManager>();
        BetterMoleDataManager = BetterApplicablesStudioGameObj.GetComponent<BetterMoleDataManager>();

        DontDestroyOnLoad(BetterApplicablesStudioGameObj);
    }

    private static void OnStudioSceneStartedLoading() {
        Logger.LogDebug("OnStudioSceneStartedLoading");
        StudioSceneIsBeingLoaded = true;
    }

    private static void OnStudioSceneFinishedLoading() {
        Logger.LogDebug($"OnStudioSceneFinishedLoading");
        StudioSceneIsBeingLoaded = false;
    }

    private static void OnStudioSceneStartedImporting() {
        Logger.LogDebug("OnStudioSceneStartedImporting");
        StudioSceneIsBeingImported = true;
    }

    private static void OnStudioSceneFinishedImporting() {
        Logger.LogDebug($"OnStudioSceneFinishedImporting");
        StudioSceneIsBeingImported = false;
    }

    private static void OnStudioNodeStartedDuplicating() {
        Logger.LogDebug($"OnStudioNodeStartedDuplicating");
        StudioNodeIsBeingDuplicated = true;
    }

    private static void OnStudioNodeFinishedDuplicating() {
        Logger.LogDebug($"OnStudioNodeFinishedDuplicating");
        StudioNodeIsBeingDuplicated = false;
    }

    private static void OnCharaStartedBeingReplaced() {
        Logger.LogDebug($"OnCharaStartedBeingReplaced");
        CharaIsBeingReplaced = true;
    }

    private static void OnCharaFinishedBeingReplaced() {
        Logger.LogDebug($"OnCharaFinishedBeingReplaced");
        CharaIsBeingReplaced = false;
    }
}
