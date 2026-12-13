using CommandSystem;
using LabApi.Features.Wrappers;
using System;

namespace KittsGlowSystem.Features.Commands.GlowCommands;

internal sealed class GlowToggleShadowCommand : ICommand
{
    public string Command => "toggleshadow";
    public string[] Aliases => ["ts", "tos", "tgs"];
    public string Description => "Toggle glow shadow";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        bool newToggle = Player.Get(sender).ToggleGlowShadowEnabled();

        response = $"Glow Shadow {(newToggle ? "enabled" : "disabled")}.";

        Log.Debug("GlowToggleCommand", Player.Get(sender)?.DisplayName);
        return true;
    }
}