using Microsoft.Xna.Framework.Input;
using Terraria.ModLoader;

namespace FishingAlmanac;

/// <summary>
/// Entry point. Only keybind registration and localization defaults live here;
/// all observations happen in AlmanacPlayer and never write to game state.
/// </summary>
public class FishingAlmanac : Mod
{
    public static ModKeybind OpenBookKey { get; private set; }
    public static ModKeybind OpenWindowKey { get; private set; }
    public static ModKeybind PostcardKey { get; private set; }

    public override void Load()
    {
        OpenBookKey = KeybindLoader.RegisterKeybind(this, "OpenAlmanac", Keys.J);
        OpenWindowKey = KeybindLoader.RegisterKeybind(this, "BiteWindow", Keys.G);
        PostcardKey = KeybindLoader.RegisterKeybind(this, "Postcard", Keys.P);

        Logger.Info("Fishing Almanac loaded. J - conditions, G - bite window, P - postcard.");
    }

    public override void Unload()
    {
        OpenBookKey = null;
        OpenWindowKey = null;
        PostcardKey = null;
    }
}

