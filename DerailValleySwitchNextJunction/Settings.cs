using UnityEngine;
using UnityModManagerNet;

namespace DerailValleySwitchNextJunction;

public static class Actions
{
    public static int SwitchNextJunction = 400;
}

public class Settings : UnityModManager.ModSettings, IDrawable
{
    private static UnityModManager.ModEntry.ModLogger Logger => Main.ModEntry.Logger;
    public BindingInfo Binding = new BindingInfo("Switch Next Junction", Actions.SwitchNextJunction, KeyCode.Q);

    public override void Save(UnityModManager.ModEntry modEntry)
    {
        Save(this, modEntry);
    }

    public void OnChange()
    {
    }
}
