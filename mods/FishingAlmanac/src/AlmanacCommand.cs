using System;
using FishingAlmanac.Core;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FishingAlmanac;

/// <summary>Read-only chat report. Does not open the book or change anything.</summary>
public sealed class AlmanacCommand : ModCommand
{
    public override string Command => "almanac";

    public override string Description =>
        Texts.IsRussian(Language.ActiveCulture?.Name)
            ? "Показать последние уловы альманаха"
            : "Show recent almanac catches";

    public override string Usage => "/almanac [1-20]";

    public override CommandType Type => CommandType.Chat;

    public override void Action(CommandCaller caller, string input, string[] args)
    {
        int count = args.Length > 0 && int.TryParse(args[0], out int parsed) ? parsed : 5;
        AlmanacPlayer player = Main.LocalPlayer.GetModPlayer<AlmanacPlayer>();
        caller.Reply(player.Report(count));
    }
}

