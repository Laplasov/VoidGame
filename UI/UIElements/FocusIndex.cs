namespace VoidGame.UI.UIElements;

/// <summary>Where an element sits in focus order: a group, and a position inside it.</summary>
public readonly record struct FocusIndex(string Group, int Value)
{
    public const string DefaultGroup = "default";

    /// <summary>Not part of focus.</summary>
    public static readonly FocusIndex None = new(DefaultGroup, -1);
}
