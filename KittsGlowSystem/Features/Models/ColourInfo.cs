using KittsGlowSystem.Features.Enums;
using LabApi.Features.Wrappers;
using System;
using UnityEngine;

namespace KittsGlowSystem.Features.Models;

public readonly struct ColourInfo
{
    public string DisplayName { get; }
    public string InternalName { get; }
    public Colour EnumColour { get; }

    public readonly Func<Color> ColourGetter;
    public readonly Func<Player, Color> PlayerColourGetter;
    public readonly Color? CachedColour;

    public Color Colour() => CachedColour ?? ColourGetter?.Invoke() ?? Color.clear;
    public Color Colour(Player player) => CachedColour ?? PlayerColourGetter?.Invoke(player) ?? ColourGetter?.Invoke() ?? Color.clear;

    public ColourInfo(string name, string internalName, Colour enumColour, Color staticColour)
    {
        DisplayName = name;
        InternalName = internalName;
        EnumColour = enumColour;

        ColourGetter = null;
        PlayerColourGetter = null;
        CachedColour = staticColour;
    }

    public ColourInfo(string name, string internalName, Colour enumColour, Func<Color> colourFunc)
    {
        DisplayName = name;
        InternalName = internalName;
        EnumColour = enumColour;

        ColourGetter = colourFunc;
        PlayerColourGetter = null;
        CachedColour = null;
    }

    public ColourInfo(string name, string internalName, Colour enumColour, Func<Player, Color> dynamicColour)
    {
        DisplayName = name;
        InternalName = internalName;
        EnumColour = enumColour;

        ColourGetter = null;
        PlayerColourGetter = dynamicColour;
        CachedColour = null;
    }
}
