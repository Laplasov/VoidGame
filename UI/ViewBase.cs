using Void.Engine;
using Void.Engine.Graphics;
using Void.Engine.Inputs.Mouses;
using Void.Engine.Systems;
using VoidGame.Shaders;
using VoidGame.UI.UIElements;
using VoidGame.UI.Style;


namespace VoidGame.UI;

public enum TargetEnum
{
    Up,
    Down,
    Focused,
    Unfocused,
    Hovered,
    Unhovered,
    Marked,
    Unmarked,
    Disabled,
    Enabled
}
public enum ClickTarget
{
    Hovered,
    Focused,
}

public class ViewBase
{
    protected TargetBox HoverBoxElement = new TargetBox().SetFill(Color.Yellow).SetOutlineSize(2f);
    protected TargetBox FocusBoxElement = new TargetBox().SetFill(Color.Green).SetOutlineSize(2f);
    protected TargetBox ClickBoxElement = new TargetBox().SetFill(Color.Red).SetOutlineSize(2f);
    protected TargetBox MarkBoxElement = new TargetBox().SetFill(Color.Purple).SetOutlineSize(2f);
    
    protected TargetBox CreateMark => MarkBoxElement.Clone();
    private readonly List<UIElement> _activeMarked = new List<UIElement>();

    protected bool IsHoverBoxActive = true;
    protected bool IsFocusBoxActive = true;
    protected bool IsClickBoxActive = true;
    protected bool IsMarkBoxActive = true;

    protected UIElement HoveredElement { get; private set; }
    protected UIElement FocusedElement { get; private set; }
    protected UIElement PressedElement { get; private set; }

    protected Root RootElement = new Root();

    protected float LimitDelta = 0f;
    protected float Delta = 0f;

    protected int CurrentFocusIndex = 0;
    protected string FocusGroup { get; private set; } = FocusIndex.DefaultGroup;

    protected List<UiIcon> IconList = new List<UiIcon>();

    protected ViewBase() { }

    public virtual void OnEnter() { }
    
    protected void ToggleMarker(UIElement target)
    {
        if(target.MarkerBox == null)
            AddMarker(target);
        else
            RemoveMarker(target);
    }
    
    protected void AddMarker(UIElement target, TargetBox marker = null)
    {
        marker ??= CreateMark; // only create one if the caller didn't pass a marker
        target.Mark(marker);
        _activeMarked.Add(target);
        Announce(target, TargetEnum.Marked);
    }
    protected void RemoveAllMarkers()
    {
        foreach (var marked in _activeMarked)
            RemoveMarker(marked);
    }
    protected void RemoveMarker(UIElement target)
    {
        target.Unmark();
        _activeMarked.Remove(target);
        Announce(target, TargetEnum.Unmarked);
    }

    protected virtual void DeltaUpdate(FrameTime frameTime)
    {
        LimitDelta += frameTime.DeltaTime * 1.0f;
        if (LimitDelta >= 1f)
            LimitDelta = 0f;
        Delta += frameTime.DeltaTime * 1.0f;
    }

    private void Swap(UIElement old, UIElement next, TargetEnum leave, TargetEnum enter)
    {
        if (old != null)
            Announce(old, leave);
        if (next != null)
            Announce(next, enter);
    }

    protected void SetFocusGroup(string group)
    {
        if (FocusedElement != null)
        {
            Announce(FocusedElement, TargetEnum.Unfocused);
            FocusedElement = null;
            FocusBoxElement.Target = null;
        }
        FocusGroup = group;
        CurrentFocusIndex = 0;
    }
    
    public virtual void AnnounceExtantion(UIElement element, TargetEnum state){}
    private void Announce(UIElement element, TargetEnum state) 
    {
        Console.WriteLine($"[UI Event] {element.GetType().Name}{element.Index.Value} -> {state}");
        
        switch (state)
        {
            case TargetEnum.Hovered:
                element.SetStyleFlag(UiState.Hovered, true);
                break;
            case TargetEnum.Unhovered:
                element.SetStyleFlag(UiState.Hovered, false);
                break;
            case TargetEnum.Down:
                element.SetStyleFlag(UiState.Pressed, true);
                break;
            case TargetEnum.Up:
                element.SetStyleFlag(UiState.Pressed, false);
                break;
            case TargetEnum.Focused:
                element.SetStyleFlag(UiState.Focused, true);
                break;
            case TargetEnum.Unfocused:
                element.SetStyleFlag(UiState.Focused, false);
                break;
            case TargetEnum.Marked:
                element.SetStyleFlag(UiState.Marked, true);
                break;
            case TargetEnum.Unmarked:
                element.SetStyleFlag(UiState.Marked, false);
                break;
            case TargetEnum.Disabled:
                element.SetStyleFlag(UiState.Disabled, true);
                break;
            case TargetEnum.Enabled:
                element.SetStyleFlag(UiState.Disabled, false);
                break;
                
        }
        AnnounceExtantion(element, state);
    }

    protected TargetPack Target;
    public virtual void OnUpdate(FrameTime frameTime)
    {
        DeltaUpdate(frameTime);
        Target = new TargetPack(Mouse.GetState(), IsMarkBoxActive);
        var viewport = GameSettings.Instance.Viewport;
        var window = GameSettings.Instance.Window;
        var rootRect = new Rect2(0, 0, viewport.X, viewport.Y);

        RootElement.UpdateLayout(rootRect);

        // Manage hover on elements
        var hoverElement = RootElement.TargetUpdate(Target);
        if (HoveredElement != hoverElement)
        {
            var old = HoveredElement;
            HoveredElement = hoverElement;
            HoverBoxElement.Target = hoverElement;
            Swap(old, hoverElement, TargetEnum.Unhovered, TargetEnum.Hovered);
        }

        foreach (UiIcon icon in IconList)
            icon.Update(frameTime);

        UpdateExtension(frameTime);
    }

    protected virtual void UpdateExtension(FrameTime frameTime) { }

    public virtual void OnDraw(SpriteBatcher batcher, FrameTime frameTime)
    {
        RootElement.OnDraw(batcher, frameTime);
        if (IsHoverBoxActive && HoveredElement != null)
            HoverBoxElement.OnDraw(batcher, frameTime);
        if (IsFocusBoxActive && FocusedElement != null)
            FocusBoxElement.OnDraw(batcher, frameTime);
        if (IsClickBoxActive && PressedElement != null)
            ClickBoxElement.OnDraw(batcher, frameTime);
    }

    protected void FocusNext(int direction)
    {
        int max = RootElement.MaxIndex(FocusGroup);
        if (max < 0 || direction == 0)
            return;

        CurrentFocusIndex += direction;
        var step = direction < 0 ? -1 : 1;

        for (int i = 0; i <= max; i++)
        {
            // Wrap around the bounds
            if (CurrentFocusIndex > max)
                CurrentFocusIndex = 0;
            if (CurrentFocusIndex < 0)
                CurrentFocusIndex = max;

            var nextElement = RootElement.FindByIndex(FocusGroup, CurrentFocusIndex);

            if (nextElement != null && nextElement.Visible && !nextElement.Disabled)
            {
                // Only update and fire events if the focus actually changed
                if (FocusedElement != nextElement)
                {
                    var old = FocusedElement;
                    FocusedElement = nextElement;
                    FocusBoxElement.Target = FocusedElement;
                    Swap(old, nextElement, TargetEnum.Unfocused, TargetEnum.Focused);
                }
                return; // Stop searching
            }
            CurrentFocusIndex += step;
        }
    }
    
    private static bool CanClick(UIElement element) => 
        element != null && element.Visible && !element.Disabled && element.Clickable;
    
    private readonly Dictionary<ClickTarget, UIElement> _held = [];
    
    protected bool Click(ClickTarget target, bool isDown)
    {
        bool wasDown = _held.TryGetValue(target, out var pressed);

        if (isDown && !wasDown)
        {
            var element = target == ClickTarget.Hovered ? HoveredElement : FocusedElement;
            if (!CanClick(element))
                element = null;

            _held[target] = element; // remember it is held, even if nothing was pressed

            if (element == null)
                return false;

            PressedElement = element;
            ClickBoxElement.Target = element;
            Announce(element, TargetEnum.Down);
            return true;
        }

        if (!isDown && wasDown)
        {
            _held.Remove(target);

            if (pressed != null)
            {
                if (PressedElement == pressed)
                {
                    PressedElement = null;
                    ClickBoxElement.Target = null;
                }
                Announce(pressed, TargetEnum.Up);
            }
        }

        return false;
    }
    
}
