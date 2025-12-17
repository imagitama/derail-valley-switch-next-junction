using UnityEngine;
using UnityModManagerNet;
using DerailValleyBindingHelper;
using System.Collections.Generic;
using System.Linq;

namespace DerailValleySwitchNextJunction;

public static class Actions
{
    public static int SwitchNextJunction = 400;
}

public class Settings : UnityModManager.ModSettings, IDrawable
{
    private static UnityModManager.ModEntry.ModLogger Logger => Main.ModEntry.Logger;
    [Draw(Label = "Require game focus to switch")]
    public bool RequireGameFocus = true;
    public BindingInfo PrimaryBinding = new BindingInfo("Switch Next Junction", Actions.SwitchNextJunction, KeyCode.C)
    {
        Clearable = true,
        Removable = false
    };
    public List<BindingInfo> ExtraBindings = [];
    [Draw(Label = "How many seconds to show the notification for (0 to disable, default 1)")]
    public float NotificationDuration = 1f;
    [Draw(Label = "If to switch ANY junction instead of upcoming (default false)")]
    public bool SwitchAnyJunction = false;

    public override void Save(UnityModManager.ModEntry modEntry)
    {
        Save(this, modEntry);
    }

    public void OnChange()
    {
        Main.ApplyBindingDisables();
    }
}
