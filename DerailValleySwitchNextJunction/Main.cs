using System;
using System.Reflection;
using HarmonyLib;
using UnityModManagerNet;
using UnityEngine;
using DerailValleyBindingHelper;
using System.Collections.Generic;
using System.Linq;
using Rewired;
using DV.Interaction.Inputs;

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
            BindingHelper.OnReady += () =>
            {
                settings = Settings.Load<Settings>(modEntry);

                List<BindingInfo> allBindings = [.. settings.ExtraBindings, settings.PrimaryBinding];
                BindingsAPI.RegisterBindings(Main.ModEntry, allBindings);
                ApplyBindingDisables();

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
        if (!Application.isFocused && settings.RequireGameFocus)
            return;

        bool isPressed = BindingHelper.GetIsPressed(settings.PrimaryBinding) || BindingHelper.GetIsPressed(settings.ExtraBindings, Actions.SwitchNextJunction);

        if (isPressed && !wasPressedLastFrame)
            JunctionHelper.SwitchNextJunction();

        wasPressedLastFrame = isPressed;
    }

    public static BindingInfo BindingTemplate = new BindingInfo(Actions.SwitchNextJunction)
    {
        Removable = true
    };

    public static void ApplyBindingDisables()
    {
        List<BindingInfo> allBindings = [.. settings.ExtraBindings, settings.PrimaryBinding];
        ModEntry.Logger.Log($"Apply binding disables: {string.Join(", ", allBindings.Select(x => $"id={x.ButtonId} name={x.ButtonName} disable={x.DisableDefault}"))}");
        BindingHelper.ApplyBindingDisables(allBindings);
    }

    static void OnGUI(UnityModManager.ModEntry modEntry)
    {
        settings.Draw(modEntry);
        BindingHelperUI.DrawBinding(settings.PrimaryBinding, index: -1, OnUpdated: ApplyBindingDisables);
        BindingHelperUI.DrawBindings(settings.ExtraBindings, template: BindingTemplate, OnUpdated: ApplyBindingDisables);

        if (GUILayout.Button("Re-enable all controls"))
            ReEnableAllControls();
    }

    static void ReEnableAllControls()
    {
        Player newPlayer = InputManager.NewPlayer;

        foreach (ControllerMap allMap in newPlayer.controllers.maps.GetAllMaps())
        {
            IList<ActionElementMap> elementMaps = allMap.ElementMaps;
            foreach (ActionElementMap item in elementMaps)
            {
                if (item.enabled == false)
                {
                    ModEntry.Logger.Log($"Enabled name={item.actionDescriptiveName} keyCode={item.keyCode},{item.keyboardKeyCode}");
                    item.enabled = true;
                }
            }
        }
    }

    static void OnSaveGUI(UnityModManager.ModEntry modEntry)
    {
        settings.Save(modEntry);
    }

    private static bool Unload(UnityModManager.ModEntry entry)
    {
        GameObject.Destroy(_updateDriver);

        CleanupHelper.Cleanup();

        ModEntry.Logger.Log("DerailValleySwitchNextJunction stopped");
        return true;
    }
}
