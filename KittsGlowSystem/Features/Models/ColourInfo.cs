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

    private readonly Func<Color> _colourGetter;
    private readonly Func<Player, Color> _playerColourGetter;
    private readonly Color? _cachedColour;

    public Color Colour() => _cachedColour ?? _colourGetter?.Invoke() ?? Color.clear;
    public Color Colour(Player player) => _cachedColour ?? _playerColourGetter?.Invoke(player) ?? _colourGetter?.Invoke() ?? Color.clear;

    public ColourInfo(string name, string internalName, Colour enumColour, Color staticColour)
    {
        DisplayName = name;
        InternalName = internalName;
        EnumColour = enumColour;

        _colourGetter = null;
        _playerColourGetter = null;
        _cachedColour = staticColour;
    }

    public ColourInfo(string name, string internalName, Colour enumColour, Func<Color> colourFunc)
    {
        DisplayName = name;
        InternalName = internalName;
        EnumColour = enumColour;

        _colourGetter = colourFunc;
        _playerColourGetter = null;
        _cachedColour = null;
    }

    public ColourInfo(string name, string internalName, Colour enumColour, Func<Player, Color> dynamicColour)
    {
        DisplayName = name;
        InternalName = internalName;
        EnumColour = enumColour;

        _colourGetter = null;
        _playerColourGetter = dynamicColour;
        _cachedColour = null;
    }
}
