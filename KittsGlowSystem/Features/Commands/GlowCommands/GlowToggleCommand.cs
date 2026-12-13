using CommandSystem;
using LabApi.Features.Wrappers;
using System;

namespace KittsGlowSystem.Features.Commands.GlowCommands;

internal sealed class GlowToggleCommand : ICommand
{
    public string Command => "toggle";
    public string[] Aliases => ["t", "to", "tg"];
    public string Description => "Toggle glow";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        bool newToggle = Player.Get(sender).ToggleGlowEnabled();

        response = $"Glow {(newToggle ? "enabled" : "disabled")}.";

        Log.Debug("GlowToggleCommand", Player.Get(sender)?.DisplayName);
        return true;
    }
}