using KittsGlowSystem.Features.Database;
using KittsGlowSystem.Features.Enums;
using KittsGlowSystem.Features.Models;
using LabApi.Features.Wrappers;

namespace KittsGlowSystem.Features;

public static class GlowManager
{
    /// <summary>
    /// Sets the player's glow colour.
    /// </summary>
    /// <param name="player">The player whose glow colour will be changed.</param>
    /// <param name="colour">The colour to apply.</param>
    public static void SetGlowColour(this Player player, Colour colour)
    {
        player.GetGlowData().GlowColour = colour;

#if !MONGODB
        DatabaseJson.SaveJsonCache();
#endif
    }

    /// <summary>
    /// Sets the player's glow colour using a <see cref="ColourInfo"/> instance.
    /// </summary>
    /// <param name="player">The player whose glow colour will be changed.</param>
    /// <param name="colour">The colour information to apply.</param>
    public static void SetGlowColour(this Player player, ColourInfo colour) =>
        player.SetGlowColour(colour.EnumColour);

    /// <summary>
    /// Resets the player's glow configuration to its default values.
    /// </summary>
    /// <param name="player">The player whose glow configuration will be reset.</param>
    public static void ResetGlow(this Player player)
    {
        GlowData data = player.GetGlowData();

        data.GlowEnabled = false;
        data.GlowColour = Enums.Colour.Clear;
        data.ShadowEnabled = true;
        data.Intensity = 2f;
        data.Range = 8f;

#if !MONGODB
        DatabaseJson.SaveJsonCache();
#endif
    }

    /// <summary>
    /// Sets whether the player's glow is enabled.
    /// </summary>
    /// <param name="player">The player whose glow state will be changed.</param>
    /// <param name="isEnabled">Whether the player's glow should be enabled.</param>
    public static void SetGlowEnabled(this Player player, bool isEnabled)
    {
        player.GetGlowData().GlowEnabled = !isEnabled;

#if !MONGODB
        DatabaseJson.SaveJsonCache();
#endif
    }

    /// <summary>
    /// Toggles the player's glow enabled state.
    /// </summary>
    /// <param name="player">The player whose glow state will be toggled.</param>
    /// <returns>Returns new glow state.</returns>
    public static bool ToggleGlowEnabled(this Player player)
    {
        player.GetGlowData().GlowEnabled = !player.GetGlowData().GlowEnabled;

#if !MONGODB
        DatabaseJson.SaveJsonCache();
#endif

        return player.GetGlowData().GlowEnabled;
    }

    /// <summary>
    /// Sets the player's glow range.
    /// </summary>
    /// <param name="player">The player whose glow range will be changed.</param>
    /// <param name="newRange">The new glow range.</param>
    public static void SetGlowRange(this Player player, int newRange)
    {
        player.GetGlowData().Range = newRange;

#if !MONGODB
        DatabaseJson.SaveJsonCache();
#endif
    }

    /// <summary>
    /// Sets the player's glow intensity.
    /// </summary>
    /// <param name="player">The player whose glow intensity will be changed.</param>
    /// <param name="newIntensity">The new glow intensity.</param>
    public static void SetGlowIntensity(this Player player, int newIntensity)
    {
        player.GetGlowData().Intensity = newIntensity;

#if !MONGODB
        DatabaseJson.SaveJsonCache();
#endif
    }

    /// <summary>
    /// Sets whether shadows are enabled for the player's glow.
    /// </summary>
    /// <param name="player">The player whose glow shadow state will be changed.</param>
    /// <param name="isEnabled">Whether glow shadows should be enabled.</param>
    public static void SetGlowShadowEnabled(this Player player, bool isEnabled)
    {
        player.GetGlowData().ShadowEnabled = !isEnabled;

#if !MONGODB
        DatabaseJson.SaveJsonCache();
#endif
    }

    /// <summary>
    /// Toggles shadows for the player's glow.
    /// </summary>
    /// <param name="player">The player whose glow shadow state will be toggled.</param>
    /// <returns>Returns new shadow state.</returns>
    public static bool ToggleGlowShadowEnabled(this Player player)
    {
        player.GetGlowData().ShadowEnabled = !player.GetGlowData().ShadowEnabled;

#if !MONGODB
        DatabaseJson.SaveJsonCache();
#endif

        return player.GetGlowData().ShadowEnabled;
    }

    /// <summary>
    /// Sets whether pulsating is enabled for the player's glow.
    /// </summary>
    /// <param name="player">The player whose glow pulsating state will be changed.</param>
    /// <param name="isEnabled">Whether glow pulsating should be enabled.</param>
    public static void SetGlowPusleEnabled(this Player player, bool isEnabled)
    {
        player.GetGlowData().PulseEnabled = !isEnabled;

#if !MONGODB
        DatabaseJson.SaveJsonCache();
#endif
    }

    /// <summary>
    /// Toggles pulsating for the player's glow.
    /// </summary>
    /// <param name="player">The player whose glow pulsating state will be toggled.</param>
    /// <returns>Returns new puslse state.</returns>
    public static bool ToggleGlowPusleEnabled(this Player player)
    {
        player.GetGlowData().PulseEnabled = !player.GetGlowData().PulseEnabled;

#if !MONGODB
        DatabaseJson.SaveJsonCache();
#endif

        return player.GetGlowData().PulseEnabled;
    }
}
