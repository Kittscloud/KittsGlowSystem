using CommandSystem;
using LabApi.Features.Wrappers;
using System;

namespace KittsGlowSystem.Features.Commands.AdminGlowCommands;

internal sealed class AdminGlowIntensityCommand : ICommand
{
    public string Command => "intensity";
    public string[] Aliases => ["i"];
    public string Description => "Change intensity";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        if (arguments.Count != 2)
        {
            response = $"Usage: aglow intensity <player> <newintensity>";
            return false;
        }

        if (!int.TryParse(arguments.At(0), out int playerId) || !Player.TryGet(playerId, out Player player))
        {
            response = "Player not found";
            return false;
        }

        if (!int.TryParse(arguments.At(1), out int newIntensity) || newIntensity < 1)
        {
            response = "Range must be a number greater than 1";
            return false;
        }

        player.SetGlowIntensity(newIntensity);

        response = $"Glow intensity is now {newIntensity}.";

        Log.Debug("GlowToggleCommand", Player.Get(sender)?.DisplayName);
        return true;
    }
}