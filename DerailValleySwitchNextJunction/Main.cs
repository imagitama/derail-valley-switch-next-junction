using System;
using System.Reflection;
using HarmonyLib;
using UnityModManagerNet;
using UnityEngine;

namespace DerailValleySwitchNextJunction;

#if DEBUG
[EnableReloading]
#endif
public static class Main
{
    public static UnityModManager.ModEntry ModEntry;
    public static Settings settings;
    private static GameObject? _updateDriver;

    private static bool Load(UnityModManager.ModEntry modEntry)
    {
        ModEntry = modEntry;

        Harmony? harmony = null;
        try
        {
            BindingsHelper.OnReady += () =>
            {
                settings = Settings.Load<Settings>(modEntry);
                BindingsAPI.RegisterBindings(Main.ModEntry, [settings.Binding]);

                modEntry.OnGUI = OnGUI;
                modEntry.OnSaveGUI = OnSaveGUI;

                _updateDriver = new GameObject("DerailValleySwitchNextJunction_UpdateDriver");
                UnityEngine.Object.DontDestroyOnLoad(_updateDriver);
                var comp = _updateDriver.AddComponent<UpdateDriver>();
                comp.OnFrame = OnFrame;

                harmony = new Harmony(modEntry.Info.Id);
                harmony.PatchAll(Assembly.GetExecutingAssembly());

                ModEntry.Logger.Log("DerailValleySwitchNextJunction started");
            };
        }
        catch (Exception ex)
        {
            ModEntry.Logger.LogException($"Failed to load {modEntry.Info.DisplayName}:", ex);
            harmony?.UnpatchAll(modEntry.Info.Id);
            return false;
        }

        modEntry.OnUnload = Unload;
        return true;
    }

    static bool wasPressedLastFrame;

    static void OnFrame()
    {
        bool isPressed = BindingsHelper.GetIsPressed(settings.Binding);

        if (isPressed && !wasPressedLastFrame)
            JunctionHelper.SwitchNextJunction();

        wasPressedLastFrame = isPressed;
    }

    static void OnGUI(UnityModManager.ModEntry modEntry)
    {
        settings.Draw(modEntry);
        BindingsHelperUI.DrawBinding(settings.Binding, 0);
    }

    static void OnSaveGUI(UnityModManager.ModEntry modEntry)
    {
        settings.Save(modEntry);
    }

    private static bool Unload(UnityModManager.ModEntry entry)
    {
        GameObject.Destroy(_updateDriver);
        ModEntry.Logger.Log("DerailValleySwitchNextJunction stopped");
        return true;
    }
}
