using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using Steamworks;
using UnityEngine;

namespace SilkSongTogether;

[BepInPlugin("io.github.cty-z.silksongtogether", "SilkSongTogether", "0.1.0")]
public sealed class SilkSongTogetherPlugin : BaseUnityPlugin
{
    private Harmony? harmony;
    private readonly LogWindow logWindow = new();
    private ConfigEntry<KeyboardShortcut> toggleLog = null!;

    private void Awake()
    {
        toggleLog = Config.Bind("Diagnostics", "ToggleLogWindow", new KeyboardShortcut(KeyCode.F4),
            "Show or hide the SilkSongTogether log window.");
        Logger.LogEvent += logWindow.OnLog;
        var diagnostics = Config.Bind("Diagnostics", "LogEnvironment", true,
            "Log game and assembly versions at startup.");
        Logger.LogInfo("SilkSongTogether loaded.");
        try
        {
            AttackLog.Source = Logger;
            harmony = new Harmony(Info.Metadata.GUID);
            harmony.PatchAll(typeof(AttackLog));
            Logger.LogInfo("Basic attack logging enabled.");
        }
        catch (System.Exception error)
        {
            Logger.LogError($"Cannot enable basic attack logging: {error}");
        }
        if (diagnostics.Value)
        {
            Logger.LogInfo($"Silksong {Application.version}, Unity {Application.unityVersion}, " +
                $"{typeof(GameManager).Assembly.GetName().Name}, " +
                $"Harmony {typeof(Harmony).Assembly.GetName().Version}, " +
                $"{typeof(SteamMatchmaking).Assembly.GetName().Name}");
        }
    }

    private void Update()
    {
        if (toggleLog.Value.IsDown())
            logWindow.Toggle();
    }

    private void OnGUI()
    {
        logWindow.Draw(GetInstanceID(), Logger);
    }

    private void OnDisable() => logWindow.Close();

    private void OnDestroy()
    {
        harmony?.UnpatchSelf();
        AttackLog.Source = null;
        Logger.LogEvent -= logWindow.OnLog;
    }
}
