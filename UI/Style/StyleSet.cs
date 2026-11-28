using VoidGame.UI.UIElements;

namespace VoidGame.UI.Style;

[Flags]
public enum UiState
{
    Normal = 0,
    Hovered = 1,
    Focused = 2,
    Pressed = 4,
    Disabled = 8,
    Marked = 16,
}


public sealed class StyleSet<T> where T : UIElement
{
    public StyleBase<T> Normal { get; init; }
    public StyleBase<T> Hovered { get; init; }
    public StyleBase<T> Focused { get; init; }
    public StyleBase<T> Pressed { get; init; }
    public StyleBase<T> Disabled { get; init; }
    public StyleBase<T> Marked { get; init; }

    public record struct StyleTransitionPair(UiState From, UiState To);

    public Dictionary<StyleTransitionPair, Action<T, StyleBase<T>>> StyleTransition = [];

    private UiState _currentState = UiState.Normal;
    
    private UiState _flags = UiState.Normal;
    private UiState _active = UiState.Normal;
    
    public void Refresh(T element)
    {
        // Force re-apply the current active style
        var style = GetStyle(_active);
        style.SetValues(element);
    }

    private StyleBase<T> GetStyle(UiState state) =>
        state switch
        {
            UiState.Disabled => Disabled ?? Normal,
            UiState.Pressed => Pressed ?? Normal,
            UiState.Focused => Focused ?? Normal,
            UiState.Hovered => Hovered ?? Normal,
            UiState.Marked => Marked ?? Normal,
            _ => Normal,
        };

    public void SetState(T element, UiState newState)
    {
        if (newState == _currentState)
            return;

        var style = GetStyle(newState);

        if (StyleTransition.TryGetValue(new StyleTransitionPair(_currentState, newState), out var transition))
            transition(element, style);
        else
            style.SetValues(element);

        _currentState = newState;
    }
    
    private static UiState Strongest(UiState flags) =>
        flags.HasFlag(UiState.Disabled) ? UiState.Disabled
        : flags.HasFlag(UiState.Pressed) ? UiState.Pressed
        : flags.HasFlag(UiState.Focused) ? UiState.Focused
        : flags.HasFlag(UiState.Marked) ? UiState.Marked
        : flags.HasFlag(UiState.Hovered) ? UiState.Hovered
        : UiState.Normal;
        

    public void SetFlag(T element, UiState flag, bool on)
    {
        var flags = on ? _flags | flag : _flags & ~flag;
        if (flags == _flags)
            return;

        _flags = flags;

        var newActive = Strongest(flags);
        if (newActive == _active)
            return;

        var style = GetStyle(newActive);
        
        if (newActive == UiState.Normal)
            element.HoverLock = null;
        else if (element.HoverLock == null)
            element.HoverLock = element.Bounds;

        if (StyleTransition.TryGetValue(new StyleTransitionPair(_active, newActive), out var transition))
            transition(element, style);
        else
            style.SetValues(element);

        _active = newActive;
    }
}